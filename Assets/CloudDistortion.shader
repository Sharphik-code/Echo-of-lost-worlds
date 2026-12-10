Shader "Custom/ProceduralCloud"
{
    Properties
    {
        _Color ("Цвет тучи", Color) = (1, 1, 1, 1)
        _Alpha ("Прозрачность", Range(0, 2)) = 1.0
        _Scale ("Масштаб шума", Float) = 3.0
        _Speed ("Скорость движения", Float) = 0.5
        _Distortion ("Завихрение", Range(0, 1)) = 0.2
        
        // Параметры формы
        _Radius ("Радиус", Range(0, 1)) = 0.7
        _EdgeSoftness ("Мягкость края", Range(0, 0.5)) = 0.2
        _ShapeNoiseScale ("Масштаб шума формы", Float) = 2.0
        _ShapeSpeed ("Скорость изменения формы", Float) = 0.3
        
        // Параметры плотности и освещения
        _DensityPower ("Усиление плотности", Range(0.5, 3.0)) = 1.5
        _Darkness ("Затемнение", Range(0, 1)) = 0.2
        _VerticalLight ("Вертикальный свет", Range(0, 1)) = 0.3
        _CoreDarkness ("Ядро темнее", Range(0, 1)) = 0.1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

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

            fixed4 _Color;
            float _Alpha;
            float _Scale;
            float _Speed;
            float _Distortion;
            
            float _Radius;
            float _EdgeSoftness;
            float _ShapeNoiseScale;
            float _ShapeSpeed;
            
            float _DensityPower;
            float _Darkness;
            float _VerticalLight;
            float _CoreDarkness;

            // ---- Value Noise (плавный, без пикселей) ----
            float random(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                
                float a = random(i);
                float b = random(i + float2(1, 0));
                float c = random(i + float2(0, 1));
                float d = random(i + float2(1, 1));
                
                float2 u = f * f * (3.0 - 2.0 * f); // кубическая смягчающая функция
                
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }
            // ---------------------------------------------

            // Шум для внутренней структуры облака (несколько октав)
            float cloudNoise(float2 p, float t)
            {
                p.x += sin(p.y * 2.0 + t * 1.3) * _Distortion;
                p.y += cos(p.x * 2.0 + t * 1.7) * _Distortion;

                float value = 0.0;
                float freq = 1.0;
                float amp = 0.5;
                float sumAmp = 0.0;
                for (int i = 0; i < 5; i++)
                {
                    value += valueNoise(p * freq + t * 0.2 * i) * amp;
                    sumAmp += amp;
                    freq *= 2.0;
                    amp *= 0.5;
                }
                value /= sumAmp; // нормализация в диапазон примерно [0,1]
                return value;
            }

            // Шум для искажения формы краёв (одна октава, но с большей амплитудой)
            float shapeNoise(float2 p, float t)
            {
                float n1 = valueNoise(p * 2.0 + t * _ShapeSpeed);
                float n2 = valueNoise(p * 5.0 - t * 0.8);
                return (n1 * 0.7 + n2 * 0.3); // смесь для большей динамики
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
                // Центрированные UV
                float2 centeredUV = i.uv * 2.0 - 1.0;
                float dist = length(centeredUV);
                
                // Шум для изменения формы (края)
                float2 shapeUV = i.uv * _ShapeNoiseScale;
                float t = _Time.y;
                float noiseVal = shapeNoise(shapeUV, t);
                
                // Динамический радиус
                float radiusVar = 0.2;
                float effectiveRadius = _Radius + (noiseVal - 0.5) * 2.0 * radiusVar;
                
                // Маска формы (плавный край)
                float shapeMask = smoothstep(effectiveRadius + _EdgeSoftness, effectiveRadius - _EdgeSoftness, dist);
                shapeMask = saturate(shapeMask);
                
                // Внутренняя текстура облака
                float2 cloudUV = i.uv * _Scale;
                float cloudDensity = cloudNoise(cloudUV, t);
                
                // Исходная плотность (0..1)
                float rawDensity = shapeMask * cloudDensity;
                
                // Нелинейное усиление плотности
                float density = pow(rawDensity, _DensityPower);
                
                // Итоговая альфа
                float finalAlpha = density * _Alpha;
                
                // --- Затемнение и объём ---
                // Базовая яркость: линейно от 1 (пусто) до _Darkness (макс. плотность)
                float brightnessBase = lerp(1.0, _Darkness, density);
                
                // Вертикальный градиент (верх светлее)
                float verticalFactor = lerp(1.0 - _VerticalLight * 0.5, 1.0 + _VerticalLight * 0.5, i.uv.y);
                
                // Затемнение ядра (центр темнее краёв)
                float coreFactor = lerp(1.0, _CoreDarkness, shapeMask);
                
                float brightness = brightnessBase * verticalFactor * coreFactor;
                brightness = saturate(brightness);
                
                fixed4 col = _Color;
                col.rgb *= brightness;
                col.a = finalAlpha;
                
                return col;
            }
            ENDCG
        }
    }
}