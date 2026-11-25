#!/usr/bin/env python3
"""Writes two verification-only probe shaders (they live under an Editor folder and never ship):
  Hidden/Stage371/UniformProbeGLSL : GLSLPROGRAM, uniforms declared exactly as in the APK GLES3 programs
                                     (hlslcc_mtx4x4 matrix arrays, hlslcc_zcmp shadow samplers, same types).
  Hidden/Stage371/UniformProbeHLSL : CGPROGRAM twin that reads the same built-ins through Unity's own includes.
Both output, for material float _ProbeIndex = i, the value of probe i as a float4. Rendering both under the same
lights/renderer and comparing proves the GLSL declarations receive exactly what Unity binds for its own shaders.
Usage: python3 -I Tools/Stage371/make_uniform_probes.py <outDir>"""
import sys, os

# (glsl expression, hlsl expression, label)
P = []
P.append(("KW0", "KW0", "LIGHTMAP_ON LIGHTPROBE_SH SHADOWS_SCREEN VERTEXLIGHT_ON"))
P.append(("KW1", "KW1", "FOG_LINEAR DIRECTIONAL POINT SPOT"))
P.append(("KW2", "KW2", "POINT_COOKIE DIRECTIONAL_COOKIE SHADOWS_DEPTH SHADOWS_CUBE"))
P.append(("KW3", "KW3", "SHADOWS_SOFT FORWARDADD 0 0"))
def mat(name, glsl, n=4, hl=None):
    for j in range(n):
        if n == 4: P.append((f"hlslcc_mtx4x4{glsl}[{j}]", f"transpose({hl or glsl})[{j}]", f"{glsl} col{j}"))
        else: P.append((f"hlslcc_mtx4x4{glsl}[{j}]", f"transpose({hl or glsl}[{j//4}])[{j%4}]", f"{glsl}[{j//4}] col{j%4}"))
mat(0, "unity_ObjectToWorld"); mat(0, "unity_WorldToObject"); mat(0, "unity_MatrixVP"); mat(0, "unity_MatrixV")
mat(0, "unity_WorldToShadow", 16); mat(0, "unity_WorldToLight")
for g, h in [("vec4(_WorldSpaceCameraPos, 0.0)", "float4(_WorldSpaceCameraPos, 0)"), ("_WorldSpaceLightPos0", None), ("_LightColor0", None),
             ("unity_SHAr", None), ("unity_SHAg", None), ("unity_SHAb", None), ("unity_SHBr", None), ("unity_SHBg", None), ("unity_SHBb", None), ("unity_SHC", None),
             ("unity_LightmapST", None), ("unity_Lightmap_HDR", None), ("unity_FogColor", None), ("unity_FogParams", None),
             ("_LightShadowData", None), ("unity_ShadowFadeCenterAndType", None), ("_LightPositionRange", None), ("_LightProjectionParams", None),
             ("_ShadowOffsets[0]", None), ("_ShadowOffsets[1]", None), ("_ShadowOffsets[2]", None), ("_ShadowOffsets[3]", None),
             ("unity_WorldTransformParams", None), ("unity_4LightPosX0", None), ("unity_4LightPosY0", None), ("unity_4LightPosZ0", None), ("unity_4LightAtten0", None)]:
    P.append((g, h or g, g))
for i in range(8): P.append((f"unity_LightColor[{i}]", f"unity_LightColor[{i}]", f"unity_LightColor[{i}]"))
P.append(("_MainTex_ST", "_MainTex_ST", "_MainTex_ST"))
P.append(("_Color", "_Color", "_Color"))
P.append(("texture(_MainTex, vec2(0.37, 0.61))", "tex2D(_MainTex, float2(0.37, 0.61))", "sample _MainTex"))
P.append(("texture(unity_Lightmap, vec2(0.37, 0.61))", "UNITY_SAMPLE_TEX2D(unity_Lightmap, float2(0.37, 0.61))", "sample unity_Lightmap"))
P.append(("LIGHTTEX0", "LIGHTTEX0", "sample _LightTexture0"))
P.append(("texture(_LightTextureB0, vec2(0.3, 0.3))", "tex2D(_LightTextureB0, float2(0.3, 0.3))", "sample _LightTextureB0"))
P.append(("SHADOWSIZE", "SHADOWSIZE", "info: size of _ShadowMapTexture (HLSL GetDimensions on a comparison texture is not reliable)"))
for k, pt in enumerate(["vec3(0.0, 0.0, 2.0)", "vec3(0.3, -0.2, 2.0)", "vec3(-0.4, 0.1, 2.0)"]):
    P.append((f"SHADOWCMP({pt})", f"SHADOWCMP({pt.replace('vec3', 'float3')})", f"shadow compare at {pt}"))

