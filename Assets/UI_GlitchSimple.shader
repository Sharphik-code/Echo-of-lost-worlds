Shader "Custom/UI_GlitchSimple"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GlitchAmount ("Glitch Amount", Range(0,1)) = 0.5
        _Speed ("Speed", Range(0,10)) = 2.0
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
                float noise1 = sin(i.texcoord.x * 50 + time) * 0.5 + 0.5;
                float noise2 = cos(i.texcoord.y * 30 + time * 1.3) * 0.5 + 0.5;
                float noise3 = sin((i.texcoord.x + i.texcoord.y) * 40 + time * 2.2) * 0.5 + 0.5;

                float2 offsetR = float2(noise1 * _GlitchAmount * 0.02, noise2 * _GlitchAmount * 0.01);
                float2 offsetG = float2(noise2 * _GlitchAmount * 0.01, noise3 * _GlitchAmount * 0.02);
                float2 offsetB = float2(noise3 * _GlitchAmount * 0.02, noise1 * _GlitchAmount * 0.01);

                fixed4 col;
                col.r = tex2D(_MainTex, i.texcoord + offsetR).r;
                col.g = tex2D(_MainTex, i.texcoord + offsetG).g;
                col.b = tex2D(_MainTex, i.texcoord + offsetB).b;
                col.a = tex2D(_MainTex, i.texcoord).a;

                col *= i.color;
                return col;
            }
            ENDCG
        }
    }
}