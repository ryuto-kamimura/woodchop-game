#!/usr/bin/env bash
# Run EditMode tests in batch mode. Close the Unity Editor for this project first.
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT_WIN="$(wslpath -w "${PROJECT_DIR}")"
LOG="${PROJECT_DIR}/Logs/test-run.log"
RESULTS="${PROJECT_DIR}/Logs/test-results-editmode.xml"

UNITY_EXE="$(ls -d /mnt/[c-z]/unity/*/Editor/Unity.exe 2>/dev/null | sort -V | tail -1 || true)"
if [[ -z "${UNITY_EXE}" ]]; then
  echo "Unity Editor が見つかりません。" >&2
  exit 1
fi

mkdir -p "${PROJECT_DIR}/Logs"
rm -f "${RESULTS}"

echo "EditMode テストを実行します（Unity を閉じておいてください）..."
set +e
"${UNITY_EXE}" -batchmode -nographics \
  -projectPath "${PROJECT_WIN}" \
  -runTests -testPlatform EditMode \
  -testResults "$(wslpath -w "${RESULTS}")" \
  -logFile "$(wslpath -w "${LOG}")"
STATUS=$?
set -e

if [[ -f "${RESULTS}" ]]; then
  python3 - "${RESULTS}" <<'PY'
import sys, xml.etree.ElementTree as ET
root = ET.parse(sys.argv[1]).getroot()
print(f"total={root.get('total')} passed={root.get('passed')} failed={root.get('failed')} skipped={root.get('skipped')}")
for case in root.iter('test-case'):
    if case.get('result') != 'Passed':
        print(f"  {case.get('result')}: {case.get('fullname')}")
        msg = case.find('failure/message')
        if msg is not None and msg.text:
            print('    ' + msg.text.strip().splitlines()[0])
PY
else
  echo "テスト結果が見つかりません。ログ: ${LOG}" >&2
fi

echo "ログ: ${LOG}"
if [[ ${STATUS} -ne 0 ]]; then
  echo "Unity が非 0 で終了しました (${STATUS})。" >&2
  exit "${STATUS}"
fi

# Unity often exits 0 even when tests fail; use the XML to decide.
if [[ -f "${RESULTS}" ]] && grep -q 'result="Failed"' "${RESULTS}"; then
  exit 1
fi
