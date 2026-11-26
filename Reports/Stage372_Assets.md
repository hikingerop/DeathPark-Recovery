# Stage 37.2: assets referenced by the scenes, from the APK

Branch `stage371-assets`. All data comes from `com.eg.deathpark_209_rs (1).apk` (Unity 6000.0.66f2, IL2CPP arm64).
Converter used: AssetRipper 2.0.0 (linux_x64 release, SHA-256 `6f5d4352…384e`, run headless on 127.0.0.1 only, under
`/home/user/park/tools`). Its output was treated as untrusted. Every converted object was mapped back to its APK object and checked
against an independent UnityPy reading of the APK. MonoBehaviour-based assets (Timeline, PostProcessing, game data) were not
converted by AssetRipper. Their fields were read from the APK with IL2CPP-generated type trees and applied field by field in Unity.

Index: `Assets/ParkProject/Recovery372/AssetIndex.json`. It maps each APK key `"<file>:<pathId>"` to an object with `path`, `guid`,
`fileID`, `type`, `source`, and `verified` or `pending`. It holds 1,527 entries.
Pipeline: `Tools/Stage372/run_stage372.sh`. Unity tools: `ParkStage372Build` (build, fixes, wiring, dump), `ParkStage372Wiring`, `ParkStage372Dump`.

## Summary

| Type | Extracted | Verified vs APK | Wired in scenes (12 + 5 Walk) | Exact? |
|---|---|---|---|---|
| AnimationClip | 187 | 187/187 EXACT | through 5 controllers and 167 timeline tracks | yes, with the precision notes below |
| AnimatorController | 5 (AnimatorOverrideController: none in the APK) | 5/5 EXACT | `m_Controller` 9/9 | yes (editor layout not in the APK) |
| Avatar | 18 | 18/18 EXACT (`m_Avatar`, TOS) | `m_Avatar` 120/120 | runtime data yes; `m_HumanDescription` reconstructed |
| Legacy Animation | 4 components | APK has no clips on them (`m_Animation` null, `m_Animations` empty) | nothing to wire | yes |
| TimelineAsset | 32 assets + 322 tracks/playable assets | 11,567 field values applied; 0 unmatched; 0 unresolved | `m_PlayableAsset` 43/43; `m_SceneBindings` 353 entries (keys 335/335; values 312/312, 41 are null in the APK) | yes; 1 director's 2 exposed references not wired |
| Sprite | 149 built + 6 built-in | 149/149 EXACT in Unity (rect, pivot, border, PPU, texture, texture rect, mesh, packed flag, physics shape); 6/6 built-in EXACT | via your importer (723 Image refs) | yes |
| Font | 2 TTF + built-in LegacyRuntime | TTF bytes = APK `m_FontData`; names and size EXACT | via your importer (564 refs) | yes |
| UI materials | 400 index entries | existing Recovery351/Stage356 assets | via your importer | from earlier stages |
| AudioMixer | 1 mixer, 12 groups, 7 snapshots, 14 effects | 308/308 snapshot values EXACT and bound to the right parameters | `OutputAudioMixerGroup` 143/143 | values yes; editor-only parts generated (see losses) |
| PostProcessing | 1 profile (Bloom, Grain, ChromaticAberration); PostProcessResources | profile: 51 values, 0 unmatched; resources: 110/110 references equal the package 3.5.4 asset | via your importer (150 refs) | yes |
| Mesh (MeshFilter gap) | 7 (all empty in the APK: 0 vertices) | 7/7 EXACT | 13/13 | yes |
| NavMeshData | 6 | 6/6 EXACT (tiles, hashes, settings) | `NavMeshSettings.m_NavMeshData` 7/7; 2 NavMeshSurface refs are in the index | yes |
| LightProbes | 10 | 10/10 EXACT | 10/10 through `Stage372SceneDataRestore` | yes |
| Cubemap | 5 | native YAML with the APK's ASTC 6×6 bytes, size, mips and settings | 3 ReflectionProbe + 2 generated skybox reflections, through `Stage372SceneDataRestore` | yes (bytes) |
| OcclusionCullingData | 0 | referenced by level4/level5 (`sharedassets4:312`, `sharedassets5:42`), but **absent from the APK** | not wired | static renderer (599/312) and portal (11/43) lists are exported in `SceneData/Occlusion` |
| Game ScriptableObjects | 26 ItemData + 5 managers built | fields from the APK type trees; 0 unresolved refs | (InventoryItem.item etc. via your importer) | see pending |

Verification gate: `bash Tools/Stage371/verify_scenes.sh` prints **PASS**. Mismatches are `renderer.lightmapIndex=2`, the same as the baseline. No regressions.
Check of the Stage38.5 package: `verify_stage385_animation.py` still reports EXACT (129,227 values). My converted versions of the 13 clown clips and 2 avatars are EXACT against the same APK data.

