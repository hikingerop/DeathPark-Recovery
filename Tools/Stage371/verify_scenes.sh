#!/usr/bin/env bash
# Stage37.1 scene verification gate: every generated scene is dumped from Unity and compared object-by-object
# with ground truth exported from the APK. Fails if any metric got worse than the stored baseline.
# Usage: bash Tools/Stage371/verify_scenes.sh /path/to/Unity [--render] [--update-baseline]
set -uo pipefail
UNITY="$1"; shift || true
P="$(cd "$(dirname "$0")/../.." && pwd)"
RENDER=0; UPDATE=0
for a in "$@"; do [[ $a == --render ]] && RENDER=1; [[ $a == --update-baseline ]] && UPDATE=1; done
rm -rf "$P/Logs/Stage371_Audit"; mkdir -p "$P/Logs"
"$UNITY" -batchmode -nographics -quit -projectPath "$P" -executeMethod ParkProject.EditorTools.ParkStage371SceneAudit.RunBatch -logFile "$P/Logs/Stage371_Verify_Unity.log"
code=$?
if grep -qE "error CS|Scripts have compiler errors" "$P/Logs/Stage371_Verify_Unity.log"; then echo "FAIL: compile errors"; exit 2; fi
[[ $code -ne 0 ]] && { echo "FAIL: Unity exit $code"; exit 2; }
n=$(ls "$P/Logs/Stage371_Audit"/Unity_*.json 2>/dev/null | wc -l)
[[ $n -ne 12 ]] && { echo "FAIL: expected 12 scene dumps, got $n"; exit 2; }
python3 -I "$P/Tools/Stage371/compare_audit.py" "$P/Reports/Stage371_GroundTruth" "$P/Logs/Stage371_Audit" "$P/Reports/Stage371_Verification.json" > "$P/Logs/Stage371_Verify_Compare.txt" || { echo "FAIL: compare"; exit 2; }
python3 -I - "$P" "$UPDATE" <<'PY'
import json, sys
P, update = sys.argv[1], sys.argv[2] == "1"
cur = json.load(open(f"{P}/Reports/Stage371_Verification.json"))
base_path = f"{P}/Reports/Stage371_Verification_Baseline.json"
try: base = json.load(open(base_path))
except FileNotFoundError: base = None
t = cur["totals"]; cov = cur["componentCoverage"]
print(f"objects compared: {t.get('objects', 0)}")
mism = {k: v for k, v in t.items() if k != "objects" and not k.startswith("driven")}
print("mismatches:", sum(mism.values()), "|", ", ".join(f"{k}={v}" for k, v in sorted(mism.items(), key=lambda kv: -kv[1])[:12]))
print("component coverage:", ", ".join(f"{k} {v['unity']}/{v['apk']}" for k, v in cov.items()))
worse = []
if base:
    bt = base["totals"]
    if t.get("objects", 0) < bt.get("objects", 0): worse.append(f"objects {bt.get('objects')} -> {t.get('objects')}")
    for k, v in t.items():
        if k != "objects" and v > bt.get(k, 0): worse.append(f"{k}: {bt.get(k, 0)} -> {v}")
    for k, v in base["componentCoverage"].items():
        if cov.get(k, {}).get("unity", 0) < v["unity"]: worse.append(f"coverage {k}: {v['unity']} -> {cov.get(k, {}).get('unity', 0)}")
    better = [f"{k}: {bt[k]} -> {t.get(k, 0)}" for k in bt if k != "objects" and t.get(k, 0) < bt[k]]
    better += [f"coverage {k}: {v['unity']} -> {cov[k]['unity']}" for k, v in base["componentCoverage"].items() if k in cov and cov[k]["unity"] > v["unity"]]
    print("improved:", "; ".join(better) or "none")
if worse:
    print("FAIL: regressions:", "; ".join(worse)); sys.exit(1)
if update or base is None:
    json.dump(cur, open(base_path, "w"), indent=1, ensure_ascii=False); print("baseline updated")
print("PASS")
PY
rc=$?
if [[ $RENDER -eq 1 ]]; then
  rm -rf "$P/Logs/Stage371_Spawns"
  xvfb-run -a -s "-screen 0 1920x1080x24" "$UNITY" -batchmode -quit -force-glcore -projectPath "$P" -executeMethod ParkProject.EditorTools.ParkStage371SpawnDiagnostics.RunBatch -logFile "$P/Logs/Stage371_Spawns.log"
  echo "renders: $(ls "$P/Logs/Stage371_Spawns"/*.png 2>/dev/null | wc -l) frames in Logs/Stage371_Spawns"
fi
exit $rc
