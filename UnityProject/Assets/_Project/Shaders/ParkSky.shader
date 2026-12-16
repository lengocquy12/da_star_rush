Shader "StarRush/Horizon" {
 Properties { _Sky("Sky panorama",2D)="white"{} }
 SubShader {
  Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
  Cull Off ZWrite Off
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_Sky); SAMPLER(sampler_Sky);
   struct V {float4 clip:SV_POSITION;float3 dir:TEXCOORD0;};
   V vert(float3 pos:POSITION){ V o; o.clip=TransformObjectToHClip(pos); o.dir=pos;return o; }
   half4 frag(V i):SV_Target {
     float3 d=normalize(i.dir);
     float u=frac(atan2(d.z,d.x)/6.2831853+.685);
     float2 uv=float2(1-abs(u*2-1),clamp(.49+d.y*.89,.01,.99));
     half3 sky=SAMPLE_TEXTURE2D(_Sky,sampler_Sky,uv).rgb;
     return half4(lerp(sky,half3(.045,.32,.92),smoothstep(.44,1.,d.y)),1);
   }
   ENDHLSL
  }
 }
}

