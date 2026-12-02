Shader "SkyRun/GradientSky"
{
    Properties
    {
        _TopColor ("Sky Top Color", Color) = (0.10, 0.48, 0.92, 1.0)
        _HorizonColor ("Horizon Color", Color) = (0.64, 0.86, 1.0, 1.0)
        _BottomColor ("Sky Bottom Color", Color) = (0.54, 0.78, 0.96, 1.0)
        _HorizonExponent ("Horizon Spread", Range(0.5, 6.0)) = 2.0
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _HorizonColor;
            fixed4 _BottomColor;
            half _HorizonExponent;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                half y = normalize(i.dir).y;
                half upT = pow(saturate(y), 1.0 / _HorizonExponent);
                half downT = saturate(-y * 1.4);

                fixed3 col = lerp(_HorizonColor.rgb, _TopColor.rgb, upT);
                col = lerp(col, _BottomColor.rgb, downT);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    FallBack Off
}
