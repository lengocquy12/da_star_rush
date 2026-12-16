Shader "StarRush/Studio"
{
 Properties { _Art("Art", 2D)="white"{} }
 SubShader {
    Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-100" }
    Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
    Pass {
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_Art); SAMPLER(sampler_Art);
        struct Out { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
        Out vert(float3 p:POSITION,float2 uv:TEXCOORD0) {Out o;o.p=TransformObjectToHClip(p);o.uv=uv;return o;}
        half4 frag(Out i):SV_Target { return SAMPLE_TEXTURE2D(_Art,sampler_Art,i.uv); }
        ENDHLSL
    }
 }
}
