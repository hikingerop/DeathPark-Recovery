# ParkProject — Stage35.7–35.8

Основа: неизменённый Stage35.6. Новые ресурсы получены из предоставленного APK; WAV — результат декодирования FSB5, не синтез. Предыдущий проект не удалён.

## Звук

173 WAV (48 IMA ADPCM, 125 Vorbis); исходный ресурс, смещение, PathID, размер, SHA-256, частота и сэмплы проверены. Для 22 Vorbis setup ID найдены точные CRC32-совпадения: в APK и/или локальной libvorbis. Все 125 Vorbis сверены через два декодера, до 1 LSB PCM16. ADPCM декодирован через FFmpeg с учётом 64 сэмплов Xbox IMA на блок, проверены заголовки и количество сэмплов. Независимой сверки ADPCM через vgmstream нет. На слух в игре не проверялось.

Подтверждены пять массивов ClownFootsteps (22 звука): Concrete 5, Dirt 5, Metal 5, Wood 4, Trash 3. Slime не подтверждён. Названия других категорий — эвристика по имени; Unclassified не означает, что ресурс потерян.

AudioIntegration.json: 156 источников, 98 прямых ссылок на клипы, 58 исходно пустых ссылок, 624 кривые. 143 ссылки на микшеры пока не восстановлены. Оригинальное динамическое назначение клипов не восстановлено.

## Анимации

186/187 AnimationClip: декодированы streamed, dense, constant, generic bindings, события. 1 packed/discrete формат не разобран. Данные — SourceOriginal/DecodedAnimation. 47 root-only Transform клипов подготовлены к созданию .anim-превью (вычисление оригинальных полиномов в моменты кадров, линейная интерполяция между отсчётами; не точный оригинальный граф). Не привязаны к сценам и контроллерам. Humanoid, Avatar retargeting и AnimatorController ещё не восстановлены.

## Unity

Версия проекта 6000.0.66f2. Распаковать полный ZIP в новый каталог и открыть в Unity. Если используются отдельные пакеты, сначала распаковать Stage35.6, затем пакет CodeAndAnimationDelta и аудио-пакет в корень проекта. Не запускать с предыдущими несохранёнными сценами.

Меню `Park Project/Stage 35.7/Build all inspection scenes with decoded audio` создаёт отдельные копии 12 inspection-сцен Stage35.6 с аудио; если сцены Stage35.6 отсутствуют, сначала вызывает его генератор. Импорт WAV: PCM, исходная частота, число каналов и сэмплов проверяются через Unity API. Mixer routing не подменяется произвольным микшером. Кривые вне диапазона зажимаются.

Меню `Park Project/Stage 35.8/Build root animation previews` создаёт 47 .anim-превью.

Для batchmode: `-executeMethod ParkProject.EditorTools.ParkStage357AudioImporter.BuildAllBatch` и отдельно `-executeMethod ParkProject.EditorTools.ParkStage358AnimationPreview.Build`.

Unity Editor в текущей среде отсутствует. C# и сцены не компилировались/не запускались. Играбельная версия не подтверждена. Отчёт: Reports/Stage358_Verification.json.

## Воспроизводимость

Для инструментов stage357/358 используются Python 3, numpy, soundfile, FFmpeg, libvorbis/libvorbisenc. Парсер stage351_recover.py и stage35_inventory.py уже находятся в Tools полного проекта. stage357_vorbis_setup.py генерирует временные setup packets из APK и локального libvorbis; они не включены в этот ZIP. Затем stage357_decode.py, stage357_bind_audio.py, stage358_decode_animation.py, stage358_prepare_root_clips.py, stage358_verify_package.py. Подробные аргументы через --help. stage357_bind_audio выполняется один раз на свежем результате декодирования, поскольку переносит WAV в подтверждённые категории.
