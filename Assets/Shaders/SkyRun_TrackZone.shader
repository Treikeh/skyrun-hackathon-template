Shader "SkyRun/TrackZone"
{
    Properties
    {
        _Color ("Zone Energy Color", Color) = (0.10, 0.95, 0.72, 0.55)
        _StreakColor ("Flow Streak Color", Color) = (0.75, 1.0, 0.95, 1.0)
        _ScrollSpeed ("Flow Scroll Speed", Range(-10.0, 10.0)) = 2.8
        _RingCount ("Flow Ring Count", Range(1.0, 16.0)) = 4.0
        _StreakCount ("Wind Streak Count", Range(2.0, 24.0)) = 10.0
        _EdgeFade ("End Cap Soft Fade", Range(0.05, 0.45)) = 0.22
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
            Name "ZoneEnergyForward"
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            CGPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            fixed4 _Color;
            fixed4 _StreakColor;
            half _ScrollSpeed;
            half _RingCount;
            half _StreakCount;
            half _EdgeFade;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                // Smooth fade at tunnel entrance (uv.y=0) and exit (uv.y=1) so there are zero hard edges
                half endFade = smoothstep(0.0, _EdgeFade, i.uv.y) * smoothstep(1.0, 1.0 - _EdgeFade, i.uv.y);

                // Forward-flowing energy rings along tunnel length (uv.y)
                half ringWave = sin((i.uv.y * _RingCount - _Time.y * _ScrollSpeed) * 6.283185) * 0.5 + 0.5;
                half ringPulse = pow(ringWave, 3.0);

                // Subtle longitudinal wind/energy streaks around circumference (uv.x)
                half streakWave = sin((i.uv.x * _StreakCount + i.uv.y * 1.5) * 6.283185) * 0.5 + 0.5;
                half streaks = pow(streakWave, 4.0);

                half pattern = saturate(ringPulse * 0.65 + streaks * 0.55);
                fixed3 col = lerp(_Color.rgb, _StreakColor.rgb, pattern);
                half alpha = _Color.a * endFade * (0.22 + pattern * 0.78);

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }

    FallBack Off
}
