Shader "Custom/Cameron/UI/Brightness"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}              // Texture
        _Brightness ("Brightness", Range(.25, 2)) = 1       // Brightness adjustment
        _Contrast ("Contrast", Range(.99, 1.01)) = 1           // Contrast adjustment
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;   // Texture sampler
            float _Brightness;    // Brightness factor
            float _Contrast;      // Contrast factor

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);

                // Apply contrast adjustment
                // Formula: OutputColor = (InputColor - 0.5) * Contrast + 0.5
                col.rgb = (col.rgb - 0.5) * _Contrast + 0.5;

                // Apply brightness adjustment
                col.rgb *= _Brightness;

                return col;
            }
            ENDCG
        }
    }
}
