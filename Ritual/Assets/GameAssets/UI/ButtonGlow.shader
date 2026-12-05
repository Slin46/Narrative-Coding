Shader "UI/Ritual/ButtonGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Button Shape", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _SpriteRect ("Sprite UV Rectangle", Vector) = (0, 0, 1, 1)
        _Expansion ("Glow Padding", Vector) = (1.2, 1.2, 0, 0)
        _SampleStep ("Glow Softness", Vector) = (0.02, 0.02, 0, 0)
        _InnerGlow ("Inner Tint", Range(0, 1)) = 0.15
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "False"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct VertexInput
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct VertexOutput
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 position : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _Color;
            float4 _SpriteRect;
            float4 _Expansion;
            float4 _SampleStep;
            float4 _ClipRect;
            float _InnerGlow;

            VertexOutput vert(VertexInput input)
            {
                VertexOutput output;
                output.position = input.vertex;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.color = input.color * _Color;
                output.uv = input.uv;
                return output;
            }

            float ShapeAlpha(float2 uv)
            {
                float inside = step(0, uv.x) * step(0, uv.y) * step(uv.x, 1) * step(uv.y, 1);
                return tex2D(_MainTex, _SpriteRect.xy + saturate(uv) * _SpriteRect.zw).a * inside;
            }

            float4 frag(VertexOutput input) : SV_Target
            {
                float2 uv = (input.uv - _SpriteRect.xy) / _SpriteRect.zw;
                uv = (uv - 0.5) * _Expansion.xy + 0.5;
                float shape = ShapeAlpha(uv);
                float glow = 0;
                float weightSum = 0;

                [unroll]
                for (int y = -2; y <= 2; y++)
                {
                    [unroll]
                    for (int x = -2; x <= 2; x++)
                    {
                        float weight = exp(-0.5 * (x * x + y * y));
                        glow += ShapeAlpha(uv + float2(x, y) * _SampleStep.xy) * weight;
                        weightSum += weight;
                    }
                }

                float alpha = saturate(glow / weightSum * 2) * (1 - shape) + shape * _InnerGlow;
                float4 color = float4(input.color.rgb, input.color.a * alpha);

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(input.position.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }
}