KW_DEFS = """
#ifdef LIGHTMAP_ON
#define K_LM 1.0
#else
#define K_LM 0.0
#endif
#ifdef LIGHTPROBE_SH
#define K_SH 1.0
#else
#define K_SH 0.0
#endif
#ifdef SHADOWS_SCREEN
#define K_SS 1.0
#else
#define K_SS 0.0
#endif
#ifdef VERTEXLIGHT_ON
#define K_VL 1.0
#else
#define K_VL 0.0
#endif
#ifdef FOG_LINEAR
#define K_FL 1.0
#else
#define K_FL 0.0
#endif
#ifdef DIRECTIONAL
#define K_DI 1.0
#else
#define K_DI 0.0
#endif
#ifdef POINT
#define K_PO 1.0
#else
#define K_PO 0.0
#endif
#ifdef SPOT
#define K_SP 1.0
#else
#define K_SP 0.0
#endif
#ifdef POINT_COOKIE
#define K_PC 1.0
#else
#define K_PC 0.0
#endif
#ifdef DIRECTIONAL_COOKIE
#define K_DC 1.0
#else
#define K_DC 0.0
#endif
#ifdef SHADOWS_DEPTH
#define K_SD 1.0
#else
#define K_SD 0.0
#endif
#ifdef SHADOWS_CUBE
#define K_SC 1.0
#else
#define K_SC 0.0
#endif
#ifdef SHADOWS_SOFT
#define K_SO 1.0
#else
#define K_SO 0.0
#endif
"""

def expr(e, lang, add):
    v4 = "vec4" if lang == "glsl" else "float4"
    if e == "KW0": return f"{v4}(K_LM, K_SH, K_SS, K_VL)"
    if e == "KW1": return f"{v4}(K_FL, K_DI, K_PO, K_SP)"
    if e == "KW2": return f"{v4}(K_PC, K_DC, K_SD, K_SC)"
    if e == "KW3": return f"{v4}(K_SO, {1.0 if add else 0.0}, 0.0, 0.0)"
    if e == "LIGHTTEX0": return "LIGHTTEX0_SAMPLE"
    if e == "SHADOWSIZE": return "SHADOWSIZE_VALUE"
    if e.startswith("SHADOWCMP("): return f"vec4(ShadowCmp({e[10:-1]}))" if lang == "glsl" else f"ShadowCmp({e[10:-1]}).xxxx"
    if e.startswith("texture(") or e.startswith("tex2D(") or e.startswith("UNITY_SAMPLE"): return e
    return f"{v4}({e})"

