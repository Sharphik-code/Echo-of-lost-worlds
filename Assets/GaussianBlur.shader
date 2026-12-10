Shader "Custom/GaussianBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Range(0, 10)) = 1.0
        _Iterations ("Iterations", Range(1, 10)) = 4
    }
    
    SubShader
    {
        Tags { "Queue" = "Transparent" }
        
        GrabPass { "_GrabTexture" }
        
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
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            sampler2D _GrabTexture;
            float4 _GrabTexture_TexelSize;
            float _BlurSize;
            int _Iterations;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            float4 frag(v2f i) : SV_Target
            {
                float4 sum = float4(0, 0, 0, 0);
                float2 texelSize = _GrabTexture_TexelSize.xy * _BlurSize;
                
                // Gaussian blur kernel
                for(int x = -_Iterations; x <= _Iterations; x++)
                {
                    for(int y = -_Iterations; y <= _Iterations; y++)
                    {
                        float2 offset = float2(x, y) * texelSize;
                        sum += tex2D(_GrabTexture, i.uv + offset);
                    }
                }
                
                float samples = (_Iterations * 2 + 1) * (_Iterations * 2 + 1);
                return sum / samples;
            }
            ENDCG
        }
    }
}