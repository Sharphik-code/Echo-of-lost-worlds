Shader "Custom/UI_HeavyGlitch"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GlitchAmount ("Glitch Amount", Range(0,1)) = 0.3
        _Speed ("Speed", Range(0,5)) = 1.0
        _RGBSplit ("RGB Split", Range(0,0.05)) = 0.02
        _LineNoise ("Line Noise", Range(0,0.1)) = 0.03
        _Scanlines ("Scanlines", Range(0,1)) = 0.2
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _GlitchAmount;
            float _Speed;
            float _RGBSplit;
            float _LineNoise;
            float _Scanlines;

            // Псевдослучайная функция
            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898,78.233))) * 43758.5453);
            }

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float time = _Time.y * _Speed;
                float2 uv = i.texcoord;

                // Базовый глитч-фактор (пульсирует)
                float glitch = sin(uv.y * 50 + time * 5) * 0.5 + 0.5;
                glitch *= _GlitchAmount;

                // Горизонтальные полосы (line noise) - переименовал переменную line в lineShift
                float lineShift = sin(uv.y * 200 + time * 10) * _LineNoise;
                uv.x += lineShift * glitch;

                // RGB-сплит (разделение каналов)
                float rOffset = rand(float2(uv.y, time)) * _RGBSplit * glitch * 2;
                float gOffset = rand(float2(uv.y + 0.5, time)) * _RGBSplit * glitch * 2;
                float bOffset = rand(float2(uv.y + 1.0, time)) * _RGBSplit * glitch * 2;

                fixed4 col;
                col.r = tex2D(_MainTex, uv + float2(rOffset, 0)).r;
                col.g = tex2D(_MainTex, uv + float2(gOffset, 0)).g;
                col.b = tex2D(_MainTex, uv + float2(bOffset, 0)).b;
                col.a = tex2D(_MainTex, i.texcoord).a;

                // Эффект сканирующих линий (слабое затемнение)
                float scanline = sin(uv.y * 300) * _Scanlines * 0.5 + 1.0;
                col.rgb *= scanline;

                col *= i.color;
                return col;
            }
            ENDCG
        }
    }
}