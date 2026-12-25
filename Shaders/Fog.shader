// Kabus bergerak
Shader "Echoes/Fog" {
Properties { [PerRendererData]_MainTex("Tex",2D)="white"{} _Noise("Noise",2D)="gray"{} _Scale("Scale",Float)=.06 _Speed("Speed",Float)=.02 }
SubShader { Tags{"Queue"="Transparent" "RenderType"="Transparent"} Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex,_Noise; float _Scale,_Speed; struct A{float4 v:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;}; struct V{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;float2 w:TEXCOORD1;};
V vert(A i){V o;o.p=UnityObjectToClipPos(i.v);o.c=i.c;o.uv=i.uv;o.w=mul(unity_ObjectToWorld,i.v).xy;return o;}
float4 frag(V i):SV_Target{ float2 w=floor(i.w*16)/16; float n=tex2D(_Noise,w*float2(_Scale,_Scale*2.2)+_Time.y*float2(_Speed,_Speed*.3)).r*.6+tex2D(_Noise,w*float2(_Scale,_Scale*2)*2.1-_Time.y*float2(_Speed*1.4,0)).r*.4;
 float e=smoothstep(0,.35,i.uv.y)*smoothstep(1,.35,i.uv.y)*smoothstep(0,.12,i.uv.x)*smoothstep(1,.88,i.uv.x); float a=saturate((n-.3)*1.9)*e; return float4(i.c.rgb,floor(a*i.c.a*24)/24); }
ENDCG } } }
