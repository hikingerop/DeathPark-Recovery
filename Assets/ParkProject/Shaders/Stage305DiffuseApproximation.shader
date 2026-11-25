Shader "ParkProject/Stage305/DiffuseApproximation" {
 Properties {
  _MainTex ("Albedo", 2D) = "white" {}
  _Color ("Source tint", Color) = (1,1,1,1)
  _Cutoff ("Alpha cutoff", Range(0,1)) = 0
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
  half _Cutoff;
  struct Input { float2 uv_MainTex; };
  void surf(Input IN, inout SurfaceOutput o) {
   fixed4 c=tex2D(_MainTex,IN.uv_MainTex)*_Color;
   clip(c.a-_Cutoff);
   o.Albedo=c.rgb; o.Alpha=c.a;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
