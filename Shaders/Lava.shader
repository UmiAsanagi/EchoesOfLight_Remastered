// Permukaan lava bergerak
Shader "Echoes/Lava" {
Properties { [PerRendererData]_MainTex("Tex",2D)="white"{} _Noise("Noise",2D)="gray"{} [HDR]_Hot("Hot",Color)=(3,1.5,.35,1) _Cold("Cold",Color)=(.35,.04,.08,1) }
SubShader { Tags{"Queue"="Transparent" "RenderType"="Transparent"} Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _Noise; float4 _Hot,_Cold; struct A{float4 v:POSITION;float2 uv:TEXCOORD0;}; struct V{float4 p:SV_POSITION;float2 w:TEXCOORD0;float top:TEXCOORD1;};
V vert(A i){V o;o.p=UnityObjectToClipPos(i.v);o.w=mul(unity_ObjectToWorld,i.v).xy;o.top=mul(unity_ObjectToWorld,float4(0,.5,0,1)).y;return o;}
float4 frag(V i):SV_Target{ float2 w=floor(i.w*32)/32; float d=i.top-w.y-.18+sin(w.x*1.6+_Time.y*1.5)*.08+sin(w.x*3.7-_Time.y*2.1)*.04; clip(d);
 float n=tex2D(_Noise,w*.11+_Time.y*float2(.012,.02)).r; float m=tex2D(_Noise,w*.23-_Time.y*float2(.02,-.01)+n*.2).r; float k=smoothstep(.42,.62,n*.55+m*.5); k=floor(k*5)/5; float3 c=lerp(_Cold.rgb,_Hot.rgb,k*exp(-d*.35)); if(d<.1) c=_Hot.rgb*1.5; return float4(c,1);} 
ENDCG } } }
