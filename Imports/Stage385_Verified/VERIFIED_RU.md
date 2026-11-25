# Stage38.5: проверено, повторно не восстанавливать

Источник: `ParkProject_Stage38_5_OriginalBoneMotionRecovery.zip` (Drive пользователя). SHA-256 архива: `9040d8b06e38c0fd1279493311d96cb1d522816950e4e0b5bc32c4f61947bd12`. Внутренние SHA256 архива сошлись.
Проверено 25.11.2026 независимым чтением APK (UnityPy, строгий режим). Скрипт для повтора проверки: `Tools/Stage371/verify_stage385_animation.py`.

## ✅ EXACT: совпадает с APK, больше не извлекать
- **13 AnimationClip клоуна** (`sharedassets0.assets`, pathId 983–994 и 1004): Agony, Clown Attack Choke/Hammer/Hand/Low, Clown Idle, Clown LookAround, Clown Run, Clown Scream, Clown Sprint, Clown Walk left/right, Clown Walk.
  - Сверено: имя, частота, начало и конец, форма dense, все dense-, constant- и streamed-значения (129 227 чисел), 130 привязок кривых в каждом клипе (path hash, attribute, typeID), события `Step`.
  - Расхождений 0.
  - Данные: `DecodedAnimation/clip_*.json`.
- **Avatar SClown (1133, 99 узлов) и PennyClown (1132, 72 узла)**: родители, ID узлов, avatarPose и defaultPose (разница 0.0), карта humanBoneIndex. Данные: `Avatar_*_Decoded.json`.

## ⛔ Не использовать (по правилу «только из APK»)
- `ClownMechanics/Runtime/*`. Это придуманный ИИ клоуна:
  - скорости 2/3, поиск 5 с, дистанция 0.75 и blendSeconds взяты не из APK;
  - сам автор пишет, что «original detection and story conditions are not known».
- `AnimatorController_Reconstruction.cs`. Это новый контроллер, а не оригинальный.
- `Humanoid_Retargeting.cs` и «математическая гипотеза» перевода muscle-каналов в кости.

## Осталось сделать (данные уже есть, извлекать заново не нужно)
- Создать из этих данных настоящие Unity AnimationClip. Для гуманоида редактор хранит именно muscle-кривые, поэтому перенос значений может быть точным, без гипотезы о костях.
- Оригинальный AnimatorController (state machine, переходы, параметры) из APK. Этим занимается агент ассетов.
- NavMesh в пакете частичный: «512 / 100 unresolved».
