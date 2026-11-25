# Stage 37.1 — the game's own shaders, restored from the APK

Branch `stage371-shaders`. The 1,807 material slots that used the hand-written approximations
`ParkProject/Stage307/SourceInformedDiffuse` and `ParkProject/Stage34/EGNormalSpecularApprox` (plus the 15
`EG/Specular` slots that fell back to `Standard`) now use shaders generated from the APK's own compiled programs.
The approximations have been deleted.

| Shader | APK object | Scene slots | Materials |
|---|---|---|---|
| `Mobile/DiffuseX` | `globalgamemanagers.assets` path 4 | 795 | 45 |
| `EG/Diffuse` | `sharedassets0.assets` path 953 | 535 | 37 |
| `EG/Diffuse Color` | `sharedassets2.assets` path 129 | 234 | 14 |
| `EG/Cutout` | `sharedassets2.assets` path 127 | 139 | 12 |
| `EG/Normal Specular` | `sharedassets2.assets` path 128 | 87 | 8 |
| `EG/Specular` | `sharedassets4.assets` path 275 | 15 | 3 |

Slot counts are taken from `Reports/Stage371_Verification.json` after the switch. I picked the objects by resolving the
`m_Shader` PPtr of every APK Material. All 75 `Mobile/DiffuseX` materials point to `globalgamemanagers.assets:4`.
`unity_builtin_extra` also has a second `Mobile/DiffuseX` (path 4800000). It has half the variants and no material
references it, so I did not use it.

No other non-built-in shader is used by a scene renderer. `UI/Hidden/UI-Effect-HSV` and `UI/Hidden/UI-Effect-Shiny`
belong to two UI materials that are not in the generated scenes, so I did not restore them (see "Open issues").

## How the shaders are built

`Tools/Stage371/extract_original_shaders.py` is the generator. Run it with `python3 -I`:

- `python3 -I Tools/Stage371/extract_original_shaders.py /home/user/park/apk Assets/ParkProject/Shaders/Original Reports/Stage371_Shaders/OriginalShaders_Manifest.json`
- The same command with `--check` first rebuilds everything in memory. It fails if any committed file differs. The
  current state passes.

The generator reads two sources with UnityPy.

- **`m_ParsedForm`** gives:
  - Properties: names, descriptions, attributes, flags, defaults. Float defaults are written as the shortest text that
    parses back to the same float32.
  - SubShader tags and LOD.
  - Every Pass: name, tags exactly as stored (for example `"LIGHTMODE"="FORWARDBASE"`), and render state. The state
    lines are Cull, ZTest, ZWrite, ZClip, Blend (colour and alpha), BlendOp, ColorMask, Offset and AlphaToMask. Every
    one is written explicitly, even at its default value. Stencil is written only when it differs from the serialized
    default.
  - Fallback.

  The generator stops with an error on any state it cannot represent, for example a per-RT blend, legacy fog or
  legacy lighting.
- **GLES3x platform blob** (platform 9, LZ4 blocks, blob version 202012090). From it the generator takes the
  `kShaderGpuProgramGLES3` program of every variant of every pass. All three graphics tiers are checked to be
  identical. The keyword set stored in each program is checked against `m_KeywordIndices`. Vulkan/SPIR-V programs are
  not used.

Generated files are in `Assets/ParkProject/Shaders/Original/*.shader`. Each pass is a `GLSLPROGRAM` block.
`Reports/Stage371_Shaders/OriginalShaders_Manifest.json` records:

- the source file and its SHA-256, and the path id;
- the SHA-256 of the decompressed GLES3 blob;
- for each variant: its keywords, blob entry, byte length and SHA-256;
- every edit made to program text.

### Variants (all of them are in the files)

