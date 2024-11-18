Shader "Unlit/uvscroll"
{
	Properties
	{
		_MainTex("Base (RGB) Trans (A)", 2D) = "white" {}
		_SubTex1("Subtexture1", 2D) = "white" {}
		_SubTex2("Subtexture2", 2D) = "white" {}

		_Multiplier("Scroll Multiplier", float) = 1.0
	}
	
	SubShader
	{
		Tags {"Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent"}
		LOD 100

		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#pragma multi_compile_fog

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				float4 vertex : SV_POSITION;
				UNITY_FOG_COORDS(1)
				UNITY_VERTEX_OUTPUT_STEREO
			};

			sampler2D _MainTex, _SubTex1, _SubTex2;
			float4 _MainTex_ST;
			float _Multiplier;

			v2f vert(appdata v)
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				UNITY_TRANSFER_FOG(o, o.vertex);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				half4 sub;
				half2 uv = i.uv;
				half t = _Time.x;
				uv.y = i.uv.y + (t * _Multiplier);
				fixed4 col = tex2D(_MainTex, uv);
				UNITY_APPLY_FOG(i.fogCoord, col);

				uv.y = i.uv.y + (t * 1.5f * _Multiplier);
				sub = tex2D(_SubTex1, uv);
				col.rgb = lerp(col.rgb, sub.rgb, sub.a);

				uv.y = i.uv.y + (t * _Multiplier);
				sub = tex2D(_SubTex2, uv);
				col.rgb = lerp(col.rgb, sub.rgb, sub.a);

				return col;
			}
			ENDCG
		}
	}
}
