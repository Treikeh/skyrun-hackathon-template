Shader "SkyRun/GoldCoin"
{
    Properties
    {
        _BaseColor ("Gold Base Color", Color) = (1.0, 0.76, 0.10, 1.0)
        _HighlightColor ("Bright Gold Highlight", Color) = (1.0, 0.96, 0.68, 1.0)
        _ShadowColor ("Warm Amber Shadow", Color) = (0.72, 0.38, 0.04, 1.0)
        _SheenSpeed ("Sheen Sweep Speed", Range(0.0, 6.0)) = 2.6
        _SheenStrength ("Sheen Strength", Range(0.0, 2.0)) = 0.85
        _RimPower ("Rim Power", Range(1.0, 6.0)) = 2.2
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

            fixed4 _BaseColor;
            fixed4 _HighlightColor;
            fixed4 _ShadowColor;
            half _SheenSpeed;
            half _SheenStrength;
            half _RimPower;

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

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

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
                half3 h = normalize(l + v);

                // Warm stylized metallic shading
                half ndotl = dot(n, l) * 0.5 + 0.5;
                fixed3 col = lerp(_ShadowColor.rgb, _BaseColor.rgb, ndotl);

                // Crisp specular highlight
                half spec = pow(saturate(dot(n, h)), 28.0);
                col += _HighlightColor.rgb * (spec * 0.85);

                // Animated diagonal glint sweep
                half sweepWave = sin((i.worldPos.x + i.worldPos.y) * 1.4 - _Time.y * _SheenSpeed);
                half glint = pow(saturate(sweepWave), 10.0);
                col += _HighlightColor.rgb * (glint * _SheenStrength);

                // Bright edge rim for legibility against bright clouds
                half fresnel = pow(1.0 - saturate(dot(n, v)), _RimPower);
                col += _HighlightColor.rgb * (fresnel * 0.55);

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    FallBack "Mobile/Diffuse"
}
