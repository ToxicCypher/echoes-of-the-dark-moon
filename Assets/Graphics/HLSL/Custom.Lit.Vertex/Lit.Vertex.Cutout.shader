Shader "Custom/Lit/Vertex/Cutout"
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
        Tags { "RenderType"="TransparentCutout" "Queue"="Transparent+1" }
        LOD 200

        Blend SrcAlpha OneMinusSrcAlpha
        
        CGPROGRAM

        #pragma surface surf Lambert alpha:fade

        sampler2D _MainTex;
        float4 _MainTex_TexelSize;
        float4 _Color;
        float _TextureBrightness;
        float _VertexColorHueShift;
        float _BlendIntensity;

        struct Input
        {
            float2 uv_MainTex;
            float4 color : COLOR;
        };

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

            // Convert HSV back to RGB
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

        float4 ImprovedAlphaBlend(sampler2D tex, float2 uv, float2 texelSize)
        {
            float4 currentColor = tex2D(tex, uv);

            // Sample the surrounding pixels, including diagonals, with different weights
            float4 leftPixel = tex2D(tex, uv + float2(-texelSize.x, 0.0)) * 0.25;
            float4 rightPixel = tex2D(tex, uv + float2(texelSize.x, 0.0)) * 0.25;
            float4 upPixel = tex2D(tex, uv + float2(0.0, texelSize.y)) * 0.25;
            float4 downPixel = tex2D(tex, uv + float2(0.0, -texelSize.y)) * 0.25;

            float4 upLeftPixel = tex2D(tex, uv + float2(-texelSize.x, texelSize.y)) * 0.125;
            float4 upRightPixel = tex2D(tex, uv + float2(texelSize.x, texelSize.y)) * 0.125;
            float4 downLeftPixel = tex2D(tex, uv + float2(-texelSize.x, -texelSize.y)) * 0.125;
            float4 downRightPixel = tex2D(tex, uv + float2(texelSize.x, -texelSize.y)) * 0.125;

            // Combine the sampled colors with a weighted sum
            float4 blendedColor = currentColor * 0.5; // Give the current pixel higher priority
            blendedColor += leftPixel + rightPixel + upPixel + downPixel;
            blendedColor += upLeftPixel + upRightPixel + downLeftPixel + downRightPixel;

            // Normalize the color blend
            float totalWeight = 0.5 + 0.25 * 4 + 0.125 * 4; // Sum of all the weights
            blendedColor /= totalWeight;

            // Blend both color and alpha with the original
            currentColor.rgb = lerp(currentColor.rgb, blendedColor.rgb, _BlendIntensity);
            currentColor.a = lerp(currentColor.a, blendedColor.a, _BlendIntensity);

            return currentColor;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float2 texelSize = _MainTex_TexelSize.xy;
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            float4 texColor = ImprovedAlphaBlend(_MainTex, IN.uv_MainTex, texelSize);

            // Apply the brightness to the texture color
            c.rgb *= _TextureBrightness;

            // Adjust vertex color based on intensity and apply hue shift
            float3 adjustedVertexColor = ShiftHue(IN.color.rgb, _VertexColorHueShift);

            // Combine texture color, vertex color, and color shift
            o.Albedo = c.rgb * adjustedVertexColor * _Color.rgb;
            o.Alpha = texColor.a * IN.color.a;  // Use vertex alpha for transparency blending
        }

        ENDCG
    }
}