GLSL_DECL = """
uniform vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform vec4 hlslcc_mtx4x4unity_WorldToLight[4];
uniform vec3 _WorldSpaceCameraPos;
uniform mediump vec4 _WorldSpaceLightPos0;
uniform mediump vec4 _LightColor0;
uniform mediump vec4 unity_SHAr;
uniform mediump vec4 unity_SHAg;
uniform mediump vec4 unity_SHAb;
uniform mediump vec4 unity_SHBr;
uniform mediump vec4 unity_SHBg;
uniform mediump vec4 unity_SHBb;
uniform mediump vec4 unity_SHC;
uniform vec4 unity_LightmapST;
uniform mediump vec4 unity_Lightmap_HDR;
uniform mediump vec4 unity_FogColor;
uniform vec4 unity_FogParams;
uniform vec4 _LightShadowData;
uniform vec4 unity_ShadowFadeCenterAndType;
uniform vec4 _LightPositionRange;
uniform vec4 _LightProjectionParams;
uniform vec4 _ShadowOffsets[4];
uniform vec4 unity_WorldTransformParams;
uniform vec4 unity_4LightPosX0;
uniform vec4 unity_4LightPosY0;
uniform vec4 unity_4LightPosZ0;
uniform mediump vec4 unity_4LightAtten0;
uniform mediump vec4 unity_LightColor[8];
uniform vec4 _MainTex_ST;
uniform mediump vec4 _Color;
uniform float _ProbeIndex;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D unity_Lightmap;
#if defined(POINT_COOKIE)
UNITY_LOCATION(2) uniform highp samplerCube _LightTexture0;
#define LIGHTTEX0_SAMPLE texture(_LightTexture0, normalize(vec3(0.3, 0.5, 0.8)))
#else
UNITY_LOCATION(2) uniform highp sampler2D _LightTexture0;
#define LIGHTTEX0_SAMPLE texture(_LightTexture0, vec2(0.3, 0.3))
#endif
UNITY_LOCATION(3) uniform highp sampler2D _LightTextureB0;
#if defined(SHADOWS_CUBE)
UNITY_LOCATION(4) uniform highp samplerCube _ShadowMapTexture;
UNITY_LOCATION(5) uniform highp samplerCubeShadow hlslcc_zcmp_ShadowMapTexture;
#define SHADOWSIZE_VALUE vec4(vec2(textureSize(hlslcc_zcmp_ShadowMapTexture, 0)), 0.0, 0.0)
float ShadowCmp(vec3 p)
{
    vec3 d = p - _LightPositionRange.xyz;
    float z = length(d) * _LightPositionRange.w * 0.97;
    return texture(hlslcc_zcmp_ShadowMapTexture, vec4(d, z));
}
#else
UNITY_LOCATION(4) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(5) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
#define SHADOWSIZE_VALUE vec4(vec2(textureSize(hlslcc_zcmp_ShadowMapTexture, 0)), 0.0, 0.0)
float ShadowCmp(vec3 p)
{
    vec4 s = hlslcc_mtx4x4unity_WorldToShadow[0] * p.x + hlslcc_mtx4x4unity_WorldToShadow[1] * p.y + hlslcc_mtx4x4unity_WorldToShadow[2] * p.z + hlslcc_mtx4x4unity_WorldToShadow[3];
    s.xyz /= s.w;
    return textureLod(hlslcc_zcmp_ShadowMapTexture, s.xyz, 0.0);
}
#endif
"""

HLSL_DECL = """
#include "UnityCG.cginc"
#include "UnityLightingCommon.cginc"
float4x4 unity_WorldToLight;
float4 _ShadowOffsets[4];
float4 _MainTex_ST;
fixed4 _Color;
float _ProbeIndex;
sampler2D _MainTex;
#if defined(POINT_COOKIE)
samplerCUBE _LightTexture0;
#define LIGHTTEX0_SAMPLE texCUBE(_LightTexture0, normalize(float3(0.3, 0.5, 0.8)))
#else
sampler2D _LightTexture0;
#define LIGHTTEX0_SAMPLE tex2D(_LightTexture0, float2(0.3, 0.3))
#endif
sampler2D _LightTextureB0;
#if defined(SHADOWS_CUBE)
UNITY_DECLARE_TEXCUBE_SHADOWMAP(_ShadowMapTexture);
float4 ShadowSize() { float w, h; _ShadowMapTexture.GetDimensions(w, h); return float4(w, h, 0, 0); }
float ShadowCmp(float3 p)
{
    float3 d = p - _LightPositionRange.xyz;
    float z = length(d) * _LightPositionRange.w * 0.97;
    return UNITY_SAMPLE_TEXCUBE_SHADOW(_ShadowMapTexture, float4(d, z));
}
#else
UNITY_DECLARE_SHADOWMAP(_ShadowMapTexture);
float4 ShadowSize() { float w, h; _ShadowMapTexture.GetDimensions(w, h); return float4(w, h, 0, 0); }
float ShadowCmp(float3 p)
{
    float4 s = mul(unity_WorldToShadow[0], float4(p, 1));
    s.xyz /= s.w;
    return UNITY_SAMPLE_SHADOW(_ShadowMapTexture, s.xyz);
}
#endif
#define SHADOWSIZE_VALUE ShadowSize()
"""

