# План полного восстановления Death Park из APK

Правило: всё берётся из APK. Сторонний код или пакет допускается только при доказанном точном совпадении с тем, что скомпилировано в APK. После каждого шага выполняется `verify_scenes.sh`: 12 сцен сверяются с APK, при любой регрессии шаг считается проваленным.
Статусы: ✅ сделано · 🔄 в работе (агент) · ⏳ следующее · ⛔ заблокировано.

## 0. Основа
- ✅ Unity 6000.0.66f2 и лицензия, проект открывается и компилируется.
- ✅ Обязательная сверка сцен с APK (объекты, трансформы, UI-якоря, теги, слои, компоненты, коллайдеры, свет, звук, камеры, материалы).
- ✅ Карантин всего, что сделано не из APK.

## 1. Мир сцен
- ✅ 9 074 объекта, иерархия, трансформы, слои, теги, тени.
- ✅ Коллайдеры, свет (с режимами запекания), lightmaps, AudioSource.
- ✅ Все типы движковых компонентов с точными полями: Camera, Rigidbody, Particles, Canvas, Animator, NavMeshObstacle/Agent, Occlusion*, LOD, LightProbeGroup, ReflectionProbe, PlayableDirector.
- ⏳ RenderSettings каждой сцены (туман, ambient, skybox, flare, halo): сверка с APK и исправление.
- ⏳ 91 слот материала, который в APK есть, а в проекте нет. Найти, в каких файлах APK лежат эти материалы, и извлечь.
- ⏳ 13 мешей, на которые ссылаются MeshFilter, но которых ещё нет.
- ⏳ Данные сцен, которые лежат отдельными ассетами: NavMesh (запечённая навигация клоуна), Occlusion Culling, Light Probes, кубмапы ReflectionProbe (3).

## 2. Ассеты, которых ещё нет в проекте
- ✅ Анимация клоуна, проверено точно по APK (пакет Stage38.5, `Imports/Stage385_Verified/VERIFIED_RU.md`): 13 клипов и Avatar SClown/PennyClown. Повторно не извлекать, только перевести в Unity AnimationClip.
- ⏳ Анимация (остальное):
  - 18 Avatar;
  - AnimatorController (state machine, переходы, параметры);
  - 187 AnimationClip (кривые костей и свойств, события);
  - затем привязка к 385 Animator (120 ссылок на Avatar, 9 на контроллеры).
- ⏳ Timeline: 43 PlayableAsset катсцен, их треки и привязки (335 ссылок `m_SceneBindings`). Требует пакет Timeline точной версии.
- ⏳ UI-ассеты:
  - спрайты и атласы (`HUD Atlas` и др.);
  - шрифты;
  - материалы и шейдеры UI, включая UIEffect `UI/Hidden/*`.
- ⏳ AudioMixer: группы, снапшоты, 143 маршрута AudioSource.
- ⏳ PostProcessing-профили (PostProcessVolume.sharedProfile, PostProcessLayer.m_Resources).
- ✅ Шейдеры: 6 оригинальных шейдеров игры из GLSL APK (байт-в-байт), 119 материалов переключены, lightmaps dLDR из ASTC APK; заменители удалены (слито 25.11, verify PASS).
- ⏳ Открытый вопрос: в спальне справа от точки появления 0 белый «рваный» объект после перехода на оригинальные шейдеры — определить объект и проверить.

## 3. Пакеты и сторонний код (только при точном совпадении)
- ✅ Проверено (агент «библиотеки»): ugui 2.0.0, PostProcessing 3.5.4, Timeline 1.8.12, AI Navigation 2.0.13, UIEffect v3.2.0 — EXACT; TMP вырезан.
- ✅ Подключено; 2 712 компонентов UI/PP/UIEffect/NavMeshSurface с данными APK (0 отличий полей).
- ⏳ Затем компоненты-скрипты этих библиотек на объектах с точными данными из APK:
  - UI: Image, Text, Button, ScrollRect, EventSystem и др. (2 440 шт.);
  - PostProcessing (150);
  - UIEffect (109);
  - NavMeshSurface (13).
- ⛔ Lean Localization (1 261 компонент, 355 фраз × 16 языков уже извлечены). Исходник есть только в Asset Store. Пользователь добавляет ассет в свой аккаунт (бесплатно), я скачиваю его официально и сверяю API с метаданными APK.
- Не восстанавливается (не нужно для игры, только монетизация и аналитика): реклама CAS, IAP, Firebase, RuStore, Play Games, вибрация, Graphy. По этому пункту требуется решение пользователя.

## 4. Код игры (~180 классов, ~1 570 компонентов в сценах)
Для каждого класса:
- поля точно по метаданным (имена, типы, порядок, атрибуты);
- методы переводятся из дизассемблированного кода `libil2cpp.so`, у каждого указан адрес;
- всё, в чём нет уверенности, помечено как UNCERTAIN.

Порядок систем:
1. 🔄 Двери, ключи, рычаги, ящики, триггеры, точки появления, комнаты (агент «код игры»).
2. ⏳ Игрок: управление (LookJoystick, LookMouse, JoystickLook, ButtonController, HideButton, PauseButton), камера (CameraPostProcessing, CameraFog, CameraShelter), укрытия (Shelter), фонарик (Flashlight*).
3. ⏳ Клоун и враги: EnemyLook, EnemyEars, EnemyPerks, EnemyChangeSpeed, Jack, AnimatorClownSpeedController, патрулирование, NavMesh.
4. ⏳ Инвентарь и предметы: InventoryItem, ItemDragAndDropHandler, Collectible, Gold.
5. ⏳ Свет и атмосфера: RealtimeLight, RealtimeShadow, LightsGlitch, HaloControl, Levitate, Radio, Ventilation.
6. ⏳ HUD и сообщения: Message, TriggerMessage, PerkInfo, MultiImageButton, BackgroundGradient.
7. ⏳ Меню, настройки, качество, сохранения (SaveAutomat), Managers.
8. ⏳ Катсцены и концовки: CutsceneDoor, FinalScene, сцены End*.
9. ⏳ Магазин (Shop, Coins, Tickets, Perks): логика восстанавливается, а покупки и реклама без SDK остаются заглушками. Требуется решение пользователя.

## 5. Сборка и проверка игры
- ⏳ Build Settings: 12 сцен в исходном порядке.
- ⏳ Play Mode: переходы между сценами, игровой цикл, сохранение.
- ⏳ Сравнение с оригинальным APK на телефоне пользователя (поведение по сценам).
- ⏳ Android-сборка (модуль Android Build Support 6000.0.66f2).

## 6. Выдача
- После каждой крупной стадии: ZIP-delta в чат, README, SHA-256, отчёт сверки.
