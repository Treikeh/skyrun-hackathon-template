Shader "SkyRun/StylizedCloud"
{
    Properties
    {
        _TopColor ("Sunlit Top Color", Color) = (1.0, 0.99, 0.96, 1.0)
        _MidColor ("Cloud Midtone", Color) = (0.87, 0.93, 0.99, 1.0)
        _ShadowColor ("Sky Shadow Color", Color) = (0.56, 0.72, 0.92, 1.0)
        _RimColor ("Silver Lining Rim", Color) = (1.0, 0.98, 0.92, 1.0)
        _RimPower ("Rim Sharpness", Range(1.0, 8.0)) = 2.6
        _RimStrength ("Rim Strength", Range(0.0, 1.0)) = 0.42
        _BillowScale ("Billow Detail Scale", Range(0.02, 0.35)) = 0.09
        _BillowStrength ("Billow Shading Strength", Range(0.0, 0.5)) = 0.22
        _WindSpeed ("Cloud Drift Speed", Range(0.0, 2.0)) = 0.45
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardBase"
            Tags { "LightMode" = "ForwardBase" }

            Cull Back
            ZWrite On

            CGPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _MidColor;
            fixed4 _ShadowColor;
            fixed4 _RimColor;
            half _RimPower;
            half _RimStrength;
            half _BillowScale;
            half _BillowStrength;
            half _WindSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos      : SV_POSITION;
                half3 normalWS  : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                UNITY_FOG_COORDS(2)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // Ultra-cheap texture-free 3D billow wave for lively cloud surface shading
            half CloudBillow(float3 p, float t)
            {
                float3 q = p * _BillowScale + float3(t * 0.65, t * 0.18, -t * 0.45);
                half w1 = sin(q.x + sin(q.z * 0.8 + t * 0.3)) * cos(q.y * 1.15 - q.z * 0.6);
                half w2 = sin(q.x * 1.9 - q.y * 1.4 + t * 0.5) * cos(q.z * 1.7 + q.x * 0.7);
                return (w1 * 0.65 + w2 * 0.35) * 0.5 + 0.5;
            }

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                // Zero vertex displacement -> 100% glitch-free depth, culling & motion vectors
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normalWS = normalize(UnityObjectToWorldNormal(v.normal));
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                half3 n = normalize(i.normalWS);
                half3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                half3 l = normalize(_WorldSpaceLightPos0.xyz);

                // Animated procedural billow value [0..1]
                half billow = CloudBillow(i.worldPos, _Time.y * _WindSpeed);

                // Soft directional sun + vertical sky hemisphere
                half sunWrap = saturate(dot(n, l) * 0.55 + 0.55);
                half hemi = saturate(n.y * 0.5 + 0.5);
                half shade = saturate(lerp(hemi, sunWrap, 0.62) + (billow - 0.5) * _BillowStrength);

                // 3-tone stylized cumulus gradient (Shadow -> Mid -> Sunlit Top)
                fixed3 lowCol = lerp(_ShadowColor.rgb, _MidColor.rgb, saturate(shade * 2.0));
                fixed3 col = lerp(lowCol, _TopColor.rgb, saturate((shade - 0.45) * 1.85));

                // Sunlit silver-lining rim glow (stronger on sunlit/upper edges)
                half fresnel = pow(1.0 - saturate(dot(n, v)), _RimPower);
                half rimMask = saturate(hemi * 0.7 + 0.3) * (0.75 + billow * 0.35);
                col += _RimColor.rgb * (fresnel * _RimStrength * rimMask);

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    FallBack "Mobile/Diffuse"
}
