// Sable-Wake surface shader (Built-in pipeline, Standard lighting).
// Painted metal with world-space panel seams, per-panel tone shifts, rivets, micro bump, scratches,
// grime, chipped edge wear, rim light and emission.
// Floor, walls, props, mech parts and junk all use this shader so the look stays one system.
Shader "Sable/Surface"
{
    Properties
    {
        _Color ("Base Color", Color) = (0.5, 0.5, 0.5, 1)
        _Metallic ("Metallic", Range(0, 1)) = 0.4
        _Glossiness ("Smoothness", Range(0, 1)) = 0.45
        _PanelScale ("Panel Size (m)", Float) = 2
        _PanelLine ("Panel Line Strength", Range(0, 1)) = 0.55
        _PanelTone ("Panel Tone Variation", Range(0, 1)) = 0.14
        _Grime ("Grime Amount", Range(0, 1)) = 0.35
        _GrimeColor ("Grime Color", Color) = (0.07, 0.06, 0.055, 1)
        _RimColor ("Rim Color", Color) = (0.20, 0.28, 0.38, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3.2
        _Bump ("Micro Bump", Range(0, 1)) = 0.35
        _Scratch ("Scratch Amount", Range(0, 1)) = 0.35
        _Rivet ("Rivet Amount", Range(0, 1)) = 0.45
        _WearColor ("Chipped Wear Color", Color) = (0.62, 0.64, 0.66, 1)
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)
        _Pulse ("Emission Pulse", Range(0, 1)) = 0.12
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0

        fixed4 _Color;
        half _Metallic;
        half _Glossiness;
        half _PanelScale;
        half _PanelLine;
        half _PanelTone;
        half _Grime;
        fixed4 _GrimeColor;
        fixed4 _RimColor;
        half _RimPower;
        half _Bump;
        half _Scratch;
        half _Rivet;
        fixed4 _WearColor;
        half4 _EmissionColor;
        half _Pulse;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
            INTERNAL_DATA
            float3 viewDir;
        };

        float Hash21(float2 p)
        {
            p = frac(p * float2(123.34, 456.21));
            p += dot(p, p + 45.32);
            return frac(p.x * p.y);
        }

        float Noise2(float2 p)
        {
            float2 i = floor(p);
            float2 f = frac(p);
            f = f * f * (3.0 - 2.0 * f);
            float a = Hash21(i);
            float b = Hash21(i + float2(1.0, 0.0));
            float c = Hash21(i + float2(0.0, 1.0));
            float d = Hash21(i + float2(1.0, 1.0));
            return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
        }

        float Fbm(float2 p)
        {
            return Noise2(p) * 0.55 + Noise2(p * 2.03 + 7.1) * 0.30 + Noise2(p * 4.01 + 13.7) * 0.15;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 n = normalize(IN.worldNormal);
            float3 an = abs(n);
            // Triplanar coordinates: each face uses its two world axes, so seams line up on any box.
            float2 uv;
            if (an.y >= an.x && an.y >= an.z) uv = IN.worldPos.xz;
            else if (an.x >= an.z) uv = IN.worldPos.zy;
            else uv = IN.worldPos.xy;

            float scale = max(_PanelScale, 0.05);
            float2 cell = uv / scale;
            float2 local = frac(cell);
            float2 edge = min(local, 1.0 - local);
            float seam = 1.0 - smoothstep(0.0, 0.030, min(edge.x, edge.y));
            float seamSoft = 1.0 - smoothstep(0.0, 0.11, min(edge.x, edge.y));
            float tone = Hash21(floor(cell));

            // Rivet dots in a row just inside each panel border.
            float2 rv = float2(local.x * 5.0, local.y * 5.0);
            float2 rvLocal = frac(rv) - 0.5;
            float rivetBand = step(min(edge.x, edge.y), 0.070) * (1.0 - step(min(edge.x, edge.y), 0.028));
            float rivet = rivetBand * (1.0 - smoothstep(0.10, 0.24, length(rvLocal))) * _Rivet;

            // Large stains and fine weathering.
            float grime = Fbm(uv * 0.55 + float2(3.1, 9.4));
            float stain = Fbm(uv * 0.17);
            float wear = Fbm(uv * 2.6 + 11.0);

            // Thin scratches: stretched noise in two directions.
            float scrA = Noise2(float2(uv.x * 26.0 + uv.y * 2.0, uv.y * 3.0 + 1.7));
            float scrB = Noise2(float2(uv.y * 31.0 + uv.x * 1.5, uv.x * 4.0 + 8.3));
            float scratch = saturate((smoothstep(0.86, 0.99, scrA) + smoothstep(0.88, 0.99, scrB)) * _Scratch);

            fixed3 base = _Color.rgb * (1.0 + (tone - 0.5) * _PanelTone * 2.0);
            // Slight per-panel hue drift between cool steel and warm rust.
            base *= lerp(float3(0.94, 0.98, 1.04), float3(1.05, 1.00, 0.94), tone);
            // Chipped paint along panel edges and on deep scratches.
            float chip = saturate(seamSoft * saturate(grime * 1.4 - 0.25) * 1.4 + scratch * 0.5);
            base = lerp(base, _WearColor.rgb, chip * 0.32 * _Scratch);
            base = lerp(base, base * 1.22 + 0.02, rivet * 0.4);
            base = lerp(base, _GrimeColor.rgb, saturate(grime * _Grime * 0.85 + stain * _Grime * 0.35));
            base *= 1.0 - seam * _PanelLine;
            base *= 1.0 - seam * 0.25;

            o.Albedo = base;
            o.Metallic = saturate(_Metallic * (1.0 - grime * 0.35) + chip * 0.25 + rivet * 0.2);
            o.Smoothness = saturate(_Glossiness + (wear - 0.5) * 0.18 - grime * 0.10 + chip * 0.10 - scratch * 0.08 - seam * 0.25);
            float facing = saturate(dot(n, normalize(IN.viewDir)));
            float rim = pow(1.0 - facing, _RimPower);
            float pulse = 1.0 + _Pulse * sin(_Time.y * 1.6 + (IN.worldPos.x + IN.worldPos.z) * 0.37);
            o.Emission = _EmissionColor.rgb * pulse + _RimColor.rgb * rim * (0.32 + 0.68 * saturate(grime + stain * 0.4));
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
