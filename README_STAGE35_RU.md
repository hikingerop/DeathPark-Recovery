# ParkProject — Stage35.0: структура всех игровых сцен из оригинального APK

## Выполнено

- **Подтверждён исходный порядок 12 сцен** по строкам оригинального `globalgamemanagers`.
- Собраны исходные Unity SerializedFile `level0`–`level11` из APK (split-сегменты соединяются в памяти; длина каждого файла сверена с заголовком Unity SerializedFile версии 22).
- Проверены заголовки и таблицы объектов; построен **точный каталог 37 774 сериализованных объектов**, из которых **9 074 GameObject**.
- Прочитаны оригинальные имена, идентификаторы `pathId`, связи на компоненты, локальные Transform/RectTransform (позиция, поворот, масштаб), иерархия родителей и активность.
- Проверены 12 графов иерархий на отсутствующих родителей и циклические связи. Созданы 12 JSON-blueprint для импортирования **каркаса** сцен в Unity Editor.
- Отдельно перечислены названия-кандидаты для сюжета и ИИ. Это основание для следующей реконструкции, **не доказательство работы логики**.

## Как использовать

1. Распаковать полный `ParkProject_Unity_Stage35_0_ReferenceHierarchy.zip` как проект Unity. Рекомендуемая версия из исходного проекта: Unity 6000.0.66f2.
2. После импорта скриптов открыть меню **Park Project → Stage 35 → Build PARK reference hierarchy** для парка или **Build ALL 12 reference hierarchies** для всех сцен.
3. Результаты (после исполнения Editor menu в Unity) появятся в `Assets/ParkProject/Scenes/Stage35_Reference/`.
4. **НЕ** использовать их как готовую игру: это **reference-only** сцены, где восстановлены названия, иерархия и локальные Transform, а не сами объекты/материалы/анимации/коллайдеры/скрипты.
5. Сравнить референсный каркас и Stage34 графику для дальнейшего связывания MeshRenderer, MeshFilter и игровых MonoBehaviour.

## Отчёты

- `Reports/Stage35_Original_Scenes_Report.json` — числа и SHA-256 всех 12 сцен.
- `Reports/Scene_Inventory.csv` — количество объектов и компонентов каждого уровня.
- `Reports/GameObjects_All.csv` — GameObject с именами и ID привязанных компонентов.
- `Reports/GameObjects_Relevant_Candidates.csv` — фильтр названий, связанных с игровыми механиками; **эвристика**.
- `Assets/ParkProject/Recovery35/SceneBlueprints/` — 12 восстановленных иерархий из оригинальных Transform (отдельные JSON-файлы).
- `Tools/stage35_inventory.py`, `Tools/stage35_blueprints.py` — воспроизводимый парсер: `python Tools/stage35_inventory.py --apk ORIGINAL.apk --out Reports` и `python Tools/stage35_blueprints.py --apk ORIGINAL.apk --out Assets/ParkProject/Recovery35/SceneBlueprints`.

## Чего ещё нет

**Не восстановлены:** скриптовая логика IL2CPP, конечные состояния заданий, навигация клоуна, Mesh и Materials в сценах-референсах, оригинальные Timeline/Animator bindings, шейдеры в исходном виде. Также **не выполнена** проверка внутри Unity Editor, поскольку Unity Editor отсутствует в среде сборки. Таким образом Stage35.0 — это достоверная реконструкция структурного каркаса, а не играбельная сборка.
