Shader "StarRush/Court"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass
  {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 clip:SV_POSITION; float3 world:TEXCOORD0;};
   V vert(float3 pos:POSITION) {
      V o; o.world=TransformObjectToWorld(pos);o.clip=TransformWorldToHClip(o.world);return o;
   }
   half ring(float r,float mid,float w){
      float aa=max(fwidth(r),.003);
      return 1-smoothstep(w-aa*.5,w+aa*.5,abs(r-mid));
   }
   half4 frag(V i):SV_Target {
      float2 p=i.world.xz;
      float2 uv=abs(frac(p*.5)-.5);
      float r=length(p);
      float gridWeight=1-smoothstep(.009,.009+max(.002,fwidth(p.x)+fwidth(p.y))*.32,.5-max(uv.x,uv.y));
      half3 blue=half3(.025,.22,.77), sun=half3(1,.53,.058);
      half3 floorColor=lerp(half3(.65,.79,.94),half3(.84,.91,1),step(.5,frac((floor(p.x*.5)+floor(p.y*.5))*.5)));
      floorColor=lerp(floorColor,half3(.32,.54,.81),gridWeight*.63);
      floorColor=lerp(floorColor,blue,ring(r,9.1,.42)+ring(r,4.5,.18));
      floorColor=lerp(floorColor,sun,saturate(ring(r,9.85,.105)+ring(r,8.38,.07)+ring(r,3.65,.25)));
      if (r<8.1) {
         float a=atan2(p.x,p.y);
         float ray=cos(a*8);
         float sector=smoothstep(.9,.95,ray);
         floorColor=lerp(floorColor,blue,sector*(1-smoothstep(5.0,7.8,r)));
      }
      if(abs(p.x)>10){
         float arc=abs(p.x)-abs(p.y)*.61;
         float stripe=ring(abs(p.y),1.62,.084);
         float mark=(1-smoothstep(1.05,1.12,abs(p.y)))*ring(frac(arc*.4),.45,.11);
         floorColor=lerp(floorColor,blue,saturate(stripe+mark));
         floorColor=lerp(floorColor,sun,ring(abs(p.y),1.92,.06));
      }
      return half4(floorColor,1);
   }
   ENDHLSL
  }
 }
}

