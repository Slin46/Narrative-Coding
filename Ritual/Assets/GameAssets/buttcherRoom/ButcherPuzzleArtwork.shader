Shader "UI/Ritual/Butcher Puzzle Artwork"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _PaintedParts ("Painted Parts", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float _PaintedParts;
            CBUFFER_END

            struct VertexInput
            {
                float4 vertex : POSITION;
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
                output.position = TransformObjectToHClip(input.vertex.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float Grain(float2 cell)
            {
                float3 seed = frac(float3(cell.xyx) * 0.1031);
                seed += dot(seed, seed.yzx + 33.33);
                return frac((seed.x + seed.y) * seed.z);
            }

            float Paper(float2 uv)
            {
                float2 cell = floor(uv);
                float2 corner = frac(uv);
                corner = corner * corner * (3.0 - 2.0 * corner);
                float lower = lerp(Grain(cell), Grain(cell + float2(1.0, 0.0)), corner.x);
                float upper = lerp(Grain(cell + float2(0.0, 1.0)), Grain(cell + 1.0), corner.x);
                return lerp(lower, upper, corner.y);
            }

            half4 frag(VertexOutput input) : SV_Target
            {
                half4 art = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half tone = dot(art.rgb, half3(.299, .587, .114));
                if (_PaintedParts > .5)
                {
                    float2 uv = input.uv;
                    float mottling = Paper(uv * float2(12.0, 23.0));
                    float pigment = Paper(uv * float2(48.0, 70.0) + 7.9);
                    float grain = Paper(uv * float2(135.0, 188.0));
                    float stain = smoothstep(.57, .84, mottling * .67 + pigment * .33);
                    float flecks = smoothstep(.69, .89, grain + mottling * .16) * smoothstep(.34, .69, mottling);
                    float cut = (1.0 - smoothstep(.14, .34, tone)) *
                    smoothstep(.025, .14, art.r - max(art.g, art.b));

                    half3 skin = lerp(art.rgb, tone * half3(1.04, .98, .96), .46);
                    skin *= .81 + mottling * .22 + grain * .13;
                    skin = lerp(skin, skin * half3(.59, .25, .22), saturate(stain * .7 + flecks * .86));
                    half3 clotted = lerp(art.rgb * .65, art.rgb * 1.37 + half3(.059, .014, .012), pigment);
                    art.rgb = lerp(skin, clotted, cut);
                }
                else
                {
                    float2 fromBucket = (input.uv - float2(.72, .46)) * float2(.93, .84);
                    float vignette = 1.0 - .34 * smoothstep(.23, .73, length(fromBucket));
                    art.rgb = lerp(art.rgb, tone * half3(1.06, .97, .94), .39) * vignette * .94;
                }
                return art * input.color;
            }
            ENDHLSL
        }
    }
}
