Shader "ParkProject/TwoSidedOpaque" {
 Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Albedo", 2D) = "white" {} _BumpMap ("Normal",2D) = "bump" {} _BumpScale("Normal Scale",Float)=1 _Glossiness("Smoothness",Range(0,1))=0 _Metallic("Metallic",Range(0,1))=0 [HDR]_EmissionColor("Emission",Color)=(0,0,0,0) }
 SubShader { Tags { "RenderType"="Opaque" } Cull Off
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows addshadow
 #pragma target 3.0
 #include "UnityStandardUtils.cginc"
 sampler2D _MainTex, _BumpMap; fixed4 _Color; half _Glossiness,_Metallic,_BumpScale; half4 _EmissionColor;
 struct Input { float2 uv_MainTex; float2 uv_BumpMap; float facing : VFACE; };
 void surf(Input IN, inout SurfaceOutputStandard o) { fixed4 c=tex2D(_MainTex,IN.uv_MainTex)*_Color; o.Albedo=c.rgb; o.Alpha=1; o.Normal=UnpackScaleNormal(tex2D(_BumpMap,IN.uv_BumpMap),_BumpScale); o.Normal.z*=IN.facing>=0?1:-1; o.Metallic=_Metallic; o.Smoothness=_Glossiness; o.Emission=_EmissionColor.rgb; }
 ENDCG
 } FallBack "Diffuse"
}
