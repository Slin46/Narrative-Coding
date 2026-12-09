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
        _RingAngles ("Ring Rotations", Vector) = (0, 0, 0, 0)
        _RingRadii ("Ring Radii", Vector) = (0.5, 0.345, 0.195, 0)
        _ActiveRing ("Active Ring", Float) = 0
        _RingProgress ("Ring Progress", Range(0, 1)) = 0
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
                float4 _RingAngles;
                float4 _RingRadii;
                float _ActiveRing;
                float _RingProgress;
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

                float section = radius >= _RingRadii.y ? 0.0 : radius >= _RingRadii.z ? 1.0 : 2.0;
                float angle = section == 0.0 ? _RingAngles.x : section == 1.0 ? _RingAngles.y : _RingAngles.z;
                float sine, cosine;
                sincos(angle, sine, cosine);
                float2 untwisted = float2(cosine * offset.x - sine * offset.y,
                                          sine * offset.x + cosine * offset.y);
                float2 imageUv = 0.5 + untwisted / float2(_PhotoAspect, 1.0);
                half3 photo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, imageUv).rgb;
                float flicker = 1.0 + abs(angle) * 0.035 * sin(_Elapsed * 9.0);
                float exposure = section > _ActiveRing ? .57 : 1.0;
                float seam = min(abs(radius - _RingRadii.y), abs(radius - _RingRadii.z));
                photo *= flicker * exposure * lerp(.3, 1.0, smoothstep(.0015, .0075, seam));

                float activeEdge = _ActiveRing < .5 ? _RingRadii.x : _ActiveRing < 1.5 ? _RingRadii.y : _RingRadii.z;
                float edge = 1.0 - smoothstep(.002, .006, abs(radius - (activeEdge - .012)));
                float direction = _ActiveRing > .5 && _ActiveRing < 1.5 ? 1.0 : -1.0;
                float arc = frac((atan2(offset.y, offset.x) - 1.5707963) * direction / 6.2831853);
                half3 ember = lerp(half3(.56, .29, .13), half3(1.0, .68, .27), step(arc, _RingProgress));
                photo = lerp(photo, ember, edge * .88);
                return half4(photo, 1.0 - smoothstep(_RingRadii.x - .008, _RingRadii.x, radius)) * input.color;
            }
            ENDHLSL
        }
    }
}
