// Unity built-in shader source. Copyright (c) 2016 Unity Technologies. MIT license (see license.txt)

Shader "Custom/Cameron/Unlit/Vertex Color Vertex Lit" 
{
    Properties 
    {
        _Color ("Main Color", Color) = (1,1,1,1)
        _SpecColor ("Spec Color", Color) = (1,1,1,1)
        _Emission ("Emissive Color", Color) = (0,0,0,0)
        _EmissionPower("Emission Power", Range(1,10)) = 1
        [PowerSlider(5.0)] _Shininess ("Shininess", Range (0.01, 1)) = 0.7
        _ColorWeight ("Vertext Color Weight", Range(0, 1.0)) = 1
        _MainTex ("Base (RGB)", 2D) = "white" {}
    }
    
    SubShader 
    {
        Tags { "RenderType"="Opaque" }
        LOD 100
    
        // Non-lightmapped
        Pass 
        {
            Tags { "LightMode" = "Vertex" }
    
            Material
            {
                Diffuse [_Color]
                Ambient [_Color]
                Shininess [_Shininess]
                Specular [_SpecColor]
                Emission [_Emission]
            }

            Lighting On
            SeparateSpecular On
            
            SetTexture [_MainTex] 
            {
                constantColor (1,1,1,1)
                Combine texture * primary DOUBLE, constant // UNITY_OPAQUE_ALPHA_FFP
            }
        }
    
        // Lightmapped
        Pass
        {
            Tags { "LIGHTMODE" = "VertexLM" "RenderType" = "Opaque" }
    
            CGPROGRAM
    
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #pragma multi_compile_fog
            #define USING_FOG (defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2))
            
            float4 unity_Lightmap_ST;
            float4 _MainTex_ST;
            float _ColorWeight;
            float _EmissionPower;
    
            struct appdata
            {
                float3 pos : POSITION;
                float3 uv1 : TEXCOORD1;
                float3 uv0 : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
    
            struct v2f
            {
                float2 uv0 : TEXCOORD0;
                float2 uv1 : TEXCOORD1;
                float2 uv2 : TEXCOORD2;
    #if USING_FOG
                fixed fog : TEXCOORD3;
    #endif
                fixed4 color : COLOR;
                float4 pos : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };
    
            v2f vert(appdata IN)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    
                o.color = IN.color;
                o.uv0 = IN.uv1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
                o.uv1 = IN.uv1.xy * unity_Lightmap_ST.xy + unity_Lightmap_ST.zw;
                o.uv2 = IN.uv0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    
    #if USING_FOG
                float3 eyePos = UnityObjectToViewPos(IN.pos);
                float fogCoord = length(eyePos.xyz);
                UNITY_CALC_FOG_FACTOR_RAW(fogCoord);
                o.fog = saturate(unityFogFactor);
    #endif
    
                o.pos = UnityObjectToClipPos(IN.pos);
                return o;
            }
    
            sampler2D _MainTex;
            fixed4 _Color;
    
            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 col;
    
                fixed4 tex = UNITY_SAMPLE_TEX2D(unity_Lightmap, IN.uv0.xy);
                half4 bakedColor = half4(DecodeLightmap(tex), 1.0);
    
                col = bakedColor * _Color;
                col = lerp(col, IN.color * col, _ColorWeight);
                
                tex = tex2D(_MainTex, IN.uv2.xy);
                col.rgb = tex.rgb * col.rgb;
                
                col.a = 1.0f;
                
        #if USING_FOG
                col.rgb = lerp(unity_FogColor.rgb, col.rgb, IN.fog);
        #endif
                
                return col;
            }
            
            ENDCG
        }
    }
}