| Shader / pass | LightMode | GLES3 variants | Keywords that vary (`#pragma multi_compile`) |
|---|---|---|---|
| Mobile/DiffuseX FORWARD | ForwardBase | 48 | DIRECTIONAL (always), FOG_LINEAR, INSTANCING_ON, LIGHTMAP_ON, LIGHTPROBE_SH, SHADOWS_SCREEN, VERTEXLIGHT_ON |
| Mobile/DiffuseX DEFERRED | Deferred | 16 | INSTANCING_ON, LIGHTMAP_ON, LIGHTPROBE_SH, UNITY_HDR_ON |
| EG/Diffuse, EG/Diffuse Color FORWARD | ForwardBase | 24 each | DIRECTIONAL, FOG_LINEAR, LIGHTMAP_ON, LIGHTPROBE_SH, SHADOWS_SCREEN, VERTEXLIGHT_ON |
| EG/Diffuse, EG/Diffuse Color FORWARD | ForwardAdd | 26 each | {DIRECTIONAL, DIRECTIONAL_COOKIE, POINT, POINT_COOKIE, SPOT}, FOG_LINEAR, SHADOWS_CUBE, SHADOWS_DEPTH, SHADOWS_SCREEN, SHADOWS_SOFT |
| EG/Cutout FORWARD | ForwardBase | 5 | DIRECTIONAL, LIGHTMAP_ON, LIGHTPROBE_SH, VERTEXLIGHT_ON |
| EG/Normal Specular, EG/Specular FORWARD | ForwardBase | 12 each | DIRECTIONAL, LIGHTMAP_ON, LIGHTPROBE_SH, SHADOWS_SCREEN, VERTEXLIGHT_ON |
| EG/Normal Specular, EG/Specular FORWARD | ForwardAdd | 13 each | {light type}, SHADOWS_CUBE, SHADOWS_DEPTH, SHADOWS_SCREEN, SHADOWS_SOFT |

That is 219 GLES3 variants in total.

These keywords do **not** occur in any kept variant: DIRLIGHTMAP_*, DYNAMICLIGHTMAP_ON, SHADOWS_SHADOWMASK,
LIGHTMAP_SHADOW_MIXING, FOG_EXP, FOG_EXP2 and EDITOR_VISUALIZATION. The original build stripped them, so they are not
declared. Unity ignores them for these shaders, which is the same result the device gets.

A keyword combination that the declarations allow but the APK has no program for reaches
`#error "... the APK has no GLES3 variant for this keyword combination"`. The engine never requested such a
combination in any test render or in any of the 72 scene frames: there were 0 GLSL compile failures.

Other properties of the generated shaders, all as in the APK:

- **EG/Cutout:** queue Transparent, `Blend SrcAlpha OneMinusSrcAlpha`, `ColorMask RGB`, `ZWrite Off`. Its fallback
  `EG/Mobile/Diffuse` is missing from the APK as well. Unity logs "fallback shader not found", the same as in the
  original build.
- **Fallbacks:** `Mobile/VertexLit` provides the ShadowCaster pass, and `Specular` maps to Legacy Specular. Both are
  Unity built-ins from the same 6000.0.66f2 version as the APK.
- **`_GlossMap` default:** the default texture name `"gloss"` is kept verbatim.

## Exactly what differs from the original text

The math is unchanged. Every byte of every variant's vertex text and fragment text is the APK text, apart from the one
recorded move in point 2. The self-check reverses that move and compares SHA-256 with the APK program for all 219
variants.

1. **Split into stages (lossless).** An hlslcc GLES3 program has this form:
   `#ifdef VERTEX\n<V>\n#endif\n#ifdef FRAGMENT\n<F>\n#endif\n`
   The editor's GLSLPROGRAM compiler lifts every `#ifdef VERTEX` / `#ifdef FRAGMENT` section out of its context. I
   found this out: a first version that wrapped whole programs in `#if` failed with redeclaration errors. So each pass
   has one VERTEX section and one FRAGMENT section, and each section holds one `#if <exact keyword set>` branch per
   variant. The `<V>` and `<F>` texts are verbatim. The generator asserts that reassembly is byte-exact and that every
   body is balanced in `#if`/`#endif`.
2. **One move, `Mobile/DiffuseX` only.** In its 32 INSTANCING_ON variants there are 42 stage texts. Each one contains
   the same 3 lines:
   `#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE / \t#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2 / #endif`
   I moved them once to the top of the stage section. The reason: the editor GL runtime rewrites every use of that
   name after the first `#ifndef`/`#define` pair in a source, so a second copy turns into `#ifndef 2`. I confirmed this
   from the driver's input via `MESA_SHADER_DUMP_PATH`. Each move is recorded in the manifest (stage and offset).
3. **Added text, none of it inside a variant:**
   - header comments and one `// variant N stage: ...` comment per branch;
   - the `#pragma multi_compile` lines, which declare exactly the keywords seen in the variants. A keyword present in
     every variant is declared alone. A set of keywords of which every variant has exactly one (the light type) is
     declared as one group. Every other keyword is declared as `__ KEYWORD`.
   - the `#ifdef`/`#if`/`#elif`/`#else`/`#error`/`#endif` selection lines;
   - the ShaderLab wrapper written from `m_ParsedForm`.

