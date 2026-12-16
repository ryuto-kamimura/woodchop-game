# 文書内の相対リンクと、docs/check.md の確認番号を検査する。
# 終了コード: 0 問題なし / 1 リンク切れか番号の飛び
$ErrorActionPreference = "Stop"

$projectDir = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$errors = New-Object System.Collections.Generic.List[string]

function Add-Error([string]$message) {
    $errors.Add($message)
}

$markdownFiles = Get-ChildItem -Path $projectDir -Recurse -Filter *.md -File |
    Where-Object {
        $relative = $_.FullName.Substring($projectDir.Length + 1)
        $relative -notmatch '^(Library|Temp|Logs|UserSettings)\\'
    }

$linkPattern = '\[([^\]]*)\]\(([^)\s]+)(?:\s+"[^"]*")?\)'

foreach ($file in $markdownFiles) {
    $text = Get-Content -Path $file.FullName -Raw -Encoding UTF8
    $relativeFile = $file.FullName.Substring($projectDir.Length + 1)
    foreach ($match in [regex]::Matches($text, $linkPattern)) {
        $target = $match.Groups[2].Value
        if ($target -match '^(https?:|mailto:)') {
            continue
        }

        $pathOnly = ($target -split '#')[0]
        if ([string]::IsNullOrWhiteSpace($pathOnly)) {
            continue
        }

        $pathOnly = $pathOnly -replace '/', '\'
        $full = [System.IO.Path]::GetFullPath((Join-Path $file.DirectoryName $pathOnly))
        if (-not (Test-Path -LiteralPath $full)) {
            Add-Error "$relativeFile -> $target"
        }
    }
}

$checkFile = Join-Path $projectDir "docs\check.md"
if (-not (Test-Path $checkFile)) {
    Add-Error "docs/check.md がありません。"
} else {
    $numbers = New-Object System.Collections.Generic.List[int]
    foreach ($line in Get-Content -Path $checkFile -Encoding UTF8) {
        if ($line -match '^## (\d+)\. ') {
            $numbers.Add([int]$Matches[1])
        }
    }

    if ($numbers.Count -eq 0) {
        Add-Error "docs/check.md に番号つきの見出しがありません。"
    }

    for ($i = 0; $i -lt $numbers.Count; $i++) {
        $expected = $i + 1
        if ($numbers[$i] -ne $expected) {
            Add-Error "docs/check.md の見出し番号が $expected から連続していません（見つかったのは $($numbers[$i])）。"
            break
        }
    }
}

if ($errors.Count -gt 0) {
    Write-Host "文書チェックで $($errors.Count) 件見つかりました。"
    foreach ($item in $errors) {
        Write-Host "  $item"
    }
    exit 1
}

Write-Host "文書チェック: 問題なし（Markdown $($markdownFiles.Count) ファイル）"
exit 0
