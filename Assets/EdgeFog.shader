Shader "Hidden/EdgeFog"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _FogColor ("Fog Color", Color) = (0.5, 0.6, 0.7, 1)
        _FogIntensity ("Fog Intensity", Range(0, 2)) = 1.0
        _FogPower ("Fog Power", Range(0.5, 4)) = 2.0
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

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

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            float4 _FogColor;
            float _FogIntensity;
            float _FogPower;

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);

                // Расстояние от центра экрана (0.5, 0.5)
                float2 center = float2(0.5, 0.5);
                float dist = distance(i.uv, center);

                // Интенсивность тумана на краях: 0 в центре, 1 на краях
                // Умножаем на 2, потому что максимальное расстояние от центра до угла ≈ 0.707
                float fogFactor = saturate(dist * 2.0);
                // Применяем степень для более плавного или резкого перехода
                fogFactor = pow(fogFactor, _FogPower) * _FogIntensity;

                // Смешиваем исходный цвет с цветом тумана
                fixed4 result = lerp(col, _FogColor, fogFactor);
                return result;
            }
            ENDCG
        }
    }
}