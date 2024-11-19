Shader "Custom/Cameron/UI/Blur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurStrength ("Blur Strength", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurStrength;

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

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // Sample the main texture with offset samples for a blur effect
                float2 offset = _MainTex_TexelSize.xy * _BlurStrength;

                // Average samples around the original position
                float4 color = tex2D(_MainTex, i.uv) * 0.2;
                color += tex2D(_MainTex, i.uv + float2(offset.x, 0)) * 0.15;
                color += tex2D(_MainTex, i.uv + float2(-offset.x, 0)) * 0.15;
                color += tex2D(_MainTex, i.uv + float2(0, offset.y)) * 0.15;
                color += tex2D(_MainTex, i.uv + float2(0, -offset.y)) * 0.15;
                color += tex2D(_MainTex, i.uv + offset) * 0.1;
                color += tex2D(_MainTex, i.uv - offset) * 0.1;

                return color;
            }
            ENDCG
        }
    }
}
