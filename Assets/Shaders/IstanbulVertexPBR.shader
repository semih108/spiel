Shader "SonYolculuk/Vertex PBR" {
 Properties {
 _Color ("Color",Color)=(1,1,1,1)
 _MainTex ("Albedo",2D)="white"{}
 _BumpMap ("Normal",2D)="bump"{}
 _BumpScale ("Normal strength",Float)=1
 _MetallicGlossMap ("Metallic Smoothness",2D)="white"{}
 _OcclusionMap ("Occlusion",2D)="white"{}
 _Metallic ("Metallic",Range(0,1))=0
 _Glossiness ("Smoothness",Range(0,1))=.4
 _EmissionColor ("Emission",Color)=(0,0,0,1)
 }
 SubShader {
 Tags {"RenderType"="Opaque"}
 LOD 250
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 #pragma shader_feature_local _NORMALMAP
 #pragma shader_feature_local _METALLICGLOSSMAP
 sampler2D _MainTex,_BumpMap,_MetallicGlossMap,_OcclusionMap;
 fixed4 _Color,_EmissionColor;half _Metallic,_Glossiness,_BumpScale;
 struct Input {float2 uv_MainTex;fixed4 color:COLOR;};
 void surf(Input IN,inout SurfaceOutputStandard o){
 fixed4 c=tex2D(_MainTex,IN.uv_MainTex)*_Color*IN.color;
 o.Albedo=c.rgb;o.Alpha=1;o.Metallic=_Metallic;o.Smoothness=_Glossiness;
 #ifdef _NORMALMAP
 o.Normal=UnpackScaleNormal(tex2D(_BumpMap,IN.uv_MainTex),_BumpScale);
 #endif
 #ifdef _METALLICGLOSSMAP
 fixed4 packed=tex2D(_MetallicGlossMap,IN.uv_MainTex);o.Metallic=packed.r;o.Smoothness=packed.a*_Glossiness;
 #endif
 o.Occlusion=tex2D(_OcclusionMap,IN.uv_MainTex).g;o.Emission=_EmissionColor.rgb*IN.color.rgb;
 }
 ENDCG
 }
 Fallback "Standard"
}