Unity also transforms the source in the editor on its own. I did not do any of this; it is visible in the driver dumps:

- it comments out `#version 300 es` and prepends `#version 450`, its own defines (`#define DIRECTIONAL 1` and so on)
  and `GLSLSupport.glslinc`;
- it hoists `#extension GL_EXT_shader_texture_lod`;
- it replaces `UNITY_RUNTIME_INSTANCING_ARRAY_SIZE` in array declarations with the instance array size.

Because the code runs as desktop GLSL 4.50, the `mediump`/`lowp` qualifiers have no effect: everything is computed at
full float precision. On many phones `mediump` is fp16. See "Open issues".

## How uniform binding was verified

**1. GLSL-vs-HLSL probe.** The probe pair is in `Assets/ParkProject/Editor/Stage371/Probes/`, generated by
`Tools/Stage371/make_uniform_probes.py` and run by `ParkStage371UniformProbe.RunBatch`.

- `UniformProbeGLSL` declares every built-in exactly as the APK programs do: `vec4 hlslcc_mtx4x4unity_ObjectToWorld[4]`,
  `hlslcc_mtx4x4unity_WorldToShadow[16]`, `sampler2DShadow` / `samplerCubeShadow hlslcc_zcmp_ShadowMapTexture`,
  `UNITY_LOCATION` samplers, and the same `#define` preamble.
- `UniformProbeHLSL` reads the same values through Unity's own includes.
- Both render the same renderer under the same lights. Each probe index writes one value to a float target.

85 probes cover:

- the matrices: ObjectToWorld, WorldToObject, MatrixVP, MatrixV, WorldToShadow[4], WorldToLight;
- `_WorldSpaceCameraPos`, `_WorldSpaceLightPos0`, `_LightColor0`;
- SH: `unity_SHAr` through `unity_SHC`;
- `unity_LightmapST`, `unity_Lightmap_HDR`, `unity_FogColor`, `unity_FogParams`;
- `_LightShadowData`, `unity_ShadowFadeCenterAndType`, `_LightPositionRange`, `_LightProjectionParams`, `_ShadowOffsets[4]`;
- `unity_WorldTransformParams`, `unity_4LightPos*`, `unity_4LightAtten0`, `unity_LightColor[8]`;
- material values;
- samples of `_MainTex`, `unity_Lightmap`, `_LightTexture0` and `_LightTextureB0`;
- three shadow-comparison samples;
- the selected keyword set.

The six setups are: realtime with shadows, lightmapped, vertex lights, point light with shadows, spot light with
shadows, and a second directional light.

**Result: 85/85 identical in all 6 setups** (`Reports/Stage371_Shaders/uniform_probe/summary.txt` and one JSON per
setup). One probe, the shadow-map size, is informational. The keyword probes show that GLSLPROGRAM `multi_compile`
selects the same variant as Unity's own shader.

Two limits on this run:

- In the final run the point and spot setups had no active shadow caster for the add pass (`SHADOWS_CUBE`/`SHADOWS_DEPTH`
  read 0 in both twins). Shadowed add-pass variants are covered elsewhere: the test renders compiled and used them for
  all four add-pass shaders (driver dump: 8 sources each with `SHADOWS_CUBE`, `SHADOWS_DEPTH` and `SHADOWS_SOFT`).
- An earlier probe run bound a 128×128 cube shadow map with identical results. Those logs were not kept.

**2. End-to-end cross-check.** Unity's built-in `Mobile/Diffuse` is also in the APK as GLES3 code. I generated it with
the same tool (`--reference`) as `Hidden/Stage371/APK Mobile Diffuse`, in an Editor folder for verification only. I
rendered it next to the editor's own glcore compile of the built-in source, which is the same Unity version.

The setups were: realtime + soft shadows + SH + linear fog, lightmapped, point/spot light, and vertex lights. The
results are **pixel-identical** (maximum difference 1/255, mean 0.0):

- `Reports/Stage371_Shaders/renders/crosscheck_compare.json`
- `Reports/Stage371_Shaders/renders/crosscheck_apk_*.png`
- `Reports/Stage371_Shaders/renders/crosscheck_editor_builtin_*.png`

This shows that the whole path matches Unity's own result: verbatim GLSL, binding, keyword selection, lightmap decode,
shadows and fog.

**3. Instancing.** I rendered six objects sharing the instanced `Mobile/DiffuseX` material "blood drop"
(`sharedassets4:23`, used 12 times in scene 04). Instancing on and instancing off gave identical images, maximum
difference 1/255 (`renders/instancing_on_vs_off_compare.json`). The driver dump shows that the INSTANCING_ON programs
were compiled and used.

