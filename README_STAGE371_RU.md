# ParkProject — Stage37.1 (первый реальный запуск Unity + исходное освещение)

База: Stage37.0 (`ParkProject_Unity_Stage37_0_InspectionIntegration.zip`, SHA-256 `a32b9622…b710`). Это по-прежнему inspection-сборка, не играбельная оригинальная игра.

## Что проверено в настоящем Unity
- Unity 6000.0.66f2 (официальный Linux-архив, SHA-256 `68e0da9f…afddc`, совпал с копией в Drive), лицензия Unity Personal.
- `Tools/run_stage370_unity.sh` — **VERIFIED**: компиляция без ошибок, 12 сцен, 9 074 исходных объекта, отчёт `Integration.json` прошёл проверку.
- Компиляция Unity Roslyn всех сборок (PostProcessing 3.4.0 Runtime/Editor, Assembly-CSharp, Assembly-CSharp-Editor): 0 ошибок. «2 ошибки PostProcessing» из Stage37.1-отчёта Codex были ложными (нет ссылки на пакет в офлайн-проверке).

## Исправления
1. `Packages/manifest.json`: удалён несуществующий пакет `com.unity.modules.inputlegacy` — из-за него Unity не открывал проект. Старый файл: `manifest.json.stage370.bak`.
2. **Освещение (RECOVERED данные + RECONSTRUCTED загрузчик).** Stage35.6 назначал lightmaps только в памяти, после сохранения сцены они терялись (проверено: 0 lightmaps, 0 привязок во всех 17 сценах) — отсюда «чёрное» главное здание.
   - Из APK: `PlayerSettings.m_ActiveColorSpace = 0` → **Gamma**; lightmap `Lightmap-0_comp_light` (ASTC 8×8) `m_LightmapFormat = 1` → **Double LDR**.
   - PNG lightmaps Stage35.6 пересчитаны в HDR со значением `2·c` (декодирование dLDR в gamma), лежат в `Assets/ParkProject/Stage371_Generated/Lightmaps`; Unity кодирует их под платформу сам. Кодирование lightmaps: Low для Standalone и Android.
   - `Recovery371/Stage371LightmapRestore` хранит в сцене lightmaps, индексы и scale/offset и применяет их при загрузке (ExecuteAlways). Привязано 2 417 записей из APK (static-batched куски, у которых UV2 уже лежит в атласе, получают identity; 212 мешей без UV2 используют UV0 — штатное поведение Unity).
   - Из сцен APK выгружены `m_BakingOutput`, `m_CullingMask`, `m_RenderMode` и др. для всех 390 ламп (`Recovery371/LightBaking_XX.json`). 213 ламп в оригинале «только запечённые» — теперь они не светят второй раз в реальном времени.
   - Результат: средняя яркость кадра в главном здании 0,007–0,077 → 0,13–0,57; см. `Logs/Stage371_lighting_3way.png`.

## Найденные проблемы точек появления (не исправлены, см. `Stage371_Generated/Reports/Spawns.json`)
- Bedroom spawn 1: нет пола под точкой (неактивная точка).
- Labirinth spawn 0 и Main Tent spawn 1 («Лаз»): капсула игрока пересекает коллайдеры.

## Как повторить
1. Распаковать Stage37.0, затем этот delta поверх (заменить файлы).
2. `Park Project/Build Complete Game (inspection only)` (или `Tools/run_stage370_unity.sh`).
3. `Park Project/Stage 37.1/Restore Original Baked Lighting` (batch: `-executeMethod ParkProject.EditorTools.ParkStage371LightingRestore.RunBatch`).
4. Проверка: `-executeMethod ParkProject.EditorTools.ParkStage371SpawnDiagnostics.RunBatch` → `Logs/Stage371_Spawns/report.json` и кадры.

## Не сделано
Play Mode с вводом, коллизии при ходьбе, восстановление TagManager/Physics/Quality, AnimatorController, шейдеры, клоун, двери, инвентарь, Android-сборка.
