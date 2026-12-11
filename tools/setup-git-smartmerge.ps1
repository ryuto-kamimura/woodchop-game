# UnityYAMLMerge (SmartMerge) を、このリポジトリの git に設定する。
# 各 PC で一度だけ実行する。下の候補は Unity エディタのインストール場所で、プロジェクトの置き場所ではない。
$ErrorActionPreference = "Stop"

$projectDir = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$candidates = @()

foreach ($root in @("D:\unity", "C:\Program Files\Unity\Hub\Editor", "$env:LOCALAPPDATA\Programs\Unity")) {
    if (Test-Path $root) {
        $candidates += Get-ChildItem $root -Directory -ErrorAction SilentlyContinue |
            Where-Object { Test-Path (Join-Path $_.FullName "Editor\Unity.exe") }
    }
}

$editor = $candidates | Sort-Object Name | Select-Object -Last 1
if (-not $editor) {
    Write-Error "Unity Editor が見つかりません。先に Unity Hub でインストールしてください。"
}

$mergeExe = Join-Path $editor.FullName "Editor\Data\Tools\UnityYAMLMerge.exe"
$mergeExe = $mergeExe.Replace('\', '/')

git -C $projectDir config merge.unityyamlmerge.name "Unity SmartMerge"
git -C $projectDir config merge.unityyamlmerge.driver "`"$mergeExe`" merge -p %O %B %A %A"
git -C $projectDir config core.autocrlf false

Write-Host "SmartMerge を設定しました:"
Write-Host "  $mergeExe"
