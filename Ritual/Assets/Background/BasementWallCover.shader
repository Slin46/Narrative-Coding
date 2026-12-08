Shader "Ritual/BasementWallCover"
{
    Properties
    {
        [PerRendererData] _MainTex ("Basement Sprite", 2D) = "white" {}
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
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct VertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct VertexOutput
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            VertexOutput vert(VertexInput input)
            {
                VertexOutput output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                SetUpSpriteInstanceProperties();
                output.vertex = TransformObjectToHClip(input.vertex.xyz);
                output.uv = input.uv;
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 frag(VertexOutput input) : SV_Target
            {
                float2 uv = input.uv;
                half4 background = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                // Cover the painted girl using a clear stretch of the same wall and floor.
                float2 enter = smoothstep(float2(.098, .036), float2(.104, .086), uv);
                float2 leave = 1.0 - smoothstep(float2(.177, .421), float2(.204, .472), uv);
                float opacity = enter.x * enter.y * leave.x * leave.y;
                if (opacity > 0.0)
                {
                    half4 wall = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(.370, 0.0));
                    background = lerp(background, wall, opacity);
                }
                return background * input.color;
            }
            ENDHLSL
        }
    }
}
