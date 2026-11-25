Shader "ParkProject/Stage307/SourceInformedDiffuse" {
 Properties {
  _MainTex ("Albedo", 2D) = "white" {}
  _Color ("Tint", Color) = (0.5,0.5,0.5,1)
  [Toggle] _UseTint ("Source declares tint", Float) = 0
  [Toggle] _UseCutout ("Alpha clipping", Float) = 0
  _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
  [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Cull [_Cull]
  LOD 150
  CGPROGRAM
  #pragma surface surf Lambert addshadow fullforwardshadows
  #pragma target 3.0
  sampler2D _MainTex;
  fixed4 _Color;
  half _UseTint, _UseCutout, _Cutoff;
  struct Input { float2 uv_MainTex; };
  void surf(Input IN, inout SurfaceOutput o) {
   fixed4 sampleColor=tex2D(_MainTex, IN.uv_MainTex);
   if (_UseCutout > 0.5) clip(sampleColor.a - _Cutoff);
   o.Albedo = sampleColor.rgb * lerp(fixed3(1,1,1), _Color.rgb, saturate(_UseTint));
   o.Alpha = 1;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