## Animation: how it was verified, and its precision limits
- `verify_animation.py` decodes the APK clips itself: streamed Hermite frames, dense samples, constants, and the discrete (PPtr) curves of Unity 6. It compares them with the imported `.anim` files:
  - name, sample rate, wrap mode, legacy flag, bounds, all clip settings, and every event field;
  - every binding: path CRC32, attribute (CRC32, transform kind, or humanoid muscle index), class, script;
  - every key.
- Totals: 3,218 bindings (2,860 humanoid muscle curves); 53,267 streamed keys; 34,784 dense samples; 526 constants; 2 material-swap PPtr keys; 23 events.
- Muscle names are checked against Unity's own `HumanTrait.MuscleName`. 22 clips are humanoid. They are stored as editor muscle curves with the values copied, with no bone-space conversion. Unity loads them as `humanMotion`.
- What the APK cannot restore exactly:
  - Streamed keys: value, time and out-slope are copied bit-exact. The in-slope is recomputed from the cubic coefficients (max relative error 5.9e-8).
  - Tangent modes and weights are not stored in a build. The converter writes Free tangents, unweighted.
  - 8 step keys (constant segments): the key value is the end value of the previous segment. Max absolute difference from the runtime value: 3.7e-7.
  - Dense curves (7 clips, 602 curves): values at each sample are bit-exact. AssetRipper wrote flat tangents. I set linear slopes, so the curve between samples matches the runtime's linear interpolation.
  - Derived muscle-clip data (delta pose, start/stop X, average speeds, value deltas) is recomputed by Unity at import. It is not copied.
  - `m_EditorCurves` is empty; the runtime curve sets are the source. Unity reports the bindings and keys; 187/187 clips load, none empty.
  - Fixes made on top of AssetRipper:
    - `m_Mirror`: AssetRipper always writes 0. Clip "Crawl" is mirrored in the APK; fixed.
    - 1 binding path was unknown to AssetRipper. CRC32 0x5F1FFD9C = `цепь_прямая`: a unique match in the APK scene hierarchies; fixed.
    - UI and DoorKnock curve script references were remapped to the ugui 2.0.0 and game-code MonoScripts.
- Controllers: `verify_controllers.py` checks parameters (names, types, defaults), layers, states, every transition, conditions, motions and the default state against the runtime ControllerConstant and TOS. All 5 are EXACT. Not in the APK: state/graph positions, transition names, solo/mute flags (defaults).
- Avatars: the whole AvatarConstant and the TOS are deep-equal to the APK for all 18. `m_HumanDescription` is editor-only and was reconstructed by the converter. Unity reports all 18 valid; 3 are humanoid.

## Other losses and notes
- Sprites: 117 APK sprites are late-bound to the "HUD Atlas" SpriteAtlas.
  - Their atlas render-data entry (atlas texture, rects, offsets, settings, uvTransform) is merged into `m_RD`. That is the binding the engine performs at runtime. Rect, pivot, border, mesh and physics shape are unchanged.
  - No `.spriteatlas` was created: the source textures are not in the APK. The atlas is listed in the index.
  - AssetRipper's own sprite export changed rects and pivots, so it was **not** used.
- AudioMixer:
  - Exposed names `SoundVolume` and `MusicVolume` were recovered: the CRC32 of IL2CPP string literals equals the APK name hashes. AssetRipper had written placeholders.
  - The 7 Duck Volume parameters are named from Unity's effect definitions, in DSP order.
  - The editor needs an Attenuation effect in every group. 6 were added to groups that have none in the runtime constant; they carry no data.
  - Effect GUIDs, group colours and views are generated: they are not in the APK.
- Timeline:
  - Tracks are sub-assets of each `.playable`. Rebuilding recreates their local IDs, so run the wiring again afterwards (`RunAllBatch` does both).
  - The Park director `m_ExposedReferences` has 2 entries (hashed names only). No ControlPlayableAsset exists in the APK, so they are unused. Not wired.
- Light probes, reflection cubemaps and the generated skybox reflection were delivered by the scene's LightingDataAsset, which the APK does not contain.
  - They are applied on load by `Recovery372/SceneData/Stage372SceneDataRestore` (same pattern as Stage371LightmapRestore). It sits on the same GameObject.
  - The skybox reflection is applied as custom reflection mode with the APK cubemap.
- Pending:
  - 88 `Sound` and 52 `HintInfo` ScriptableObjects: their classes are not in the project yet. The data is in `GameData/GameData.json`; `ParkStage372Build` creates them once the classes exist.
  - Unmatched fields of the recovered manager classes: `AudioManager.sounds`, `EnemyManager.enemyPrefab`, `EnemyManager.pennywisePrefab`, `PlayerManager.playerPrefab`.

## Reports
`Reports/Stage372_Verify_{Animation,Controllers,Assets,Mixer,UI}.json`, `Reports/Stage372_Build.json`,
`Assets/ParkProject/Stage371_Generated/Reports/Stage372_Wiring.json`, inputs in `Reports/Stage372_Data/`.
