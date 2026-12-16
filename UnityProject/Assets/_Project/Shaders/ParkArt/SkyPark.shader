Shader "StarRush/SkyPark"
{
    Properties
    {
        [NoScaleOffset] _Paving ("Polished tile grain", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

        // All finishes share the same opaque pass. COLOR.a identifies a finish
        // per triangle. Dynamic fabric and light strips carry local UVs.
        #define PAINT 0
        #define GOLD 1
        #define GLASS 2
        #define LIGHT 3
        #define PAVING 4
        #define RUBBER 5
        #define LEAF 6
        #define WATER 7
        #define CLOTH 8
        #define MARQUEE 9
        #define CLOUD 10
        struct ParkInput
        {
            float3 positionOS : POSITION;
            float3 normalOS : NORMAL;
            half4 colour : COLOR;
            float2 uv : TEXCOORD0;
        };
        struct ParkVaryings
        {
            float4 clip : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            half3 normalWS : TEXCOORD1;
            half3 tint : TEXCOORD2;
            float2 uv : TEXCOORD3;
            nointerpolation uint surface : TEXCOORD4;
        };
        TEXTURE2D(_Paving);
        SAMPLER(sampler_Paving);

        float3 ParkPosition(ParkInput v, uint surface)
        {
            float3 p = TransformObjectToWorld(v.positionOS);
            if (surface == CLOTH)
            {
                float t = v.uv.x;
                float phase = _Time.y * 3.3 - t * 5 + p.x * .47 + p.z * .24;
                p += abs(TransformObjectToWorldNormal(v.normalOS))
                    * (sin(phase) * .24 + sin(phase * 2.1) * .05) * t;
                p.y += sin(phase + .6) * .068 * t;
            }
            return p;
        }
        ENDHLSL

        Pass
        {
            Name "ParkForward"
            Tags { "LightMode" = "UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex ParkVert
            #pragma fragment ParkFrag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            ParkVaryings ParkVert(ParkInput v)
            {
                ParkVaryings o;
                o.surface = (uint)round(v.colour.a * 255);
                o.positionWS = ParkPosition(v, o.surface);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.clip = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv;
                half3 c = v.colour.rgb;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                // Convert the small palette in the vertex stage.
                c = c * (c * (.305306h * c + .682171h) + .012523h);
                #endif
                o.tint = c;
                return o;
            }

            // Bevelled grout and a faint variation of polish per tile. Use
            // derivatives to soften, then remove unresolved lines at distance.
            half3 Tile(float2 p, half3 tint, half3 view)
            {
                float2 tile = p * .625 + float2(.5,.5);
                float2 edge = .5 - abs(frac(tile) - .5);
                float2 aa = max(.0008, fwidth(tile)) * .62;
                float2 seam = 1 - smoothstep(.006 - aa, .006 + aa, edge);
                float2 lip = 1 - smoothstep(.016 - aa, .016 + aa, edge);
                float2 facing = step(.5, frac(tile));
                half3 grain = SAMPLE_TEXTURE2D(_Paving, sampler_Paving, p * .21).rgb - .5;
                half id = frac(dot(floor(tile), float2(.3731, .7915)));
                half fade = 1 - smoothstep(.02, .22, max(aa.x, aa.y));
                half grout = max(seam.x, seam.y) * fade;
                half glint = dot((lip - seam), facing) * fade;
                half shade = (.5h - id) * .078h * fade + grain.r * .095h;
                half streak = saturate(grain.g * 2 + grain.b + .15h);
                tint *= 1 + shade;
                tint += half3(.16,.15,.12) * glint;
                tint += half3(.11,.095,.07) * streak * saturate(1 - view.y);
                return lerp(tint, tint * half3(.47,.56,.66), grout);
            }

            half4 ParkFrag(ParkVaryings i) : SV_Target
            {
                uint surface = i.surface;
                half3 n = normalize(i.normalWS);
                float3 toEye = _WorldSpaceCameraPos - i.positionWS;
                half3 v = SafeNormalize(toEye);
                half3 l = _MainLightPosition.xyz;
                half shadow = 1;
                #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    float4 coords = TransformWorldToShadowCoord(i.positionWS);
                    shadow = lerp(MainLightRealtimeShadow(coords), 1, GetMainLightShadowFade(i.positionWS));
                #endif
                half3 base = i.tint;
                half ndl = dot(l, n);
                half sky = saturate(.52 + .48 * n.y);
                half wrap = smoothstep(-.26, .22, ndl) * .58 + saturate(ndl) * .42;
                half3 fill = lerp(half3(.36,.39,.55), half3(.63,.70,.91), sky);
                half3 sun = min(half3(1.06,1.03,.995), .82 + .19 * _MainLightColor.rgb);
                half3 lighting = lerp(fill, sun, wrap * shadow);
                half rim = 1 - saturate(dot(v, n));
                half3 reflection = reflect(-v,n);
                half shine = saturate(dot(reflection, l));
                half spec = shine * shine;
                spec *= spec;
                spec *= spec;
                spec *= spec;
                spec *= spec;
                half3 colour = base * lighting;
                if (surface == PAVING)
                {
                    colour = Tile(i.positionWS.xz, base, v) * lighting;
                    colour += shadow * (spec * .09 + .028 * rim * rim);
                }
                else if (surface == GOLD)
                {
                    // Warm alloy with a broad sky band and a small ivory glint.
                    half band = 1 - smoothstep(.04,.32,abs(reflection.y - .32));
                    colour = base * lerp(half3(.91,.51,.34),half3(1.08,1.12,.84),
                        saturate(.29 + sky * .33 + ndl * .41)) * lerp(.77, 1., shadow);
                    colour += half3(.34,.31,.16) * band + half3(.62,.59,.41) * spec * shadow;
                    colour += half3(.29,.19,.08) * rim * rim;
                }
                else if (surface == GLASS)
                {
                    half stripe = 1 - smoothstep(.025, .19, abs(reflection.y - reflection.x * .31 - .18));
                    colour = base * (.62 + sky * .41 + reflection.y * .24);
                    colour += half3(.25,.77,1) * (.23 * stripe + .58 * rim * rim + .08 * shadow);
                }
                else if (surface == LIGHT)
                {
                    colour = base * 1.16 + half3(.10,.12,.11) * sky;
                }
                else if (surface == LEAF)
                {
                    colour = base * lerp(half3(.55,.63,.70),half3(1.08,1.06,.96),sky * .53 + wrap * shadow * .47);
                    colour += half3(.12,.13,.036) * rim * rim * sky;
                }
                else if (surface == WATER)
                {
                    float p = dot(i.positionWS, float3(3.9, 4.5, 5.1)) + _Time.y * 5;
                    half wave = smoothstep(.65,1.,sin(p)) * .42;
                    colour = lerp(base, half3(.65,.98,1), saturate(wave + rim * rim * .64 + spec));
                }
                else if (surface == MARQUEE)
                {
                    half band = smoothstep(.65,.98,sin(i.uv.x * 9 - _Time.y * 2.5));
                    half scan = smoothstep(.78,.98,sin(i.uv.y * 50));
                    colour = base * (1 + scan * .18) + half3(.06,.21,.33) * band;
                }
                else if (surface == CLOUD)
                {
                    colour = base * lerp(half3(.75,.82,.98),half3(1.02,1.01,1),sky);
                }
                else if (surface == PAINT)
                {
                    colour += (.18 * spec * shadow + .09 * rim * rim * sky) * (.45 + base * .55);
                }
                half haze = smoothstep(24., 135., length(toEye)) * .69;
                return half4(lerp(colour, half3(.46,.76,1), haze), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ParkShadow"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex ParkShadowVertex
            #pragma fragment ParkDepth
            float3 _LightDirection;
            float4 ParkShadowVertex(ParkInput v) : SV_POSITION
            {
                float3 p = ParkPosition(v, (uint)round(v.colour.a * 255));
                float3 n = TransformObjectToWorldNormal(v.normalOS);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, _LightDirection)));
            }
            half4 ParkDepth() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma vertex DepthVertex
            #pragma fragment DepthPixel
            float4 DepthVertex(ParkInput v) : SV_POSITION
            {
                return TransformWorldToHClip(ParkPosition(v, (uint)round(v.colour.a * 255)));
            }
            half DepthPixel(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
}
