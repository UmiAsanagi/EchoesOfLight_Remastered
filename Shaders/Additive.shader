// Sprite/zarah bercahaya (tambah)
Shader "Echoes/Additive" {
Properties { [PerRendererData]_MainTex("Tex",2D)="white"{} _Boost("Boost",Float)=1 }
SubShader { Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"} Cull Off ZWrite Off Lighting Off Blend One One
Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex; float _Boost; struct A{float4 v:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;}; struct V{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
V vert(A i){V o;o.p=UnityObjectToClipPos(i.v);o.c=i.c;o.uv=i.uv;return o;}
float4 frag(V i):SV_Target{float4 t=tex2D(_MainTex,i.uv);return float4(t.rgb*i.c.rgb*t.a*i.c.a*_Boost,0);}
ENDCG } } }
