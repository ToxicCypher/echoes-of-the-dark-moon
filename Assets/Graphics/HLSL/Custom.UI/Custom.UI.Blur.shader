Shader "Custom/UI/Blur"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _BlurAmount ("Blur Amount", Range(0, 10)) = 2
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurAmount;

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

            fixed4 frag (v2f i) : SV_Target
            {
                float2 texelSize = _MainTex_TexelSize.xy * _BlurAmount;
                fixed4 color = 0;

                // Sample around the current pixel to create the blur
                color += tex2D(_MainTex, i.uv + float2(-texelSize.x, -texelSize.y));
                color += tex2D(_MainTex, i.uv + float2(-texelSize.x,  texelSize.y));
                color += tex2D(_MainTex, i.uv + float2( texelSize.x, -texelSize.y));
                color += tex2D(_MainTex, i.uv + float2( texelSize.x,  texelSize.y));
                color += tex2D(_MainTex, i.uv) * 4; // Center pixel weighted more

                return color / 8;
            }
            ENDCG
        }
    }
}
