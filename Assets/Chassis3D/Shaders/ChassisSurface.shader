Shader "Chassis/SurfaceDetail"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _Metallic ("Metallic", Range(0,1)) = 0.5
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        [HDR] _EmissionColor ("Emission", Color) = (0,0,0,1)
        _DetailAlbedo ("Detail Albedo", 2D) = "white" {}
        _DetailNormal ("Detail Normal", 2D) = "bump" {}
        _DetailMask ("Detail Mask", 2D) = "white" {}
        _DetailScale ("Detail Scale (tiles per meter)", Float) = 0.9
        _DetailStrength ("Detail Strength", Range(0,1)) = 1
        _WearAmount ("Wear Amount", Range(0,2)) = 1
        _NormalStrength ("Normal Strength", Range(0,3)) = 1
        _RimColor ("Rim Color", Color) = (0.62,0.72,0.88,1)
        _RimPower ("Rim Power", Range(0.5,8)) = 3
        _RimStrength ("Rim Strength", Range(0,2)) = 0.35
        _EnvTop ("Environment Top", Color) = (0.55,0.62,0.72,1)
        _EnvMid ("Environment Mid", Color) = (0.30,0.33,0.38,1)
        _EnvBottom ("Environment Bottom", Color) = (0.10,0.11,0.13,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 300

        // Shared by the two forward passes only. The shadow pass below has
        // its own includes, so this block is skipped there.
        CGINCLUDE
        #if !defined(UNITY_PASS_SHADOWCASTER)
        #include "UnityCG.cginc"
        #include "Lighting.cginc"
        #include "AutoLight.cginc"

        sampler2D _DetailAlbedo, _DetailNormal, _DetailMask;
        float4 _Color, _EmissionColor, _RimColor, _EnvTop, _EnvMid, _EnvBottom;
        float _Metallic, _Glossiness, _DetailScale, _DetailStrength, _WearAmount, _NormalStrength, _RimPower, _RimStrength;

        // World-space triplanar detail. The mech meshes have no UVs, so the
        // detail maps are projected along the three world axes and blended
        // by the world normal. One sample set per pass.
        struct v2f
        {
            float4 pos : SV_POSITION;
            float3 worldPos : TEXCOORD0;
            float3 worldNormal : TEXCOORD1;
            UNITY_FOG_COORDS(2)
            SHADOW_COORDS(3)
        };

        v2f vert (appdata_full v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
            o.worldNormal = UnityObjectToWorldNormal(v.normal);
            UNITY_TRANSFER_FOG(o, o.pos);
            TRANSFER_SHADOW(o);
            return o;
        }

        struct Surf
        {
            float3 albedo;
            float3 n;
            float metallic;
            float smoothness;
        };

        Surf ComputeSurface(v2f i)
        {
            Surf sf;
            float3 wn = normalize(i.worldNormal);
            float3 bw = pow(abs(wn), 4.0);
            bw /= max(bw.x + bw.y + bw.z, 1e-4);

            float sc = _DetailScale;
            float2 uvx = i.worldPos.zy * sc;
            float2 uvy = i.worldPos.xz * sc + float2(0.37, 0.61);
            float2 uvz = i.worldPos.xy * sc + float2(0.71, 0.23);

            fixed4 alb = tex2D(_DetailAlbedo, uvx) * bw.x + tex2D(_DetailAlbedo, uvy) * bw.y + tex2D(_DetailAlbedo, uvz) * bw.z;
            fixed4 msk = tex2D(_DetailMask, uvx) * bw.x + tex2D(_DetailMask, uvy) * bw.y + tex2D(_DetailMask, uvz) * bw.z;
            float2 sx = tex2D(_DetailNormal, uvx).rg * 2.0 - 1.0;
            float2 sy = tex2D(_DetailNormal, uvy).rg * 2.0 - 1.0;
            float2 sz = tex2D(_DetailNormal, uvz).rg * 2.0 - 1.0;

            float3 perturb =
                bw.x * (float3(0,0,1) * sx.x + float3(0,1,0) * sx.y) +
                bw.y * (float3(1,0,0) * sy.x + float3(0,0,1) * sy.y) +
                bw.z * (float3(1,0,0) * sz.x + float3(0,1,0) * sz.y);
            sf.n = normalize(wn + perturb * _NormalStrength);

            float wear = _WearAmount;
            float grime = saturate(msk.r * wear);
            float chip = saturate(msk.g * _DetailStrength * wear);

            float3 base = _Color.rgb * lerp(float3(1,1,1), alb.rgb * 1.07, _DetailStrength);
            base = lerp(base, float3(0.74, 0.77, 0.80), chip * 0.65);
            base *= 1.0 - saturate(msk.b * _DetailStrength) * 0.55;
            base *= 1.0 - grime * 0.12;
            sf.albedo = saturate(base);

            sf.metallic = saturate(lerp(_Metallic, 0.92, chip * 0.7));
            float smooth = _Glossiness;
            smooth = lerp(smooth, smooth * 0.45, grime);
            smooth = lerp(smooth, 0.72, chip * 0.45);
            sf.smoothness = saturate(smooth);
            return sf;
        }

        float3 CalcLight(Surf sf, float3 n, float3 v, float3 lightDir, float3 lightCol, float atten)
        {
            float3 l = normalize(lightDir);
            float NdotL = saturate(dot(n, l));
            float NdotV = saturate(dot(n, v)) + 1e-4;
            float3 h = normalize(l + v);
            float NdotH = saturate(dot(n, h));
            float LdotH = saturate(dot(l, h));
            float3 f0 = lerp(float3(0.04, 0.04, 0.04), sf.albedo, sf.metallic);
            float3 diff = sf.albedo * (1.0 - sf.metallic);
            float a = max(0.03, sf.smoothness * sf.smoothness);
            float a2 = a * a;
            float denom = NdotH * NdotH * (a2 - 1.0) + 1.0;
            float D = a2 / (3.14159 * denom * denom + 1e-5);
            float k = (sf.smoothness + 1.0);
            k = k * k / 8.0;
            float G = (NdotL / (NdotL * (1.0 - k) + k + 1e-5)) * (NdotV / (NdotV * (1.0 - k) + k + 1e-5));
            float3 F = f0 + (1.0 - f0) * pow(1.0 - LdotH, 5.0);
            float3 spec = D * G * F / (4.0 * NdotL * NdotV + 1e-4);
            return (diff * 0.3183099 + spec) * lightCol * NdotL * atten;
        }

        float3 AmbientEnv(Surf sf, float3 n, float3 v)
        {
            float NdotV = saturate(dot(n, v));
            float3 r = reflect(-v, n);
            float t = r.y * 0.5 + 0.5;
            float3 env = t > 0.5 ? lerp(_EnvMid.rgb, _EnvTop.rgb, (t - 0.5) * 2.0) : lerp(_EnvBottom.rgb, _EnvMid.rgb, t * 2.0);
            float3 f0 = lerp(float3(0.04, 0.04, 0.04), sf.albedo, sf.metallic);
            float fres = pow(1.0 - NdotV, 5.0);
            float3 fenv = f0 + (max(float3(1.0 - sf.smoothness, 1.0 - sf.smoothness, 1.0 - sf.smoothness), f0) - f0) * fres;
            float3 specEnv = env * fenv * (0.15 + 0.85 * sf.smoothness);
            float3 amb = ShadeSH9(float4(n, 1.0));
            float3 diffAmb = sf.albedo * (1.0 - sf.metallic) * amb;
            return diffAmb + specEnv * 0.9;
        }
        #endif
        ENDCG

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #pragma target 3.0

            fixed4 frag(v2f i) : SV_Target
            {
                Surf sf = ComputeSurface(i);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float atten = SHADOW_ATTENUATION(i);
                float3 col = AmbientEnv(sf, sf.n, v);
                col += CalcLight(sf, sf.n, v, l, _LightColor0.rgb, atten);
                col += _EmissionColor.rgb;
                float rim = pow(1.0 - saturate(dot(sf.n, v)), _RimPower) * _RimStrength;
                col += _RimColor.rgb * rim;
                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1);
            }
            ENDCG
        }

        // Main light has shadows (full shadow variants). Other directional
        // lights in the scene do not cast shadows, so plain fwdadd is enough.
        Pass
        {
            Name "FORWARD_ADD"
            Tags { "LightMode" = "ForwardAdd" }
            Blend One One
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragAdd
            #pragma multi_compile_fwdadd
            #pragma multi_compile_fog
            #pragma target 3.0

            fixed4 fragAdd(v2f i) : SV_Target
            {
                Surf sf = ComputeSurface(i);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float atten = SHADOW_ATTENUATION(i);
                float3 col = CalcLight(sf, sf.n, v, l, _LightColor0.rgb, atten);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0, 0, 0, 0));
                return fixed4(col, 1);
            }
            ENDCG
        }

        // Own shadow pass, so the shader does not depend on the legacy
        // Diffuse fallback for casting shadows.
        Pass
        {
            Name "SHADOWCASTER"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual Cull Back

            CGPROGRAM
            #pragma vertex vertShadow
            #pragma fragment fragShadow
            #pragma multi_compile_shadowcaster
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct v2fShadow
            {
                V2F_SHADOW_CASTER;
            };

            v2fShadow vertShadow(appdata_base v)
            {
                v2fShadow o;
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 fragShadow(v2fShadow i) : SV_Target
            {
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
}
