// Sable-Wake full-screen grade (Built-in pipeline image effect, used by SableGrade.cs).
// Splits shadows cool and highlights warm, adds exposure, ACES filmic tone mapping, dual-scale
// bloom on bright pixels, slight edge chromatic aberration, light grain and a vignette.
Shader "Sable/Grade"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Exposure ("Exposure", Range(0.4, 2)) = 0.9
        _Contrast ("Contrast", Range(0.5, 2)) = 1.12
        _Saturation ("Saturation", Range(0, 2)) = 1.10
        _ShadowTint ("Shadow Tint", Color) = (0.90, 0.97, 1.10, 1)
        _HighlightTint ("Highlight Tint", Color) = (1.08, 1.00, 0.90, 1)
        _Vignette ("Vignette", Range(0, 1)) = 0.34
        _Grain ("Grain", Range(0, 0.08)) = 0.018
        _Bloom ("Bloom", Range(0, 2)) = 0.55
        _BloomThreshold ("Bloom Threshold", Range(0, 2.5)) = 0.72
        _Aberration ("Edge Chromatic Aberration", Range(0, 0.02)) = 0.0025
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Exposure;
            float _Contrast;
            float _Saturation;
            float _Vignette;
            float _Grain;
            float _Bloom;
            float _BloomThreshold;
            float _Aberration;
            fixed4 _ShadowTint;
            fixed4 _HighlightTint;

            float3 Bright(float2 uv)
            {
                float3 c = tex2D(_MainTex, uv).rgb * _Exposure;
                float l = dot(c, float3(0.299, 0.587, 0.114));
                float k = smoothstep(_BloomThreshold, _BloomThreshold + 0.5, l);
                return min(c, 8.0) * k;
            }

            float3 ACESFilm(float3 x)
            {
                // Narkowicz ACES approximation.
                x = max(x, 0.0);
                return saturate((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14));
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float2 d = uv - 0.5;
                float r2 = dot(d, d);

                // Slight chromatic fringe toward the frame edges.
                float3 col;
                if (_Aberration > 0.0001)
                {
                    float2 shift = d * (r2 * _Aberration * 8.0);
                    col.r = tex2D(_MainTex, uv + shift).r;
                    col.g = tex2D(_MainTex, uv).g;
                    col.b = tex2D(_MainTex, uv - shift).b;
                }
                else
                {
                    col = tex2D(_MainTex, uv).rgb;
                }
                col *= _Exposure;

                // Soft bloom from bright pixels: a tight ring plus a wide ring.
                if (_Bloom > 0.001)
                {
                    float2 t = _MainTex_TexelSize.xy;
                    float3 tight = Bright(uv + float2(1.5, 0.0) * t) + Bright(uv - float2(1.5, 0.0) * t)
                        + Bright(uv + float2(0.0, 1.5) * t) + Bright(uv - float2(0.0, 1.5) * t)
                        + Bright(uv + float2(1.1, 1.1) * t) + Bright(uv + float2(-1.1, 1.1) * t)
                        + Bright(uv + float2(1.1, -1.1) * t) + Bright(uv - float2(1.1, 1.1) * t);
                    float3 wide = Bright(uv + float2(5.0, 0.0) * t) + Bright(uv - float2(5.0, 0.0) * t)
                        + Bright(uv + float2(0.0, 5.0) * t) + Bright(uv - float2(0.0, 5.0) * t)
                        + Bright(uv + float2(3.6, 3.6) * t) + Bright(uv + float2(-3.6, 3.6) * t)
                        + Bright(uv + float2(3.6, -3.6) * t) + Bright(uv - float2(3.6, 3.6) * t);
                    col += (tight * 0.075 + wide * 0.045) * _Bloom;
                }

                // Filmic tone map, then split toning and contrast/saturation.
                col = ACESFilm(col * 1.05);
                float l = dot(col, float3(0.299, 0.587, 0.114));
                col *= lerp(_ShadowTint.rgb, _HighlightTint.rgb, smoothstep(0.08, 0.85, l));
                col = (col - 0.42) * _Contrast + 0.42;
                float l2 = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(float3(l2, l2, l2), col, _Saturation);

                // Cool-tinted vignette corners.
                float vig = smoothstep(0.16, 0.78, r2);
                col *= 1.0 - _Vignette * vig;
                col += float3(0.006, 0.010, 0.016) * vig;

                // Animated light film grain.
                float2 px = uv * _ScreenParams.xy + frac(_Time.y) * 61.0;
                float n = frac(sin(dot(px, float2(12.9898, 78.233))) * 43758.5453) - 0.5;
                col += n * _Grain;
                return fixed4(saturate(col), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