BASE_KW = ["DIRECTIONAL", "__ LIGHTMAP_ON", "__ LIGHTPROBE_SH", "__ SHADOWS_SCREEN", "__ VERTEXLIGHT_ON", "__ FOG_LINEAR"]
ADD_KW = ["DIRECTIONAL POINT SPOT POINT_COOKIE DIRECTIONAL_COOKIE", "__ SHADOWS_DEPTH SHADOWS_SCREEN SHADOWS_CUBE", "__ SHADOWS_SOFT", "__ FOG_LINEAR"]

def body(lang, add):
    lines = []
    for i, (g, h, label) in enumerate(P):
        e = expr(g if lang == "glsl" else h, lang, add)
        # flat ifs: a deep if/else-if chain is mis-compiled by Mesa llvmpipe after ~80 levels
        lines.append(f"    if (i == {i}) r = {e}; // {label}")
    return "\n".join(lines)

PREAMBLE_TEXT = """#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif"""

def glsl_pass(add):
    pragmas = "\n".join(f"#pragma multi_compile {k}" for k in (ADD_KW if add else BASE_KW))
    return (f"""GLSLPROGRAM
{pragmas}
#ifdef VERTEX
#version 300 es
in highp vec4 in_POSITION0;
void main()
{{
    gl_Position = vec4(in_POSITION0.xy * 2.0, 0.0, 1.0);
}}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
PREAMBLE
{KW_DEFS}
{GLSL_DECL}
layout(location = 0) out highp vec4 SV_Target0;
void main()
{{
    int i = int(_ProbeIndex + 0.5);
    vec4 r = vec4(-1.0);
{body("glsl", add)}
    SV_Target0 = r;
}}
#endif
ENDGLSL""").replace("PREAMBLE", PREAMBLE_TEXT)

def hlsl_pass(add):
    pragmas = "\n".join(f"#pragma multi_compile {k}" for k in (ADD_KW if add else BASE_KW))
    return f"""CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
{pragmas}
{KW_DEFS}
{HLSL_DECL}
float4 vert(float4 v : POSITION) : SV_POSITION {{ return float4(v.xy * 2.0, 0.0, 1.0); }}
float4 frag() : SV_Target
{{
    int i = (int)(_ProbeIndex + 0.5);
    float4 r = -1;
{body("hlsl", add)}
    return r;
}}
ENDCG"""

def shader(name, passfn):
    return f"""// VERIFICATION ONLY (Stage37.1 uniform-binding probe). Generated by Tools/Stage371/make_uniform_probes.py. Not game content.
Shader "{name}" {{
Properties {{
 _MainTex ("t", 2D) = "white" {{}}
 _Color ("c", Color) = (1,1,1,1)
 _ProbeIndex ("i", Float) = 0
}}
SubShader {{
 Pass {{
  Name "FORWARD"
  Tags {{ "LightMode"="ForwardBase" }}
  ZTest Always ZWrite Off Cull Off
{passfn(False)}
 }}
 Pass {{
  Name "FORWARD"
  Tags {{ "LightMode"="ForwardAdd" }}
  Blend One Zero ZTest Always ZWrite Off Cull Off
{passfn(True)}
 }}
}}
}}
"""

out = sys.argv[1]
open(os.path.join(out, "UniformProbeGLSL.shader"), "w").write(shader("Hidden/Stage371/UniformProbeGLSL", glsl_pass))
open(os.path.join(out, "UniformProbeHLSL.shader"), "w").write(shader("Hidden/Stage371/UniformProbeHLSL", hlsl_pass))
open(os.path.join(out, "UniformProbeLabels.txt"), "w").write("\n".join(l for _, _, l in P) + "\n")
print(len(P), "probes")
