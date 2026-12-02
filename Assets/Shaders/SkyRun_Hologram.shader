Shader "SkyRun/Hologram"
{
    Properties
    {
        _Color ("Hologram Color", Color) = (0.10, 0.92, 1.0, 0.92)
        _RimColor ("Edge Glow Color", Color) = (0.75, 1.0, 1.0, 1.0)
        _RimPower ("Rim Power", Range(0.5, 6.0)) = 2.0
        _RimIntensity ("Rim Intensity", Range(0.0, 3.0)) = 1.45
        _ScanlineDensity ("Scanline Density", Range(1.0, 20.0)) = 7.0
        _ScanlineSpeed ("Scanline Speed", Range(-8.0, 8.0)) = 3.2
        _ScanlineStrength ("Scanline Strength", Range(0.0, 0.6)) = 0.28
        _PulseSpeed ("Glow Pulse Speed", Range(0.0, 6.0)) = 2.4
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "HologramForward"
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back
            ZWrite Off

            CGPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            fixed4 _RimColor;
            half _RimPower;
            half _RimIntensity;
            half _ScanlineDensity;
            half _ScanlineSpeed;
            half _ScanlineStrength;
            half _PulseSpeed;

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

                fixed4 baseCol = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                half3 n = normalize(i.normalWS);
                half3 v = normalize(_WorldSpaceCameraPos - i.worldPos);

                // Bright Fresnel hologram rim for strong visibility against bright clouds
                half fresnel = pow(1.0 - saturate(dot(n, v)), _RimPower);

                // Animated world-space scanlines & gentle energy pulse
                half scan = sin((i.worldPos.y + i.worldPos.z * 0.5) * _ScanlineDensity - _Time.y * _ScanlineSpeed) * 0.5 + 0.5;
                half pulse = 0.88 + 0.12 * sin(_Time.y * _PulseSpeed);

                fixed3 col = baseCol.rgb * (0.85 + scan * _ScanlineStrength) * pulse;
                col += _RimColor.rgb * (fresnel * _RimIntensity);

                half alpha = saturate(baseCol.a * (0.55 + fresnel * 0.45 + scan * 0.12));

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }

    FallBack Off
}