## Two environment changes the original code needs (both from APK evidence)

### 1. Lightmaps as the APK stores them

The APK lightmaps are `Texture2D` objects with `m_LightmapFormat = 1` (DoubleLDR), ASTC 8×8 with a full mip chain. The
GLES3 code decodes them as `unity_Lightmap_HDR.x * rgb`. The project's Radiance `.hdr` copies are re-encoded by the
Standalone importer as RGBM, even though Lightmap Encoding is set to Low. The probe measured `unity_Lightmap_HDR = (5,1,0,1)`.

In that state the original code renders 5× too bright with blocky artifacts:
`renders/testobjects_lightmap_with_RGBM_hdr_lightmap_WRONG.png`.

The fix has three parts:

- `Tools/Stage371/export_lightmaps_dldr.py` writes the APK image bytes unchanged, with SHA-256, to
  `Stage371_Generated/LightmapsDLDR/Source/`.
- `ParkStage371DldrLightmaps.Build` turns them into `Texture2D` assets with the same format, mips, sampler settings and
  `m_LightmapFormat = 1`. The probe then reads `unity_Lightmap_HDR = (2,1,0,0)`, which is the gamma dLDR decode.
- The ten `Stage371LightmapRestore` components now reference these assets. This is a 1-line edit per scene, made in
  place by `ParkStage371OriginalShaders`. `ParkStage371LightingRestore.Load` prefers them, so a full pipeline re-run
  gives the same result.

Built-in shaders decode these lightmaps the same way (2·a·rgb with a = 1). Scene frames that show only built-in
shaders are unchanged; for example, Bedroom spawn 1 has a difference of 0.0.

Mip 0 decoded with texture2ddecoder differs by at most 1/255 from the Stage 35.6 PNG decode. That is decoder rounding.
The GPU now decodes the original ASTC bytes itself.

### 2. No screen-space shadow collection

The APK's SHADOWS_SCREEN code samples `_ShadowMapTexture` through `unity_WorldToShadow`. That is the mobile path
(`UNITY_NO_SCREENSPACE_SHADOWS`), and the APK's built-in Mobile/Diffuse and Standard programs do the same. With the
default Standalone tier settings, the editor binds the screen-space shadow mask instead. Original code then shows no
shadows: the cross-check differs by up to 182/255, see `renders/crosscheck_compare_screenspace_shadows.json` and
`*_screenspace_shadows_WRONG.png`.

`ProjectSettings/GraphicsSettings.asset` now sets the Standalone tiers 1–3 to `useCascadedShadowMaps: 0`, applied by
`ParkStage371OriginalShaders`. This also makes the built-in shaders use the device's shadow path.

## Material switch

`ParkStage371OriginalShaders.RunBatch` (menu: "Park Project/Stage 37.1/Use Original APK Shaders") did the following.
The report is `Stage371_Generated/Reports/OriginalShaders.json`.

- **Scope:** 119 materials, chosen with `OriginalMaterialShaders.json` as the authority. The manifest has an empty
  shader name for the 3 `EG/Specular` materials.
- **Shader:** set to the restored shader.
- **Saved properties:** cleared. This removes approximation-only values such as `_UseTint`, `_UseCutout`, `_HasBump`
  and `_Cull`, and the `_NORMALMAP` keyword. The APK values from `Recovery351/MaterialManifest.json` are then applied
  for every property the shader has.
- **`_BumpMap`:** uses the original texture (XYZ texels, default import). The APK code decodes it as `rgb*2-1`. The
  `NormalMaps/` copies are imported as Unity normal maps, which are swizzled on Standalone.
- **Queue:** comes from the APK or the shader. The 12 EG/Cutout materials are now at 3000 (Transparent), as in the
  original.
- **Pipeline consistency:** `ParkStage370MaterialPolicy`, the Stage35.6 importer and the Stage35.3 importer now give the
  same result on a re-run.

**`verify_scenes.sh` result: PASS.** Totals are unchanged from the baseline (9,074 objects, no regressions). Shader slot
counts are now Mobile/DiffuseX 795, EG/Diffuse 535, EG/Diffuse Color 234, EG/Cutout 139, EG/Normal Specular 87 and
EG/Specular 15.

## Renders (all in `Reports/Stage371_Shaders/renders/`)

