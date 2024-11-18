Shader "Custom/Cameron/Lit/N64Shader"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Color Shift", Color) = (1,1,1,1)
        _TextureBrightness ("Texture Brightness", Range(0.0, 5.0)) = 1.0
        _VertexColorHueShift ("Vertex Color Hue Shift", Range(0, 360)) = 0
        _BlendIntensity ("Alpha Blend Intensity", Range(0.0, 1.0)) = 1.0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+1" }
        LOD 200

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On // Enable depth writing
            Lighting On
            Cull Off
            Fog { Mode Off }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _Color;
            float _TextureBrightness;
            float _VertexColorHueShift;
            float _BlendIntensity;

            // Vertex function
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            // Function to shift the hue of a color
            float3 ShiftHue(float3 color, float hueShift)
            {
                float Cmax = max(color.r, max(color.g, color.b));
                float Cmin = min(color.r, min(color.g, color.b));
                float delta = Cmax - Cmin;
                float3 hsv = float3(0, 0, Cmax);

                if (delta != 0)
                {
                    hsv.y = delta / Cmax;

                    if (Cmax == color.r)
                        hsv.x = (color.g - color.b) / delta;
                    else if (Cmax == color.g)
                        hsv.x = ((color.b - color.r) / delta) + 2.0;
                    else
                        hsv.x = ((color.r - color.g) / delta) + 4.0;

                    hsv.x /= 6.0;
                }

                hsv.x = frac(hsv.x + hueShift / 360.0);

                float h = hsv.x * 6.0;
                float C = hsv.y * hsv.z;
                float X = C * (1 - abs(fmod(h, 2) - 1));
                float3 result = float3(0, 0, 0);

                if (0 <= h && h < 1) result = float3(C, X, 0);
                else if (1 <= h && h < 2) result = float3(X, C, 0);
                else if (2 <= h && h < 3) result = float3(0, C, X);
                else if (3 <= h && h < 4) result = float3(0, X, C);
                else if (4 <= h && h < 5) result = float3(X, 0, C);
                else if (5 <= h && h < 6) result = float3(C, 0, X);

                float m = hsv.z - C;
                return result + m;
            }

            // Fragment shader function
            float4 frag(v2f i) : SV_Target
            {
                // Sample texture and apply brightness
                float4 texColor = tex2D(_MainTex, i.uv) * _TextureBrightness;

                // Adjust vertex color with hue shift
                float3 adjustedVertexColor = ShiftHue(i.color.rgb, _VertexColorHueShift);

                // Combine colors
                float3 finalColor = texColor.rgb * adjustedVertexColor * _Color.rgb;

                // Alpha blending
                float alpha = texColor.a * i.color.a * _Color.a;                

                return float4(finalColor, alpha * _BlendIntensity);
            }
            ENDCG
        }
    }
}
