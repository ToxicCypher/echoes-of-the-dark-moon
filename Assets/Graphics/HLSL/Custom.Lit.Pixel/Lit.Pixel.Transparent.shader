Shader "Custom/Lit/Pixel/Transparent"
{
    Properties
    {
        [Header(Base Texture Settings)]
        _MainTex ("Base Texture", 2D) = "white" {}
        _ScrollSpeed ("Base Texture Scroll", Vector) = (0, 0, 0, 0)
        _Transparency ("Base Texture Transparency", Range(0.0, 1.0)) = 1.0
        [HDR] _Color1 ("Base Texture Color", Color) = (1, 1, 1, 1)

        [Header(Color Settings)]
        [HDR] _Color2 ("Interpolated Color", Color) = (0, 0, 0, 1)
        _LerpSpeed ("Color Lerp Speed", Range(0.0, 20.0)) = 0.0

        [Header(Color Flicker Settings)]
        _RandomFlickerScale ("Flicker Intensity", Range(0.0, 2.0)) = 0.0
        _FlickerSpeed ("Flicker Change Speed", Range(0.0, 10.0)) = 0.0

        [Header(Caustic Texture Settings)]
        _CausticTex ("Caustic Texture", 2D) = "black" {}
        _CausticScrollSpeed ("Caustic Texture Scroll", Vector) = (0, 0, 0, 0)
        [HDR] _CausticColor ("Caustic Texture Color", Color) = (1, 1, 1, 1)

        [Header(Vertex Color Settings)]
        _VertexColorHueShift ("Vertex Color Hue Shift", Range(0, 360)) = 0

        [Header(General Settings)]
        _BlendIntensity ("Alpha Blend Intensity", Range(0.0, 1.0)) = 1.0
        _Rotation ("Texture Rotation", Range(-10.0, 10.0)) = 0.0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        LOD 200
        CGPROGRAM

        #pragma surface surf Lambert alpha:fade

        sampler2D _MainTex;
        float4 _MainTex_TexelSize;
        float4 _Color1;
        float4 _Color2;
        float _Transparency;
        float4 _ScrollSpeed;
        float _LerpSpeed;
        float _VertexColorHueShift;
        float _BlendIntensity;
        sampler2D _CausticTex;
        float4 _CausticTex_ST; // Auto-generated scale and offset for the caustic texture
        float4 _CausticScrollSpeed;
        float4 _CausticColor;
        float _Rotation;
        float _RandomFlickerScale;
        float _FlickerSpeed;

        struct Input
        {
            float2 uv_MainTex;
            float4 color : COLOR;
        };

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

        float2 RotateUV(float2 uv, float rotationDegrees, float2 pivot)
        {
            float radians = rotationDegrees * 0.0174533; // Convert degrees to radians
            float s = sin(radians);
            float c = cos(radians);

            uv -= pivot;
            float2x2 rotationMatrix = float2x2(c, -s, s, c);
            uv = mul(uv, rotationMatrix);
            uv += pivot;

            return uv;
        }

        float GenerateFlicker(float time)
        {
            // A simple pseudo-random flicker generator based on time
            return frac(sin(time * 12.9898) * 43758.5453);
        }

        float4 ImprovedAlphaBlend(sampler2D tex, float2 uv, float2 texelSize)
        {
            float4 currentColor = tex2D(tex, uv);

            float4 leftPixel = tex2D(tex, uv + float2(-texelSize.x, 0.0)) * 0.25;
            float4 rightPixel = tex2D(tex, uv + float2(texelSize.x, 0.0)) * 0.25;
            float4 upPixel = tex2D(tex, uv + float2(0.0, texelSize.y)) * 0.25;
            float4 downPixel = tex2D(tex, uv + float2(0.0, -texelSize.y)) * 0.25;

            float4 blendedColor = currentColor * 0.5;
            blendedColor += leftPixel + rightPixel + upPixel + downPixel;

            float totalWeight = 0.5 + 0.25 * 4;
            blendedColor /= totalWeight;

            currentColor.rgb = lerp(currentColor.rgb, blendedColor.rgb, _BlendIntensity);
            currentColor.a = lerp(currentColor.a, blendedColor.a, _BlendIntensity);

            return currentColor;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float rotation = _Rotation * _Time.y;
            float2 mainScrollOffset = frac(_ScrollSpeed.xy * _Time.y);
            float2 mainUV = IN.uv_MainTex + mainScrollOffset;
            mainUV = RotateUV(mainUV, rotation, float2(0.5, 0.5));

            float2 causticScrollOffset = frac(_CausticScrollSpeed.xy * _Time.y);
            float2 causticUV = IN.uv_MainTex * _CausticTex_ST.xy + _CausticTex_ST.zw + causticScrollOffset;
            causticUV = RotateUV(causticUV, rotation, float2(0.5, 0.5));

            // Flicker: randomize lerp speed over time
            float flicker = GenerateFlicker(_Time.y * _FlickerSpeed);
            float randomizedLerpSpeed = _LerpSpeed + flicker * _RandomFlickerScale;

            // Lerp between colors with the randomized speed
            float t = 0.5 * (sin(_Time.y * randomizedLerpSpeed) + 1);
            float4 dynamicColor = lerp(_Color1, _Color2, t);

            fixed4 mainTexColor = tex2D(_MainTex, mainUV);
            fixed4 causticTexColor = tex2D(_CausticTex, causticUV);

            mainTexColor.rgb *= dynamicColor.rgb;
            causticTexColor.rgb *= _CausticColor.rgb;

            float4 texColor = ImprovedAlphaBlend(_MainTex, mainUV, _MainTex_TexelSize.xy);
            float3 adjustedVertexColor = ShiftHue(IN.color.rgb, _VertexColorHueShift);

            float3 baseColor = mainTexColor.rgb * adjustedVertexColor;
            baseColor = lerp(baseColor, baseColor + causticTexColor.rgb, causticTexColor.a);

            o.Albedo = baseColor;
            o.Alpha = texColor.a * IN.color.a;
            o.Alpha *= _Transparency;
        }

        ENDCG
    }
}
