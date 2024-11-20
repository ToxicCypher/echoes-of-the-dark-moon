Shader "Custom/Unlit/Complex"
{
    /* Define Inspector Properties */
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM

            /* Define Directives */
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            /* Include Library(ies) */
            #include "UnityCG.cginc"

            /* Declare Properties */
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _MainTex_ST;

            /* Prepare Mesh Data */
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            /* Vertex to Fragment/Pixel Shader Conduit */
            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            /* Vertex Shader Logic */
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            /* Blend Pixels */
            float4 AlphaBlend(fixed4 col, v2f i)
            {
                // Sample the main texture at the current UV
                float4 currentColor = tex2D(_MainTex, i.uv);

                // If the current pixel is opaque, return it as is
                if (currentColor.a >= 1.0)
                {
                    return currentColor;
                }

                // Otherwise, blend the transparent pixel with surrounding opaque pixels
                float2 texelSize = _MainTex_TexelSize.xy;

                // Sample the surrounding pixels (left, right, up, down)
                float4 leftPixel = tex2D(_MainTex, i.uv + float2(-texelSize.x, 0.0));
                float4 rightPixel = tex2D(_MainTex, i.uv + float2(texelSize.x, 0.0));
                float4 upPixel = tex2D(_MainTex, i.uv + float2(0.0, texelSize.y));
                float4 downPixel = tex2D(_MainTex, i.uv + float2(0.0, -texelSize.y));

                // Check if the neighboring pixels are opaque and blend them
                float4 blendedColor = float4(0.0, 0.0, 0.0, 0.0);
                float totalWeight = 0.0;

                if (leftPixel.a >= 1.0)
                {
                    blendedColor += leftPixel;
                    totalWeight += 1.0;
                }

                if (rightPixel.a >= 1.0)
                {
                    blendedColor += rightPixel;
                    totalWeight += 1.0;
                }

                if (upPixel.a >= 1.0)
                {
                    blendedColor += upPixel;
                    totalWeight += 1.0;
                }

                if (downPixel.a >= 1.0)
                {
                    blendedColor += downPixel;
                    totalWeight += 1.0;
                }

                // If no nearby opaque pixels, return the original color
                if (totalWeight > 0.0)
                {
                    blendedColor /= totalWeight; // Average the color of the surrounding opaque pixels
                    currentColor.rgb = lerp(currentColor.rgb, blendedColor.rgb, 0); // Blend based on factor
                }

                return currentColor;
            }

            /* Pixel/Fragment Shader Logic */
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col = AlphaBlend(col, i);
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }

            ENDCG
        }
    }
}