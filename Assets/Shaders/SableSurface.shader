// Sable-Wake surface shader (Built-in pipeline, Standard lighting).
// Painted metal with world-space panel seams, per-panel tone shifts, grime, edge rim and emission.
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
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)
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
        half4 _EmissionColor;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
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
            float seam = 1.0 - smoothstep(0.0, 0.035, min(edge.x, edge.y));
            float tone = Hash21(floor(cell));

            float grime = Fbm(uv * 0.7);
            float wear = Fbm(uv * 2.3 + 11.0);

            fixed3 col = _Color.rgb * (1.0 + (tone - 0.5) * _PanelTone * 2.0);
            col = lerp(col, _GrimeColor.rgb, saturate(grime * _Grime * 1.3));
            col *= 1.0 - seam * _PanelLine;

            o.Albedo = col;
            o.Metallic = saturate(_Metallic * (1.0 - grime * 0.5));
            o.Smoothness = saturate(_Glossiness + (wear - 0.5) * 0.25 - grime * 0.15);
            float facing = saturate(dot(n, normalize(IN.viewDir)));
            float rim = pow(1.0 - facing, _RimPower);
            o.Emission = _EmissionColor.rgb + _RimColor.rgb * rim * (0.35 + 0.65 * saturate(grime));
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
