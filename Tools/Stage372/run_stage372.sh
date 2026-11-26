#!/usr/bin/env bash
# Stage37.2 pipeline (APK -> Recovery372 assets -> scene wiring). Run from the project root.
# Usage: bash Tools/Stage372/run_stage372.sh <Unity> <apk work dir> <AssetRipper ExportedProject/Assets> [assetripper port]
# Step 0 (only to regenerate the mapping): start AssetRipper 2.0.0 headless (--port N --headless), POST /LoadFile with the APK,
# POST /Export/UnityProject, then run map_assetripper.py with that port. The committed Reports/Stage372_Data/ar_map.json is
# the mapping used for this stage.
set -euo pipefail
UNITY="$1"; APK="$2"; AR="$3"; PORT="${4:-}"
D=Reports/Stage372_Data; T=Tools/Stage372; V=Reports
[[ -n "$PORT" ]] && python3 -I $T/map_assetripper.py "$PORT" "$APK" "$AR" $D/ar_map.json
python3 -I $T/census.py "$APK" . $D/census.json
python3 -I $T/export_shared_monobehaviours.py "$APK" $D/shared_mb.json
# verification of the converter output against the APK (needs muscle_names.json from a Unity dump: HumanTrait.MuscleName)
python3 -I $T/verify_controllers.py "$APK" "$AR" $D/ar_map.json $V/Stage372_Verify_Controllers.json
python3 -I $T/verify_simple_assets.py "$APK" "$AR" $D/ar_map.json $V/Stage372_Verify_Assets.json "sharedassets2.assets:93,sharedassets3.assets:351,sharedassets3.assets:290,sharedassets3.assets:282,sharedassets3.assets:304,sharedassets3.assets:268,sharedassets6.assets:32"
# project assets
python3 -I $T/build_recovery372.py "$APK" "$AR" $D/ar_map.json $D/shared_mb.json $D/census.json .
python3 -I $T/build_sprites.py .
python3 -I $T/export_wiring.py $D/census.json .
python3 -I $T/export_occlusion.py "$APK" .
python3 -I $T/annotate_index.py "$APK" . $V
# Unity: PostProcessing/Timeline/GameData build, mixer fix, scene wiring, dump
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -executeMethod ParkProject.EditorTools.ParkStage372Build.RunAllBatch -logFile Logs/Stage372_All_Unity.log
# verification of the project files and of Unity's view of them
python3 -I $T/verify_animation.py "$APK" "$AR" $D/ar_map.json $D/muscle_names.json $V/Stage372_Verify_Animation.json .
python3 -I $T/verify_unity_ui.py . $V/Stage372_Verify_UI.json
python3 -I $T/annotate_index.py "$APK" . $V
bash Tools/Stage371/verify_scenes.sh "$UNITY"
