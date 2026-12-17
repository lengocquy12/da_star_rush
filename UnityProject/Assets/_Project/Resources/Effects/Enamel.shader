Shader "StarRush/Enamel"
{
 Properties { _Flash("Impact",Float)=0 }
 SubShader
 {
  Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
  Pass
  {
   Tags {"LightMode"="UniversalForward"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float _Flash;
   CBUFFER_END
   struct Input { float3 vertex:POSITION; half3 normal:NORMAL; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Pixel { float4 clip:SV_POSITION; float3 pos:TEXCOORD0; half3 n:TEXCOORD1; half4 tint:COLOR; };
   Pixel vert(Input v) {
       UNITY_SETUP_INSTANCE_ID(v);
       Pixel o;
       o.pos=TransformObjectToWorld(v.vertex);
       o.clip=TransformWorldToHClip(o.pos);
       o.n=TransformObjectToWorldNormal(v.normal);
       o.tint=half4(SRGBToLinear(v.col.rgb),1-v.col.a);
       return o;
   }
   half4 frag(Pixel i):SV_Target {
       half3 n=normalize(i.n);
       half3 v=GetWorldSpaceNormalizeViewDir(i.pos);
       half3 lightDir=GetMainLight().direction;
       half lit=dot(n,lightDir);
       half edge=pow(1-saturate(dot(n,v)),3);
       half3 color=i.tint.rgb*lerp(half3(.41,.52,.8),half3(1.14,1.08,1.04),smoothstep(-.17,.08,lit));
       color+=half3(.24,.38,.6)*edge+pow(saturate(dot(n,normalize(v+lightDir))),42)*.43;
       color=lerp(color,i.tint.rgb*1.55+.05,i.tint.a);
       return half4(lerp(color,half3(1,.79,.32),_Flash),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
