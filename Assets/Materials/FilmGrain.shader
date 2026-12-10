Shader "Custom/OldFilmEffect"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _GrainIntensity("Grain Intensity", Range(0, 1)) = 0.03
        _ScanlineIntensity("Scanline Intensity", Range(0, 1)) = 0.03
        _ScanlineCount("Scanline Count", Float) = 600
        _FlickerSpeed("Flicker Speed", Float) = 5
        _SepiaIntensity("Sepia Intensity", Range(0, 1)) = 0.8
    }
        SubShader
        {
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

                sampler2D _MainTex;
                float _GrainIntensity;
                float _ScanlineIntensity;
                float _ScanlineCount;
                float _FlickerSpeed;
                float _SepiaIntensity;

                // Случайный шум
                float rand(float2 uv)
                {
                    return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
                }

                v2f vert(appdata v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    o.uv = v.uv;
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    // Исходный цвет
                    fixed4 col = tex2D(_MainTex, i.uv);

                // Эффект сепии (старая плёнка)
                float3 sepia = float3(
                    (col.r * 0.393) + (col.g * 0.769) + (col.b * 0.189),
                    (col.r * 0.349) + (col.g * 0.686) + (col.b * 0.168),
                    (col.r * 0.272) + (col.g * 0.534) + (col.b * 0.131)
                );
                col.rgb = lerp(col.rgb, sepia, _SepiaIntensity);

                // Зернистость (grain)
                float grain = rand(i.uv + _Time.xx) * _GrainIntensity;
                col.rgb += grain;

                // Полосы (scanlines)
                float scanline = sin(i.uv.y * _ScanlineCount * UNITY_PI) * _ScanlineIntensity;
                col.rgb -= scanline;

                // Мерцание (flicker)
                float flicker = 1.0 + (sin(_Time.y * _FlickerSpeed) * 0.1);
                col.rgb *= flicker;

                return col;
            }
            ENDCG
        }
        }
}