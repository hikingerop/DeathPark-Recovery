# Library exact-match verification (com.eg.deathpark, Unity 6000.0.66f2)
Method: API (types/fields/methods/properties/attributes), string literals per method (ARM64 code), callees per method, MonoScript source-file table; package identity from PackageCache hash = registry tarball sha1.

| Library | Verdict |
|---|---|
| com.unity.ugui | EXACT 2.0.0 (198 types, 854 fields, 1905 methods, 0 mismatches) |
| TextMeshPro | UNDECIDABLE — fully stripped, unused |
| com.unity.postprocessing | EXACT 3.5.4 (3.4.0 NOT EXACT: 10 mismatches) |
| UIEffect | EXACT git v3.2.0 (7ed4146); v3.1.0 NOT EXACT (16 mismatches); shaders HSV/Shiny match |
| com.unity.timeline | EXACT 1.8.12 |
| com.unity.ai.navigation | EXACT 2.0.13 |
| Lean.Localization | API exported (LeanLocalization_API.json); likely 1.3.x ≤ 1.3.7; not provable without original package |

Not needed for gameplay/visuals: ads (CAS), IAP (Unity.Purchasing, RuStore), Firebase, Play Games, NiceVibrations, Graphy, ProBuilder (editor tool), Newtonsoft.Json.
UIEffect materials UI-Effect-HSV/Shiny: restore from APK (differ from git only in unused properties).
Supporting data: verdicts.json and *_versions.json in this folder; tools in /home/user/park/tools/libcheck/.
