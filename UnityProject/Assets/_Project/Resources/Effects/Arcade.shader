Shader "StarRush/Arcade"
{
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" }
  Pass {
   ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 pos:SV_POSITION;half4 c:COLOR;};
   V vert(float3 p:POSITION, half4 color:COLOR) {
     V o; o.pos=TransformObjectToHClip(p); o.c=color; return o;
   }
   half4 frag(V i):SV_Target { return i.c; }
   ENDHLSL
  }
 }
}
