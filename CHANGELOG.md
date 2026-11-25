# Stage 33.0
- Unique triangle ownership mapping, preserved geometry.
- Editor object inspection, reference selection and non-destructive prefab extraction.
- Offline roundtrip and generated-scene verification hooks.
- Verified 120 Animator links; disabled authorized asset slots.
- 94 ParticleSystem/Renderer pairs verified.
- Boat control and reset.
- No Unity runtime validation.

# Changelog

## 32.0
- Fix orphan mesh 77 in P309; placed candidates 192040, source unchanged.
- Retain generated asset references on regeneration, including shared skybox.
- New opt-in normal/specular preview, lightmap A/B, exact index compaction.
- Inactive reference scene: 2439 transforms, 26 disabled AudioSources, 1152 disabled primitive collider candidates.
- 22 supplied procedural WAV in five manual banks; no original audio media added.
- New shader, component, FSB5, geometry and collider evidence; animation/particle reconstruction remains pending.
- Stage32.0 is the only default enabled build scene. Unity Editor not run.

# Changelog

## 31.1
- Added opt-in wheel and boat visual motion, source-derived pivots from previous report.
- Added Editor scene audit. Numerical orbit/pivot tests run offline.

## 31.0
- Added 121 light metadata rows with Transform world positions and rotations; 53 realtime candidates, optional alternative to prior light catalog.

## 30.9
- Packed mesh decoder; 102 packed meshes in sharedassets3 passed checks; 115/118 prior unresolved nonbatch renderer rows readable. Added 17,855 triangle UV2 matches.

## 33.1 — Runtime Compile Check
- Реальная компиляция 9 runtime C# файлов, exit 0, без диагностик.
- ParkStage304Toggle: null-safe Behaviour reference.
- Editor и шейдеры не скомпилированы; исходная геометрия не изменена.
