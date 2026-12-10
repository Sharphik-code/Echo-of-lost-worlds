Shader "Custom/ShimmerBackground"
{
    Properties
    {
        _Color1 ("Тёмный цвет", Color) = (0.02, 0.02, 0.1, 1)
        _Color2 ("Светлый цвет", Color) = (0.1, 0.1, 0.4, 1)
        _Speed ("Скорость волн", Float) = 0.3
        _Scale ("Масштаб волн", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Background" }
        LOD 100
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float4 _Color1;
            float4 _Color2;
            float _Speed;
            float _Scale;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Генерируем плавные волны на основе координат и времени
                float t = _Time.y * _Speed;
                float wave1 = sin(i.uv.x * _Scale + t) * cos(i.uv.y * _Scale + t * 0.8);
                float wave2 = cos(i.uv.x * _Scale * 1.3 - t * 1.2) * sin(i.uv.y * _Scale * 1.3 + t);
                float wave = (wave1 + wave2) * 0.5; // комбинируем две волны

                // Нормализуем значение в диапазон 0..1
                wave = wave * 0.5 + 0.5;

                // Смешиваем два цвета
                float4 finalColor = lerp(_Color1, _Color2, wave);
                return finalColor;
            }
            ENDCG
        }
    }
}