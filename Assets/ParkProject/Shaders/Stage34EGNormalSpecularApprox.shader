// Source-informed APPROXIMATION for EG/Normal Specular (profile 124).
// The original ShaderLab program is not recovered. The Stage34 offline audit holds its unmodified serialized shader object.
Shader "ParkProject/Stage34/EGNormalSpecularApprox"
{
    Properties
    {
        _MainTex ("Source Albedo", 2D) = "white" {}
        _Color ("Source Tint", Color) = (1,1,1,1)
        _BumpMap ("Optional Original Normal", 2D) = "bump" {}
        _GlossMap ("Optional Original Gloss", 2D) = "white" {}
        _HasBump ("Original Normal Present", Float) = 0
        _HasGlossMap ("Original Gloss Present", Float) = 0
        _BumpScale ("Normal Strength", Range(0,2)) = 1
        _Shininess ("Source Shininess", Range(0.01,1)) = 0.534
        _Gloss ("Source Gloss", Range(0,4)) = 2
        _GlossMapScale ("Source Gloss Scale", Range(0,2)) = 0.574
        _SpecColor ("Specular Tint", Color) = (0.5,0.5,0.5,1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 250
        Cull [_Cull]
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf BlinnPhong addshadow fullforwardshadows
        #include "UnityStandardUtils.cginc"
        sampler2D _MainTex, _BumpMap, _GlossMap;
        fixed4 _Color;
        half _BumpScale, _Shininess, _Gloss, _GlossMapScale, _HasBump, _HasGlossMap;
        struct Input { float2 uv_MainTex; float2 uv_BumpMap; float2 uv_GlossMap; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 albedo = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = albedo.rgb;
            o.Alpha = 1;
            if (_HasBump > 0.5)
                o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_BumpMap), _BumpScale);
            else
                o.Normal = fixed3(0,0,1);
            half glossTex = (_HasGlossMap > 0.5) ? tex2D(_GlossMap, IN.uv_GlossMap).r : 1;
            o.Specular = _Shininess;
            o.Gloss = _Gloss * lerp(1, glossTex * _GlossMapScale, saturate(_HasGlossMap));
        }
        ENDCG
    }
    FallBack "Diffuse"
}
