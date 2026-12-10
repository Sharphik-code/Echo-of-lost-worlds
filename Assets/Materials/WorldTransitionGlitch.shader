HLSLINCLUDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
ENDHLSL


Shader "Custom/WorldTransitionGlitch"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _GlitchAmount("Glitch Amount", Range(0, 1)) = 0.5
        _BlockSize("Block Size", Float) = 64
        _RGBShift("RGB Shift", Float) = 0.05
    }
        SubShader
        {
            Tags { "RenderType" = "Opaque" }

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
                float _GlitchAmount;
                float _BlockSize;
                float _RGBShift;

                float rand(float2 co)
                {
                    return frac(sin(dot(co, float2(12.9898, 78.233))) * 43758.5453);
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
                    // 1. Блочные искажения
                    float2 blockUV = floor(i.uv * _BlockSize) / _BlockSize;
                    float displacement = rand(blockUV + _Time.x) * _GlitchAmount * 0.1;

                    float2 displacedUV = i.uv;
                    displacedUV.x += displacement;
                    displacedUV.y += displacement * 0.5;

                    // 2. RGB разделение
                    fixed4 col;
                    col.r = tex2D(_MainTex, displacedUV + float2(_RGBShift, 0)).r;
                    col.g = tex2D(_MainTex, displacedUV).g;
                    col.b = tex2D(_MainTex, displacedUV - float2(_RGBShift, 0)).b;
                    col.a = 1;

                    // 3. Добавляем шум
                    float noise = rand(i.uv + _Time.y) * _GlitchAmount * 0.3;
                    col.rgb += noise;

                    return col;
                }
                ENDCG
            }
        }
            FallBack "Diffuse"
}