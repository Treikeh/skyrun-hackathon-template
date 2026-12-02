Shader "Custom/ShieldImpact"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ImpactColor ("Impact Color", Color) = (0.5, 0.8, 1, 1)
        _RippleColor ("Ripple Color", Color) = (0.3, 0.6, 1, 0.8)
        _ImpactIntensity ("Impact Intensity", Range(0, 5)) = 2
        _RippleSpeed ("Ripple Speed", Range(0, 10)) = 3
        _RippleWidth ("Ripple Width", Range(0.01, 0.5)) = 0.1
        _RippleFadeDistance ("Ripple Fade Distance", Range(0.1, 2)) = 0.8
        _MaxImpacts ("Max Impacts", Float) = 5
        _HexagonScale ("Hexagon Scale", Range(1, 50)) = 20
        _HexagonIntensity ("Hexagon Intensity", Range(0, 1)) = 0.3
    }
    
    SubShader
    {
        Tags { "Queue"="Transparent+1" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 worldNormal : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                float4 vertex : SV_POSITION;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _ImpactColor;
            float4 _RippleColor;
            float _ImpactIntensity;
            float _RippleSpeed;
            float _RippleWidth;
            float _RippleFadeDistance;
            float _MaxImpacts;
            float _HexagonScale;
            float _HexagonIntensity;
            
            // Arrays to store impact data (up to 5 simultaneous impacts)
            float4 _ImpactPositions[5];  // xyz = position, w = time spawned
            float _ImpactCount;
            
            // Hexagon pattern function
            float hexagon(float2 uv, float scale)
            {
                uv *= scale;
                float2 r = float2(1, 1.73);
                float2 h = r * 0.5;
                float2 a = fmod(uv, r) - h;
                float2 b = fmod(uv - h, r) - h;
                
                float2 gv = length(a) < length(b) ? a : b;
                float dist = length(gv);
                
                float hex = smoothstep(0.05, 0.02, abs(dist - 0.4));
                return hex;
            }
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = fixed4(0, 0, 0, 0);
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                
                // Calculate fresnel effect for edge glow
                float fresnel = pow(1.0 - saturate(dot(viewDir, i.worldNormal)), 2);
                
                // Process each impact
                for (int idx = 0; idx < _MaxImpacts; idx++)
                {
                    if (idx >= _ImpactCount) break;
                    
                    float4 impactData = _ImpactPositions[idx];
                    float3 impactPos = impactData.xyz;
                    float impactTime = impactData.w;
                    
                    // Calculate distance from impact point
                    float dist = distance(i.worldPos, impactPos);
                    
                    // Calculate ripple expansion over time
                    float rippleRadius = _Time.y * _RippleSpeed - impactTime * _RippleSpeed;
                    
                    // Ripple wave effect
                    float rippleDist = abs(dist - rippleRadius);
                    float ripple = smoothstep(_RippleWidth, 0, rippleDist);
                    
                    // Fade out as ripple expands
                    float rippleFade = 1.0 - saturate(rippleRadius / _RippleFadeDistance);
                    rippleFade = rippleFade * rippleFade; // Squared for faster fade
                    
                    // Central impact glow (bright spot at impact)
                    float impactGlow = exp(-dist * 5.0) * rippleFade;
                    
                    // Hexagon pattern that lights up around impact
                    float hexPattern = hexagon(i.worldPos.xy + i.worldPos.z * 0.5, _HexagonScale);
                    float hexEffect = hexPattern * exp(-dist * 2.0) * rippleFade * _HexagonIntensity;
                    
                    // Combine effects
                    float impactEffect = (ripple * rippleFade + impactGlow + hexEffect);
                    
                    // Add to color with impact color
                    col.rgb += _ImpactColor.rgb * impactGlow * _ImpactIntensity;
                    col.rgb += _RippleColor.rgb * (ripple * rippleFade + hexEffect) * _ImpactIntensity;
                    col.a += impactEffect * _ImpactIntensity;
                }
                
                // Add subtle fresnel rim lighting to the effect
                col.rgb += fresnel * _RippleColor.rgb * 0.2 * col.a;
                
                // Clamp alpha
                col.a = saturate(col.a);
                
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "Transparent/Diffuse"
}

