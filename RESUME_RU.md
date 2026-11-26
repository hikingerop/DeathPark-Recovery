# Точка продолжения (если работа прервалась из-за лимитов)

Сбросы лимитов пользователя: **4:10** и **9:20 по Москве** (26.11; на оба поставлены напоминания). После сброса — продолжить с этого места.

## Где что
- Проект (master, git): `/home/user/park/project`. Unity 6000.0.66f2: `/opt/unity/6000.0.66f2/Editor/Unity`, лицензия Unity Personal активна (аккаунт пользователя).
- APK разобран: `/home/user/park/apk` (level0..11, sharedassets0..11.assets, globalgamemanagers*). Скрипты Python: `/home/user/park/apktools` (копии в `project/Tools/Stage371`).
- Проверка сцен (обязательна после каждого изменения): `bash Tools/Stage371/verify_scenes.sh /opt/unity/6000.0.66f2/Editor/Unity [--render]` — 12 сцен против эталона APK, падает при регрессии.
- Правило пользователя: только из APK; стороннее — только при доказанном точном совпадении. Не из APK → `_Quarantine_NotFromAPK`.

## Сделано
- Освещение (lightmaps dLDR, Gamma, bakingOutput ламп), ProjectSettings из APK (теги/слои/физика/время/качество/звук/ввод/navmesh/тиры), теги и тени объектов.
- Поля всех 5 547 MonoBehaviour прочитаны (`Recovery371/Scripts`).
- Импорт движковых компонентов из APK (Camera, Rigidbody, Particles, Canvas, Animator и др. — 100 % покрытие типов), `Recovery371/Components`.
- Сверка расширена: UI сравнивается по якорям/размерам, корневые Canvas экранного режима — управляемые, пустые слоты материалов из APK — точное совпадение.

## В работе в момент записи
- Пересвязка освещения после импорта компонентов + проверка сцен с новым baseline.
- Агенты (каждый в своей ветке):
  - шейдеры из GLSL APK → `/home/user/park/wt/shaders`, ветка `stage371-shaders`;
  - код дверей/ключей/триггеров (Cpp2IL/дизассемблер) → `/home/user/park/wt/gamecode`, ветка `stage371-gamecode`, дамп в `/home/user/park/il2cpp_dump` (`DONE` по завершении);
  - точная проверка библиотек → `/home/user/park/reports/libraries/REPORT.md`.
  Если агенты прервались — посмотреть их коммиты в ветках и отчёты, перезапустить с места остановки.

## Дальше
1. Слить результаты агентов (после verify PASS).
2. Пакеты, совпадающие точь-в-точь (по отчёту библиотек): UI/TMP, Timeline, AI Navigation, PostProcessing, UIEffect → затем MonoBehaviour UI с точными данными.
3. Аватары/AnimatorController/AnimationClip/Timeline-ассеты/спрайты/шрифты из APK (ссылки сейчас пустые: 120 Avatar, 9 Controller, 43 PlayableAsset, 13 Mesh, 3 Cubemap).
4. Точки появления (Bedroom s1, Labirinth s0, Main Tent s1), проверка ходьбы.
5. Отдать пользователю ZIP-delta в чат.

## Важно про копии проекта (worktree)
Если `Library` скопирована из основного проекта, Unity не сопоставляет MonoScript с классами (`GetClass()=null`): метки `Stage35SourceReference` пропадают, сверка даёт 0 сцен. Лечение: закрыть Unity, `rm -rf Library/ScriptAssemblies Library/Bee`, запустить Unity снова.

## Проверено и не восстанавливать заново
- Stage38.5 (Drive пользователя): 13 клипов клоуна + Avatar SClown/PennyClown — EXACT по APK → `project/Imports/Stage385_Verified/VERIFIED_RU.md`. Код ClownMechanics из того пакета — придуман, не использовать.

## Разделение с ChatGPT (25.11)
- ChatGPT: 107 классов из `project/Tools/ChatGPT/classes.txt` (игрок, камера, укрытия, фонарик, свет/звук, HUD, меню/настройки/сохранения, катсцены/концовки). Пакет: Drive `ChatGPT_Package_DeathPark_GameCode_v1.zip` (id 15C7K_t10FOU3rx8xBwmc9XqROTC2U2L1). Эти классы не писать самим — только проверять присланный код.
- Мы: сцены, шейдеры, ассеты, двери/ключи/триггеры, клоун/враги, инвентарь/головоломки/мир, интеграция и тесты. Магазин/реклама — на паузе (решение пользователя).
- Сделано 25.11: точные пакеты (ugui 2.0.0, postprocessing 3.5.4, timeline 1.8.12, ai.navigation 2.0.13, UIEffect v3.2.0), 2712 компонентов UI/PP/UIEffect/NavMesh с данными APK (0 отличий полей).