- **Test objects:** `testobjects_{realtime,lightmap,pointlight,vertexlit}.png`. From left to right: Mobile/DiffuseX,
  EG/Diffuse, EG/Diffuse Color, EG/Cutout, EG/Normal Specular, EG/Specular, then the built-ins Legacy Diffuse and
  Mobile/Diffuse. The lighting per image:
  - realtime: directional light with soft shadows, SH, fog;
  - lightmap: the APK lightmap;
  - pointlight: forward-add point and spot light with shadows;
  - vertexlit: VERTEXLIGHT_ON.
- **Cross-check:** `crosscheck_*.png` and `crosscheck_compare*.json`.
- **Scenes:** `scenes_before_left_after_right.png` shows 8 spawn frames, approximation on the left and original on
  the right. `scenes_before_after_compare.json` has the metrics for all 72 frames. The full frames are in
  `Logs/Stage371_Shaders_Before` and `Logs/Stage371_Shaders_After`, which are not committed. In the generated scenes
  the original shaders render noticeably darker than the approximations. The mean absolute difference is 0–36/255 per
  frame. Nothing is missing or magenta.

## Tools (reproducible)

| Step | Command |
|---|---|
| Shaders | `python3 -I Tools/Stage371/extract_original_shaders.py <apk> Assets/ParkProject/Shaders/Original Reports/Stage371_Shaders/OriginalShaders_Manifest.json` (`--check` to verify) |
| Lightmap bytes | `python3 -I Tools/Stage371/export_lightmaps_dldr.py <apk> <project>` then `-executeMethod ParkProject.EditorTools.ParkStage371DldrLightmaps.BuildBatch` |
| Switch | `-executeMethod ParkProject.EditorTools.ParkStage371OriginalShaders.RunBatch` |
| Binding probe | `python3 -I Tools/Stage371/make_uniform_probes.py Assets/ParkProject/Editor/Stage371/Probes`; `xvfb-run … -force-glcore -executeMethod ParkProject.EditorTools.ParkStage371UniformProbe.RunBatch [-probeLightmap <asset>]` |
| Renders | `xvfb-run … -force-glcore -executeMethod ParkProject.EditorTools.ParkStage371ShaderRender.RunBatch -renderLabel L -renderItems "a=shader:EG/Diffuse;b=mat:<path>[\|shader]" -renderSetups "realtime;lightmap;pointlight;vertexlit" -renderLightmap <asset>`; compare with `Tools/Stage371/compare_renders.py` |
| Compile check | `ParkStage371ShaderProbe.RunBatch -probeShaders "EG/Diffuse;..."` |

`ParkStage371SettingsGuard` restores QualitySettings and tier settings after the probe and render tools. They leave
`ProjectSettings` untouched.

## Open issues (what could not be made exact)

- **Precision.** The editor runs the GLES 3.0 code as desktop GLSL 4.50, where `mediump` is full fp32. On fp16 mobile
  GPUs the device results differ slightly (banding, specular pow). This cannot be reproduced on desktop GL.
- **Only tested on Mesa llvmpipe (OpenGL 4.5 core).** Other drivers were not tested. The GLSLPROGRAM path only runs on
  OpenGL (glcore/GLES). A Vulkan, D3D or Metal editor would show these materials as errors. Vulkan SPIR-V programs
  exist in the APK but are not used.
- **Absent keyword combinations** (for example LIGHTMAP_ON with VERTEXLIGHT_ON, or two SHADOWS_* together) hit
  `#error`. On the device Unity would pick the "closest" stripped variant by its own rules. None of these combinations
  were requested in any test or scene render.
- **Deferred pass.** The DEFERRED pass of Mobile/DiffuseX is included but untested, because all cameras render forward.
- **Render state.** It is written explicitly from `m_ParsedForm`, but I did not read it back from a compiled build. An
  AssetBundle round trip compared with UnityPy was not done.
- **Darker scenes.** The scenes are darker than with the approximations. The pipeline is proven equivalent to Unity's
  own compile, so I believe the difference comes from the approximations' math. It has not been compared with device
  screenshots, because none are available.
- **Mip chain.** Lightmaps now use the APK mip chain. Other textures still use editor-generated mips and DXT
  recompression, as before. Not changed here.
- **UI shaders not restored.** `UI/Hidden/UI-Effect-HSV` and `UI/Hidden/UI-Effect-Shiny` are third-party (UIEffect).
  Their materials are not in the scenes. The tool can add them to `TARGETS`, but their ColorMask and Stencil property
  references have not been tested.
- **`Stage371Json.cs.meta`** is untracked. Unity generated it here, and I left it uncommitted so it cannot conflict with
  the other worktree.
