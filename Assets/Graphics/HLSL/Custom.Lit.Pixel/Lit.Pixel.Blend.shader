Shader "Custom/Lit/Pixel/Blend"
{
    Properties
    {
        [Header(General Settings)]
        _BaseTexture("Base Texture", 2D) = "white" {}

        [Header(Blend Texture R)]
        _RedTexture("Blend Texture (R)", 2D) = "white" {}
        _RedBlendIntensity("Red Blend Intensity", Range(0, 1)) = 0.6
        _RedFalloffIntensity("Red Falloff Intensity", Range(0, 1)) = 0.0
        
        [Header(Blend Texture G)]
        _GreenTexture("Blend Texture (G)", 2D) = "white" {}
        _GreenBlendIntensity("Green Blend Intensity", Range(0, 1)) = 0.6
        _GreenFalloffIntensity("Green Falloff Intensity", Range(0, 1)) = 0.0
        
        [Header(Blend Texture B)]
        _BlueTexture("Blend Texture (B)", 2D) = "white" {}
        _BlueBlendIntensity("Blue Blend Intensity", Range(0, 1)) = 0.6
        _BlueFalloffIntensity("Blue Falloff Intensity", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard

        #include "UnityCG.cginc"

        // Base and blend textures
        sampler2D _BaseTexture;
        sampler2D _RedTexture;
        sampler2D _GreenTexture;
        sampler2D _BlueTexture;

        // Red blend settings
        float _RedBlendIntensity;
        float _RedFalloffIntensity;

        // Green blend settings
        float _GreenBlendIntensity;
        float _GreenFalloffIntensity;

        // Blue blend settings
        float _BlueBlendIntensity;
        float _BlueFalloffIntensity;

        struct Input
        {
            float2 uv_BaseTexture;  // Base texture UVs
            float2 uv_RedTexture;   // Red texture UVs
            float2 uv_GreenTexture; // Green texture UVs
            float2 uv_BlueTexture;  // Blue texture UVs
            float3 color : COLOR;   // Vertex color
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Sample the base texture
            fixed4 baseColor = tex2D(_BaseTexture, IN.uv_BaseTexture);

            // Normalized vertex color
            float3 normalizedVertexColor = normalize(IN.color);

            // **Red Texture Blending**
            float redMatch = saturate(dot(normalizedVertexColor, float3(1.0, 0.0, 0.0)));
            float redFalloff = saturate((redMatch - (1.0 - _RedFalloffIntensity)) / _RedFalloffIntensity);
            float redBlendWeight = redFalloff * _RedBlendIntensity;
            fixed4 redTextureColor = tex2D(_RedTexture, IN.uv_RedTexture);

            // **Green Texture Blending**
            float greenMatch = saturate(dot(normalizedVertexColor, float3(0.0, 1.0, 0.0)));
            float greenFalloff = saturate((greenMatch - (1.0 - _GreenFalloffIntensity)) / _GreenFalloffIntensity);
            float greenBlendWeight = greenFalloff * _GreenBlendIntensity;
            fixed4 greenTextureColor = tex2D(_GreenTexture, IN.uv_GreenTexture);

            // **Blue Texture Blending**
            float blueMatch = saturate(dot(normalizedVertexColor, float3(0.0, 0.0, 1.0)));
            float blueFalloff = saturate((blueMatch - (1.0 - _BlueFalloffIntensity)) / _BlueFalloffIntensity);
            float blueBlendWeight = blueFalloff * _BlueBlendIntensity;
            fixed4 blueTextureColor = tex2D(_BlueTexture, IN.uv_BlueTexture);

            // Combine all blend weights and textures
            fixed4 blendedColor = baseColor;
            blendedColor = lerp(blendedColor, redTextureColor, redBlendWeight);
            blendedColor = lerp(blendedColor, greenTextureColor, greenBlendWeight);
            blendedColor = lerp(blendedColor, blueTextureColor, blueBlendWeight);           
            
            // Need to figure out how to get this to show vertex colors that are not pure red, blue or green.

            // Output final color with lighting
            o.Albedo = blendedColor.rgb;
            o.Alpha = 1.0; // Fully opaque
        }
        ENDCG
    }

    FallBack "Standard"
}
