Shader "StarRush/Contact" {
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 clip:SV_POSITION;float2 uv:TEXCOORD0;};
   V vert(float3 pos:POSITION,float2 uv:TEXCOORD0){V o;o.clip=TransformObjectToHClip(pos);o.uv=uv;return o;}
   half4 frag(V i):SV_Target{return half4(.02,.08,.24,(1-smoothstep(.09,.5,distance(i.uv,float2(.5,.5))))*.52);}
   ENDHLSL
  }
 }
}
