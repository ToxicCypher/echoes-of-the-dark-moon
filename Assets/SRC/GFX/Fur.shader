// TODO: Fix cloud shadow projection
// Bonus: Include a wind "displacement" system

Shader "Custom/FurShader"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_FurTex ("Fur pattern", 2D) = "white" {}
		_OverlayTex ("Shadow Texture", 2D) = "white" {}

		_FurLength ("Grass length", Range(0.0, 1)) = 0.5
		_CutOff ("Alpha cutoff", Range(0, 1)) = 0.5
		_Blur ("Blur", Range(0, 1)) = 0.5
		_Thickness ("Thickness", Range(0, 0.5)) = 0
	}
		
	/*CGINCLUDE

		fixed _Diffuse;
		
		inline fixed4 LambertDiffuse(float3 worldNormal)
		{
			float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
			float NdotL = max(0, dot(worldNormal, lightDir));
			return NdotL * _Diffuse;
		}
		
	ENDCG*/
		
	SubShader
	{
		Tags { "RenderType" = "Opaque" "Queue" = "Geometry"}
		Blend SrcAlpha OneMinusSrcAlpha
		LOD 100
		
		Pass
		{
			CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
                
				// apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);

				return col;
            }
			ENDCG
		}
		
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.05
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.10
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.15
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.20
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.25
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.30
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.35
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.40
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.45
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.50
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.55
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.60
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.65
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.70
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.75
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.80
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.85
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.90
			#include "FurHelper.cginc"
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 0.95
			#include "FurHelper.cginc"
			ENDCG
		}

		/* Unused pass in case shadow projections can't work
		Pass 
		{			
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#define FURSTEP 1
			#include "compositeshadows.cginc"
			ENDCG
		}*/
	}
}