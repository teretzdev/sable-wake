// Sable-Wake hazard shader (Built-in pipeline, Standard lighting).
// Diagonal warning stripes in world space (triplanar), with worn paint noise, panel seams and a
// soft emissive glow from the bright stripe colour. Used for bay lines, pad frames and beacons.
Shader "Sable/Hazard"
{
    Properties
    {
        _ColorA ("Stripe Bright", Color) = (0.95, 0.62, 0.16, 1)
        _ColorB ("Stripe Dark", Color) = (0.06, 0.065, 0.07, 1)
        _Metallic ("Metallic", Range(0, 1)) = 0.20
        _Glossiness ("Smoothness", Range(0, 1)) = 0.35
        _StripeScale ("Stripe Density", Float) = 1.8
        _StripeWidth ("Stripe Width", Range(0.1, 0.9)) = 0.5
        _Wear ("Paint Wear", Range(0, 1)) = 0.35
        [HDR] _EmissionColor ("Emission Color", Color) = (0.6, 0.32, 0.05, 1)
        _Emission ("Emission Strength", Range(0, 4)) = 1.0
        _Pulse ("Emission Pulse", Range(0, 1)) = 0.12
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0

        fixed4 _ColorA;
        fixed4 _ColorB;
        half _Metallic;
        half _Glossiness;
        half _StripeScale;
        half _StripeWidth;
        half _Wear;
        half4 _EmissionColor;
        half _Emission;
        half _Pulse;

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
            return Noise2(p) * 0.6 + Noise2(p * 2.1 + 7.1) * 0.3 + Noise2(p * 4.2 + 13.7) * 0.1;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 n = normalize(IN.worldNormal);
            float3 an = abs(n);
            float2 uv;
            if (an.y >= an.x && an.y >= an.z) uv = IN.worldPos.xz;
            else if (an.x >= an.z) uv = IN.worldPos.zy;
            else uv = IN.worldPos.xy;

            // Diagonal stripes from a rotated world-space coordinate.
            float2 diag = float2(uv.x + uv.y, uv.x - uv.y) * 0.7071;
            float scale = max(_StripeScale, 0.05);
            float s = frac(diag.x / scale);
            float stripe = step(1.0 - _StripeWidth, s);
            // Soften the edge a touch so distant stripes do not shimmer.
            stripe = lerp(stripe, smoothstep(1.0 - _StripeWidth - 0.04, 1.0 - _StripeWidth + 0.04, s), 0.35);

            float wear = Fbm(uv * 3.1 + 4.3);
            float grime = Fbm(uv * 0.6 + 1.9);
            float chip = smoothstep(0.62, 0.85, wear) * _Wear;

            fixed3 col = lerp(_ColorB.rgb, _ColorA.rgb, stripe);
            col = lerp(col, _ColorB.rgb * 1.25, chip);
            col *= 1.0 - grime * 0.25;
            float seam = 1.0 - smoothstep(0.0, 0.035, min(frac(uv.x / 2.0), 1.0 - frac(uv.x / 2.0)));
            col *= 1.0 - seam * 0.25;

            o.Albedo = col;
            o.Metallic = _Metallic * (1.0 - chip * 0.5);
            o.Smoothness = saturate(_Glossiness - grime * 0.15 + chip * 0.2);
            float pulse = 1.0 + _Pulse * sin(_Time.y * 1.7 + (IN.worldPos.x + IN.worldPos.z) * 0.35);
            o.Emission = _EmissionColor.rgb * stripe * (1.0 - chip * 0.7) * _Emission * pulse;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
