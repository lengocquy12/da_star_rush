Shader "StarRush/StarBarrier"
{
 Properties {
    _Power("Power warning quality time",Vector)=(1,0,1,0)
    _Impact("Impact normal and age",Vector)=(0,0,1,1)
 }
 SubShader {
  Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
  Pass {
   Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
     float4 _Power, _Impact;
   CBUFFER_END
   struct V { float4 p:SV_POSITION; float3 n:TEXCOORD0; float3 w:TEXCOORD1; float2 uv:TEXCOORD2; };
   V vert(float3 p:POSITION, float3 n:NORMAL, float2 uv:TEXCOORD0) {
     V o; o.w=TransformObjectToWorld(p);o.n=TransformObjectToWorldNormal(n);
     o.p=TransformWorldToHClip(o.w); o.uv=uv;return o;
   }
   float cells(float2 p) {
     float2 tile=float2(1,1.73205);
     float2 a=frac(p/tile)*tile-tile*.5, b=frac(p/tile+.5)*tile-tile*.5;
     float2 g=abs(dot(a,a)<dot(b,b)?a:b);
     return .5-max(g.x,dot(g,float2(.5,.866025)));
   }
   half4 frag(V i):SV_Target {
     float3 n=normalize(i.n), eye=GetWorldSpaceNormalizeViewDir(i.w);
     float edge=1-saturate(dot(n,eye));
     float rim=edge*edge;
     float y=n.y+_Power.w*.72;
     float sweep=1-smoothstep(0,.067,abs(frac(y*.62)-.5));
     float hex=0;
     if(_Power.z>.5) {
        float d=cells(i.uv*float2(24,13.8564));
        hex=(1-smoothstep(.006,.025+min(.04,fwidth(d)),d))*(1-smoothstep(.8,.98,abs(n.y)));
        if(_Power.z>1.5) hex+=.45*smoothstep(.41,.47,d);
     }
     float hit=0;
     if(_Impact.w<.55) {
        float r=length(n-_Impact.xyz);
        hit=(1-smoothstep(0,.085,abs(r-2.8*_Impact.w)) + (1-smoothstep(.04,.28,r))*1.05)*saturate(1-_Impact.w/.55);
     }
     float warn=_Power.y;
     float a=.043+rim*.84+.35*smoothstep(.65,.95,edge)+hex*(.16+.30*edge)
        +sweep*(.10+.15*edge)+warn*.1+hit*.59;
     float3 color=lerp(float3(.006,.37,1),float3(.025,1,1),saturate(edge+.3*hex+sweep));
     color=lerp(color,float3(.85,1,1),saturate(hit+rim*rim+hex*.18+warn*.35));
     // Fade near the camera as the shoulder rig compresses against a wall.
     return half4(color,saturate(a)*_Power.x*smoothstep(.18,.7,distance(i.w,_WorldSpaceCameraPos)));
   }
   ENDHLSL
  }
 }
}
