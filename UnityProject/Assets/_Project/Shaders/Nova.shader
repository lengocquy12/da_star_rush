Shader "StarRush/Nova"
{
 Properties {
    _Finish("Finish",Vector) = (0,0,0,0)
    _Veil("Shadow step",Float)=0
    _Rush("Star energy",Float)=0
    _Dye("Team colour",Color)=(0,0,0,0)
    [HideInInspector] _Cull("Cull",Float)=2
 }
 SubShader {
  Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
  Pass {
   Name "Toon"
   Tags { "LightMode"="UniversalForward" }
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
    half4 _Finish, _Dye;
    half _Rush, _Veil;
   CBUFFER_END
   struct V { float4 pos:SV_POSITION; half3 n:TEXCOORD0; half3 rgb:COLOR; float3 w:TEXCOORD1; };
   V vert(float3 p:POSITION,half3 n:NORMAL,half4 c:COLOR) {
      V o;
      o.w=TransformObjectToWorld(p); o.pos=TransformWorldToHClip(o.w);
      o.n=TransformObjectToWorldNormal(n);
      half mask=step(c.r*1.34,c.b)*step(c.g*1.32,c.b)*smoothstep(.39,.73,c.b);
      half3 rgb=lerp(c.rgb,_Dye.rgb*(.42+.58*c.b),_Dye.a*mask*_Finish.w);
      o.rgb=SRGBToLinear(rgb); return o;
   }
   half4 frag(V i):SV_Target {
      if(_Veil>0.5)clip(frac(dot(floor(i.pos.xy),float2(.5,.25)))-.45);
      Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
      half3 N=normalize(i.n), Vdir=GetWorldSpaceNormalizeViewDir(i.w);
      half shade=dot(N,sun.direction);
      half key=(.52*smoothstep(-.20,.02,shade)+.48*smoothstep(.0,.96,shade))*sun.shadowAttenuation;
      half3 diffuse=lerp(half3(.47,.55,.76),half3(1.06,1.04,1.0),key);
      half rim=1-saturate(dot(N,Vdir));
      half sheen=saturate(dot(N,normalize(Vdir+sun.direction)));
      sheen=pow(sheen,32.0h)*_Finish.x;
      half3 rgb=i.rgb*(diffuse+_Finish.z);
      rgb+=half3(.4,.7,1)*rim*rim*rim*_Finish.y*saturate(N.y+.68);
      rgb+=sheen*half3(1,.9,.68);
      rgb+=_Rush*lerp(half3(.06,.82,1),half3(1,.64,.035),saturate(N.y+.52))*smoothstep(.30,.91,rim)*1.65;
      return half4(saturate(rgb),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
