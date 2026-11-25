Shader "ParkProject/Stage312/NormalSpecularApproximation" {
 Properties {
  _MainTex ("Albedo",2D)="white" {}
  _BumpMap ("Normal",2D)="bump" {}
  _Shininess ("Shininess",Range(0.01,1))=0.534
  _Gloss ("Gloss",Range(0,2))=2
  _SpecColor ("Specular preview",Color)=(0.5,0.5,0.5,1)
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  CGPROGRAM
  #pragma surface surf BlinnPhong addshadow fullforwardshadows
  #pragma target 3.0
  sampler2D _MainTex,_BumpMap;
  half _Shininess,_Gloss;
  struct Input { float2 uv_MainTex; float2 uv_BumpMap; };
  void surf(Input i,inout SurfaceOutput o) {
   fixed4 baseColor=tex2D(_MainTex,i.uv_MainTex);
   o.Albedo=baseColor.rgb;
   o.Normal=UnpackNormal(tex2D(_BumpMap,i.uv_BumpMap));
   o.Specular=_Shininess;
   o.Gloss=_Gloss;
   o.Alpha=1;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
