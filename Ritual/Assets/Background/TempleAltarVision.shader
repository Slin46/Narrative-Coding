Shader "Ritual/Temple Altar Vision"
{
    Properties
    {
        [PerRendererData] _MainTex ("Image", 2D) = "white" {}
        _SceneMode ("Scene Distortion", Float) = 0
        _Amount ("Distortion", Float) = 0
        _Blackout ("Blackout", Float) = 0
        _Elapsed ("Elapsed", Float) = 0
        _PhotoAspect ("Photograph Aspect", Float) = 1
        _Spin ("Rotation", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float _SceneMode;
                float _Amount;
                float _Blackout;
                float _Elapsed;
                float _PhotoAspect;
                float _Spin;
            CBUFFER_END

            struct VertexInput
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct VertexOutput
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            VertexOutput vert(VertexInput input)
            {
                VertexOutput output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 frag(VertexOutput input) : SV_Target
            {
                float2 offset = input.uv - 0.5;
                float radius = length(offset);
                if (_SceneMode > 0.5)
                {
                    float2 ripple = float2(sin(offset.y * 29.0 + _Elapsed * 6.0),
                                          cos(offset.x * 22.0 - _Elapsed * 4.0));
                    float2 sampleUv = saturate(input.uv + _Amount * (offset * radius * 0.22 + ripple * 0.033));
                    half3 scene = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, sampleUv).rgb;
                    float vignette = 1.0 - _Amount * smoothstep(0.20, 0.68, radius) * 0.65;
                    return half4(scene * vignette * (1.0 - _Blackout), 1.0) * input.color;
                }

                float centerTwist = 1.0 - saturate(radius * 2.0);
                float angle = _Amount * (0.8 + 4.8 * centerTwist) - _Spin;
                float sine, cosine;
                sincos(angle, sine, cosine);
                float2 untwisted = float2(cosine * offset.x - sine * offset.y,
                                          sine * offset.x + cosine * offset.y);
                float2 imageUv = 0.5 + untwisted / float2(_PhotoAspect, 1.0);
                half3 photo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, imageUv).rgb;
                float flicker = 1.0 + _Amount * (0.10 * sin(_Elapsed * 9.0) + 0.04 * sin(_Elapsed * 16.0));
                float ring = smoothstep(0.467, 0.481, radius);
                photo = lerp(photo * flicker, half3(.51, .26, .13) * flicker, ring * .77);
                return half4(photo, 1.0 - smoothstep(0.486, 0.500, radius)) * input.color;
            }
            ENDHLSL
        }
    }
}
