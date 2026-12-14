# Unity エディタを開かずに EditMode テストを実行する。
# 同じプロジェクトをエディタで開いているときは起動しない。
# 終了コード: 0 成功 / 1 テスト失敗 / 2 実行できなかった
$ErrorActionPreference = "Stop"

$projectDir = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$logsDir = Join-Path $projectDir "Logs"
$logFile = Join-Path $logsDir "editmode-tests.log"
$resultsFile = Join-Path $logsDir "editmode-tests.xml"

function Get-ProjectEditorVersion {
    $versionFile = Join-Path $projectDir "ProjectSettings\ProjectVersion.txt"
    foreach ($line in Get-Content $versionFile) {
        if ($line -match '^m_EditorVersion:\s+(\S+)\s*$') {
            return $Matches[1]
        }
    }
    throw "ProjectSettings/ProjectVersion.txt からエディタのバージョンを読めません。"
}

function Find-UnityEditor([string]$version) {
    $roots = @(
        "C:\Program Files\Unity\Hub\Editor",
        "D:\unity",
        (Join-Path $env:LOCALAPPDATA "Programs\Unity")
    )
    foreach ($root in $roots) {
        $exe = Join-Path $root "$version\Editor\Unity.exe"
        if (Test-Path $exe) {
            return (Resolve-Path $exe).Path
        }
    }

    $instanceFile = Join-Path $projectDir "Library\EditorInstance.json"
    if (Test-Path $instanceFile) {
        $instance = Get-Content $instanceFile -Raw | ConvertFrom-Json
        if ($instance.version -eq $version -and $instance.app_path -and (Test-Path $instance.app_path)) {
            return (Resolve-Path $instance.app_path).Path
        }
    }

    throw "Unity $version が見つかりません。Unity Hub でこのバージョンをインストールしてください。"
}

function Get-OpenEditor {
    $instanceFile = Join-Path $projectDir "Library\EditorInstance.json"
    if (Test-Path $instanceFile) {
        try {
            $instance = Get-Content $instanceFile -Raw -ErrorAction Stop | ConvertFrom-Json
            if ($instance.process_id) {
                $process = Get-Process -Id ([int]$instance.process_id) -ErrorAction SilentlyContinue
                if ($process -and $process.ProcessName -eq "Unity") {
                    return [pscustomobject]@{ ProcessId = $process.Id }
                }
            }
        } catch {
            # 読めないときはロックファイルで判断する。
        }
    }

    $lockFile = Join-Path $projectDir "Temp\UnityLockfile"
    if (Test-Path $lockFile) {
        try {
            $stream = [System.IO.File]::Open(
                $lockFile,
                [System.IO.FileMode]::Open,
                [System.IO.FileAccess]::Read,
                [System.IO.FileShare]::None)
            $stream.Dispose()
        } catch {
            return [pscustomobject]@{ ProcessId = $null }
        }
    }

    return $null
}

function Show-LogHints {
    if (-not (Test-Path $logFile)) {
        return
    }

    $pattern = "error CS|Scripts have compiler errors|another Unity instance|Fatal Error|No valid Unity Editor license"
    $hits = Select-String -Path $logFile -Pattern $pattern | Select-Object -Last 20
    if ($hits) {
        Write-Host ""
        Write-Host "ログの抜粋:"
        foreach ($hit in $hits) {
            Write-Host $hit.Line
        }
    }

    Write-Host ""
    Write-Host "詳細ログ: $logFile"
}

function Get-FailureMessage($case) {
    $node = $case.SelectSingleNode("failure/message")
    if (-not $node -or -not $node.InnerText) {
        return ""
    }
    return (($node.InnerText -split "\r?\n")[0]).Trim()
}

$open = Get-OpenEditor
if ($open) {
    if ($null -ne $open.ProcessId) {
        Write-Host "Unity がこのプロジェクトを開いています（PID $($open.ProcessId)）。閉じてから再実行してください。"
    } else {
        Write-Host "Unity がこのプロジェクトを開いています。閉じてから再実行してください。"
    }
    exit 2
}

$version = Get-ProjectEditorVersion
$unityExe = Find-UnityEditor $version
New-Item -ItemType Directory -Force -Path $logsDir | Out-Null
foreach ($file in @($logFile, $resultsFile)) {
    if (Test-Path $file) {
        Remove-Item $file -Force
    }
}

Write-Host "EditMode テストを開始します。完了まで数分かかることがあります。"
Write-Host "  Unity: $unityExe"
Write-Host "  ログ: $logFile"

$arguments = @(
    "-batchmode",
    "-nographics",
    "-projectPath", $projectDir,
    "-runTests",
    "-testPlatform", "EditMode",
    "-testResults", $resultsFile,
    "-logFile", $logFile
)

$process = Start-Process -FilePath $unityExe -ArgumentList $arguments -Wait -PassThru
$code = $process.ExitCode

if (-not (Test-Path $resultsFile)) {
    Write-Host "テスト結果が出力されませんでした（Unity の終了コード $code）。"
    Show-LogHints
    exit 2
}

try {
    [xml]$xml = Get-Content $resultsFile -Raw -Encoding UTF8
} catch {
    Write-Host "テスト結果の XML を読めませんでした（Unity の終了コード $code）。"
    Show-LogHints
    exit 2
}

$run = $xml.'test-run'
$total = [int]$run.total
$passed = [int]$run.passed
$failed = [int]$run.failed
$skipped = [int]$run.skipped
Write-Host "結果: 成功 $passed / 失敗 $failed / スキップ $skipped / 合計 $total"

foreach ($case in $xml.SelectNodes("//test-case[@result='Failed']")) {
    $name = $case.GetAttribute("fullname")
    if (-not $name) {
        $name = $case.GetAttribute("name")
    }
    Write-Host "  FAIL $name"
    $message = Get-FailureMessage $case
    if ($message) {
        Write-Host "       $message"
    }
}

if ($failed -gt 0 -or $code -ne 0) {
    Show-LogHints
    exit 1
}

exit 0
