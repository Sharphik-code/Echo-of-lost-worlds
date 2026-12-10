Shader "Custom/TVEffect"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.1
        _ScanlineSpeed ("Scanline Speed", Range(0, 100)) = 20
        _NoiseIntensity ("Noise Intensity", Range(0, 1)) = 0.05
        _VignetteIntensity ("Vignette Intensity", Range(0, 1)) = 0.2
        _ColorBleed ("Color Bleed", Range(0, 0.1)) = 0.02
    }
    
    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always
        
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
            float _ScanlineIntensity;
            float _ScanlineSpeed;
            float _NoiseIntensity;
            float _VignetteIntensity;
            float _ColorBleed;
            float _TimeUnscaled;
            
            float random(float2 uv)
            {
                return frac(sin(dot(uv, float2(12.9898, 78.233))) * 43758.5453);
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Исходный цвет
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Эффект сдвига цветов (цветное размытие)
                float2 offset = float2(_ColorBleed, 0);
                fixed4 colR = tex2D(_MainTex, i.uv + offset);
                fixed4 colB = tex2D(_MainTex, i.uv - offset);
                col.r = colR.r;
                col.b = colB.b;
                
                // Полосы развертки (scanlines)
                float scanline = sin(i.uv.y * 800 + _TimeUnscaled * _ScanlineSpeed) * 0.5 + 0.5;
                col.rgb *= 1.0 - scanline * _ScanlineIntensity * 0.1;
                
                // Случайный шум
                float noise = random(i.uv + _TimeUnscaled);
                col.rgb += (noise - 0.5) * _NoiseIntensity;
                
                // Виньетирование (затемнение по краям)
                float2 uvCentered = i.uv * 2.0 - 1.0;
                float vignette = 1.0 - dot(uvCentered, uvCentered) * _VignetteIntensity;
                col.rgb *= vignette;
                
                return col;
            }
            ENDCG
        }
    }
}