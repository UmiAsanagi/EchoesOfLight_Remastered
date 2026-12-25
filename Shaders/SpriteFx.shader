// Sprite dengan kilat, kelabu, hancur dan ayunan angin
Shader "Echoes/Sprite" {
Properties { [PerRendererData]_MainTex("Tex",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _Flash("Flash",Float)=0 [HDR]_FlashColor("FlashColor",Color)=(1,1,1,1) _Gray("Gray",Float)=0 _Dissolve("Dissolve",Float)=0 [HDR]_EdgeColor("Edge",Color)=(3,1.6,.6,1) _Sway("Sway",Float)=0 }
SubShader { Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane"} Cull Off ZWrite Off Lighting Off Blend One OneMinusSrcAlpha
Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
sampler2D _MainTex; float4 _MainTex_TexelSize; float4 _MainTex_ST; fixed4 _Color; float _Flash,_Gray,_Dissolve,_Sway; float4 _FlashColor,_EdgeColor;
struct A{float4 v:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;}; struct V{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
V vert(A i){V o; float3 w=mul(unity_ObjectToWorld,i.v).xyz; w.x+=sin(_Time.y*1.7+w.x*.9)*_Sway*i.uv.y+sin(_Time.y*3.1+w.x*2.3)*_Sway*.35*i.uv.y; o.p=mul(UNITY_MATRIX_VP,float4(w,1)); o.c=i.c*_Color; o.uv=TRANSFORM_TEX(i.uv,_MainTex); return o;}
float h21(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float4 frag(V i):SV_Target{ float4 t=tex2D(_MainTex,i.uv); float4 c=t*i.c; float g=dot(c.rgb,float3(.3,.59,.11)); c.rgb=lerp(c.rgb,g*float3(.8,.85,1.0),saturate(_Gray)); c.rgb=lerp(c.rgb,_FlashColor.rgb,saturate(_Flash));
 if(_Dissolve>0.001){ float n=h21(floor(i.uv*_MainTex_TexelSize.zw/2)); clip(n-_Dissolve); c.rgb=lerp(c.rgb,_EdgeColor.rgb,step(n,_Dissolve+.12)); }
 c.rgb*=c.a; return c; }
ENDCG } } }
