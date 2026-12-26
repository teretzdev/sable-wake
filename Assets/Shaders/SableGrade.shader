// Sable-Wake full-screen grade (Built-in pipeline image effect, used by SableGrade.cs).
// Splits shadows cool and highlights warm, adds contrast and saturation, a vignette and light grain.
Shader "Sable/Grade"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Contrast ("Contrast", Range(0.5, 2)) = 1.12
        _Saturation ("Saturation", Range(0, 2)) = 1.10
        _ShadowTint ("Shadow Tint", Color) = (0.90, 0.97, 1.10, 1)
        _HighlightTint ("Highlight Tint", Color) = (1.08, 1.00, 0.90, 1)
        _Vignette ("Vignette", Range(0, 1)) = 0.34
        _Grain ("Grain", Range(0, 0.08)) = 0.018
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
            float _Contrast;
            float _Saturation;
            float _Vignette;
            float _Grain;
            fixed4 _ShadowTint;
            fixed4 _HighlightTint;

            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                float l = dot(c.rgb, float3(0.299, 0.587, 0.114));
                float3 col = c.rgb * lerp(_ShadowTint.rgb, _HighlightTint.rgb, smoothstep(0.10, 0.90, l));
                col = (col - 0.5) * _Contrast + 0.5;
                float l2 = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(float3(l2, l2, l2), col, _Saturation);
                float2 d = i.uv - 0.5;
                col *= 1.0 - _Vignette * smoothstep(0.18, 0.75, dot(d, d));
                float2 px = i.uv * _ScreenParams.xy + frac(_Time.y) * 61.0;
                float n = frac(sin(dot(px, float2(12.9898, 78.233))) * 43758.5453) - 0.5;
                col += n * _Grain;
                return fixed4(saturate(col), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
