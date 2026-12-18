# RecoveryTools: дамп кода и инструменты восстановления Death Park

Папка лежит вне `Assets/`, поэтому Unity её не импортирует. Скрипты писались для среды восстановления, и пути внутри них абсолютные: `/home/user/park/...`. Если запускаете в другом месте, поправьте пути.

## Содержимое
- `il2cpp_dump/` — дамп кода игры из `libil2cpp.so` и `global-metadata.dat` (метаданные v31):
  - `il2cppdumper/`: dump.cs, script.json (71 782 метода с адресами), stringliteral.json, il2cpp.h и il2cpp_ghidra.h (с исправлением явной раскладки структур), DummyDll;
  - `diffable-cs/`: объявления всех типов от Cpp2IL с атрибутами полей;
  - `ghidra_decomp/` и `readable/`: декомпиляция Ghidra по классам, в `readable/` с подставленными строками и выведенными TypeInfo (`TypeInfo~X`);
  - `DONE`, `DECOMP_ALL_DONE`, `TOOLCHAIN.txt`: состав дампа и как он получен. Бинарник защищён Google PairIP: TypeInfo-слоты зашифрованы, их типы выведены из кода.
- `tools/`:
  - `ghidra_scripts/`: скрипты headless-декомпиляции;
  - `il2cpp_scripts/`: постобработка декомпиляции, дизассемблер, эмуляция;
  - `run_ghidra_import.sh`, `run_ghidra_decompile.sh`: запуск;
  - `libcheck/`: проверка сторонних библиотек на точное совпадение с APK (скрипты, исходник ApiDump на Cecil, результаты в `out/`).
- `apktools/`: Python-экспорт из APK через UnityPy. Скрипты выгружают:
  - эталон объектов сцен;
  - компоненты и индекс компонентов;
  - поля всех MonoBehaviour (дерево типов из IL2CPP, с исправлением выравнивания `m_Enabled`);
  - RenderSettings, настройки ламп и lightmaps (dLDR → HDR);
  - сравнение с Unity.
- `chatgpt/`: пакет для ChatGPT (107 классов), его сборщик и инструкции.
- `reports/libraries/`: доказательства точного совпадения библиотек (ugui 2.0.0, PostProcessing 3.5.4, Timeline 1.8.12, AI Navigation 2.0.13, UIEffect v3.2.0), API Lean Localization.

## Сторонние программы
Они не входят в репозиторий, их нужно скачать отдельно:

| Программа | Версия | Для чего |
|---|---|---|
| Unity Editor | 6000.0.66f2 (changeset b20bc5da3050) | проект |
| Ghidra | 11.4.2 | декомпиляция `libil2cpp.so` |
| Il2CppDumper | 6.7.46 (net6) | имена, сигнатуры, адреса |
| Cpp2IL | 2022.1.0-pre-release.21 | атрибуты полей (ISIL для этого бинарника неверен) |
| AssetRipper | 2.0.0 | конвертация анимаций, микшера, NavMesh, light probes (результат сверен с APK) |
| Python | 3, UnityPy 1.25, TypeTreeGeneratorAPI 0.0.10, lz4, capstone, unicorn | извлечение и проверки |

Сам APK (`com.eg.deathpark`, SHA-256 `de9e3112…cdcb`) в репозиторий не входит.
