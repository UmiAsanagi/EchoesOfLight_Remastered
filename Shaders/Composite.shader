// Gabungan cahaya 2D, bloom, gred warna dan vignette
Shader "Hidden/Echoes/Composite" {
Properties { _MainTex("",2D)="black"{} }
CGINCLUDE
#include "UnityCG.cginc"
sampler2D _MainTex,_LightTex,_BloomTex; float4 _MainTex_TexelSize; float4 _Ambient,_Params,_Tint; float _White;
struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
V vert(appdata_img i){V o;o.p=UnityObjectToClipPos(i.vertex);o.uv=i.texcoord;return o;}
float2 luv(float2 uv){
#if UNITY_UV_STARTS_AT_TOP
 if(_MainTex_TexelSize.y<0) uv.y=1-uv.y;
#endif
 return uv;}
float4 fLit(V i):SV_Target{float3 c=tex2D(_MainTex,i.uv).rgb;float3 l=tex2D(_LightTex,luv(i.uv)).rgb;float m=max(l.r,max(l.g,l.b));return float4(c*(_Ambient.rgb+min(l,1.35))+l*.014,saturate(m*1.7));}
float3 box(float2 uv,float s){float4 o=_MainTex_TexelSize.xyxy*float4(-s,-s,s,s);return (tex2D(_MainTex,uv+o.xy).rgb+tex2D(_MainTex,uv+o.zy).rgb+tex2D(_MainTex,uv+o.xw).rgb+tex2D(_MainTex,uv+o.zw).rgb)*.25;}
float4 fPre(V i):SV_Target{float3 c=min(box(i.uv,1),6);float b=max(c.r,max(c.g,c.b));float k=max(b-.62,0)/max(b,.0001);return float4(c*saturate(k),1);}
float4 fDown(V i):SV_Target{return float4(box(i.uv,1),1);}
float4 fUp(V i):SV_Target{return float4(box(i.uv,.5),1);}
float3 aces(float3 x){return saturate((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14));}
float4 fFin(V i):SV_Target{float4 s=tex2D(_MainTex,i.uv); float3 c=s.rgb+tex2D(_BloomTex,i.uv).rgb*_Params.y; float sat=lerp(_Params.x,max(_Params.x,1.12),s.a); float g=dot(c,float3(.2126,.7152,.0722)); c=max(0,lerp(g*float3(.94,.98,1.1),c,sat))*_Tint.rgb*_Params.w;
 c=lerp(c,aces(c*1.05),.55); float2 d=(i.uv-.5)*float2(1.1,1); c*=1-smoothstep(.25,.95,dot(d,d)*2.6)*_Params.z*1.6; c=lerp(c,float3(1.2,1.0,.72),_White); return float4(c,1);}
ENDCG
SubShader { Cull Off ZWrite Off ZTest Always
Pass{CGPROGRAM
#pragma vertex vert
#pragma fragment fLit
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert
#pragma fragment fPre
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert
#pragma fragment fDown
ENDCG}
Pass{Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment fUp
ENDCG}
Pass{CGPROGRAM
#pragma vertex vert
#pragma fragment fFin
ENDCG}
} }
