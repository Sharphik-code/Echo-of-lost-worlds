Shader "UI/Blur"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Size("Blur Size", Range(0, 10)) = 2
    }
        SubShader
        {
            Tags { "Queue" = "Transparent" }
            Blend SrcAlpha OneMinusSrcAlpha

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
                float _Size;

                v2f vert(appdata v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    o.uv = v.uv;
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    float4 col = 0;
                    float2 texelSize = _Size / _ScreenParams.xy;

                    // ѕростое усреднение (можно заменить на Gaussian blur)
                    col += tex2D(_MainTex, i.uv + float2(-texelSize.x, -texelSize.y)) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(0, -texelSize.y)) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(texelSize.x, -texelSize.y)) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(-texelSize.x, 0)) * 0.125;
                    col += tex2D(_MainTex, i.uv) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(texelSize.x, 0)) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(-texelSize.x, texelSize.y)) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(0, texelSize.y)) * 0.125;
                    col += tex2D(_MainTex, i.uv + float2(texelSize.x, texelSize.y)) * 0.125;

                    return col;
                }
                ENDCG
            }
        }
}