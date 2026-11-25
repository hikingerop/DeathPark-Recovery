#!/usr/bin/env bash
# Run only with a licensed, installed Unity 6000.0.66f2. Does not bypass licensing.
set -euo pipefail
if [[ $# -ne 2 ]]; then echo 'Usage: run_stage370_unity.sh /path/to/Unity /path/to/fresh/project' >&2; exit 64; fi
UNITY="$1"; PROJECT="$(realpath "$2")"
[[ -x "$UNITY" && -f "$PROJECT/ProjectSettings/ProjectVersion.txt" ]] || { echo 'Invalid editor or project path' >&2; exit 1; }
grep -q 'm_EditorVersion: 6000.0.66f2' "$PROJECT/ProjectSettings/ProjectVersion.txt" || { echo 'Unexpected project version' >&2; exit 1; }
mkdir -p "$PROJECT/Logs"
"$UNITY" -batchmode -nographics -quit -projectPath "$PROJECT" -executeMethod ParkProject.EditorTools.ParkStage370Integration.BuildAllBatch -logFile "$PROJECT/Logs/Stage370_Unity.log"
python3 - "$PROJECT" <<'PY'
import sys,pathlib,json
root=pathlib.Path(sys.argv[1]); p=root/'Assets/ParkProject/Stage370_Generated/Reports/Integration.json'
if not p.exists(): raise SystemExit('No integration report. See Logs/Stage370_Unity.log')
r=json.loads(p.read_text());assert r['completed'] and len(r['scenes'])==12 and sum(x['sourceObjects'] for x in r['scenes'])==9074
print('Editor import validated by integration report; actual play mode still requires testing.')
PY
