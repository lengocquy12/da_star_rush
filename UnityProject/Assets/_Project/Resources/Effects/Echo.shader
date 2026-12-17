Shader "StarRush/Echo" {
 Properties { _Tint("Echo",Color)=(.03,.8,1,.3) }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-2" "RenderType"="Transparent" }
  Pass {
   ZWrite Off Cull Back Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    float4 _Tint;
   CBUFFER_END
   struct V { float4 p:SV_POSITION; half rim:TEXCOORD0; };
   V vert(float3 p:POSITION,float3 normal:NORMAL) {
     V o; float3 w=TransformObjectToWorld(p);
     o.p=TransformWorldToHClip(w);
     o.rim=1-saturate(dot(TransformObjectToWorldNormal(normal),GetWorldSpaceNormalizeViewDir(w)));
     return o;
   }
   half4 frag(V i):SV_Target { return half4(lerp(_Tint.rgb,half3(.87,1,1),i.rim*i.rim),_Tint.a*(.4+.6*i.rim)); }
   ENDHLSL
  }
 }
}
