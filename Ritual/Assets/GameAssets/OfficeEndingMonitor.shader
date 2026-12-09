Shader "Ritual/OfficeEndingMonitor"
{
    Properties
    {
        _ScreenTex ("Screen Image", 2D) = "black" {}
        _PortraitTex ("Portrait", 2D) = "black" {}
        _PortraitReveal ("Portrait Reveal", Range(0, 1)) = 0
        _FlickerStrength ("Flicker Strength", Range(0, 0.4)) = 0.26
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "CanUseSpriteAtlas"="False" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            TEXTURE2D(_ScreenTex);
            SAMPLER(sampler_ScreenTex);
            TEXTURE2D(_PortraitTex);
            SAMPLER(sampler_PortraitTex);

            CBUFFER_START(UnityPerMaterial)
                float _FlickerStrength;
                float _PortraitReveal;
            CBUFFER_END

            struct Attributes
            {
                float3 position : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.position);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Glass outline traced in a 560 x 315 reference of the Office Desk sprite.
                float2 desk = float2(input.uv.x, 1.0 - input.uv.y) * float2(560.0, 315.0);
                float xCurve = (desk.x - 270.0) / 90.0;
                float yCurve = (desk.y - 105.0) / 68.0;
                float top = 38.5 + 6.0 * xCurve * xCurve - 2.0 * xCurve;
                float bottom = 170.5 - 3.0 * xCurve * xCurve - 1.5 * xCurve;
                float left = 182.5 + 3.0 * yCurve * yCurve;
                float right = 358.0 - 3.0 * yCurve * yCurve;
                float glass = min(min(desk.x - left, right - desk.x), min(desk.y - top, bottom - desk.y));

                float stickyLeft = 342.0 + (desk.y - 38.0) * 0.34;
                float stickyBottom = 69.5 - (desk.x - 351.0) * 0.18;
                float clearOfSticky = max(stickyLeft - desk.x, desk.y - stickyBottom);
                float edge = min(glass, clearOfSticky);
                clip(edge);

                float2 screenUV = (desk - float2(182.0, 38.0)) / float2(177.0, 133.0);
                screenUV.y = 1.0 - screenUV.y;
                half4 picture = SAMPLE_TEXTURE2D(_ScreenTex, sampler_ScreenTex, saturate(screenUV));
                float2 portraitUV = float2((screenUV.x - 0.5) / 0.76 + 0.5, screenUV.y / 0.96);
                half4 portrait = SAMPLE_TEXTURE2D(_PortraitTex, sampler_PortraitTex, saturate(portraitUV));
                float portraitFrame = step(0.0, portraitUV.x) * step(portraitUV.x, 1.0)
                    * step(0.0, portraitUV.y) * step(portraitUV.y, 1.0);
                picture.rgb = lerp(picture.rgb, half3(0.19, 0.19, 0.19), smoothstep(0.35, 0.9, _PortraitReveal));
                picture.rgb = lerp(picture.rgb, portrait.rgb, portrait.a * portraitFrame * _PortraitReveal);
                picture.a = lerp(picture.a, 1.0, _PortraitReveal);
                // Shift each pulse within its own three-second window.
                float window = floor(_Time.y / 3.0);
                float windowTime = _Time.y - 3.0 * window;
                float variation = frac(sin(window * 17.17 + 2.41) * 4375.85);
                float pulseCenter = lerp(0.35, 2.3, variation);
                float dip = 1.0 - smoothstep(0.018, 0.073, abs(windowTime - pulseCenter));
                picture.rgb *= 0.97 - _FlickerStrength * dip;
                picture.a *= smoothstep(0.0, 1.25, edge);
                return picture;
            }
            ENDHLSL
        }
    }
}
