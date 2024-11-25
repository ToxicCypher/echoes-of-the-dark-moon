Shader "Custom/Lit/Pixel/Metallic"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _Cubemap ("Cubemap Reflection", Cube) = "_Skybox" {} // Cubemap for reflection
        _Metallic ("Metallic", Range(0.0, 2.0)) = 1.0 // Controls the intensity of the metallic effect
        [HDR] _Color ("Color Shift", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM

        #pragma surface surf Lambert

        sampler2D _MainTex;
        samplerCUBE _Cubemap; // The cubemap for reflection
        float _Metallic; // The metallic value
        float4 _Color;

        struct Input
        {
            float2 uv_MainTex;
            float3 viewDir : TEXCOORD0; // View direction for cubemap reflection
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            // Calculate reflection direction using view direction
            float3 reflection = reflect(-IN.viewDir, o.Normal);

            // Sample the cubemap for the reflection
            fixed4 cubemapColor = texCUBE(_Cubemap, reflection);

            float2 mainUV = IN.uv_MainTex;
            fixed4 mainTexColor = tex2D(_MainTex, mainUV);

            // Use the metallic slider to mix between the cubemap reflection and black (no color)
            o.Albedo = lerp(float3(0, 0, 0), cubemapColor.rgb, _Metallic);
            o.Albedo = o.Albedo * (mainTexColor * _Color.rgb);
            o.Alpha = 1.0; // Full opacity for simplicity
        }

        ENDCG
    }
}
