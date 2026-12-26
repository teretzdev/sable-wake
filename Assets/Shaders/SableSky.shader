// Sable-Wake skybox (Built-in pipeline): dusk gradient, layered lit cloud bands, faint stars,
// a warm sun disc with a tight core, ring and wide halo, and a glow pool at the horizon.
// Set as RenderSettings.skybox by SableLookBuilder; the sun direction is opposite the key light.
Shader "Sable/Sky"
{
    Properties
    {
        _TopColor ("Zenith Color", Color) = (0.10, 0.16, 0.26, 1)
        _MidColor ("Mid Sky Color", Color) = (0.24, 0.30, 0.42, 1)
        _HorizonColor ("Horizon Color", Color) = (0.62, 0.52, 0.42, 1)
        _GroundColor ("Below Horizon Color", Color) = (0.08, 0.09, 0.11, 1)
        _SunColor ("Sun Color", Color) = (1.0, 0.82, 0.58, 1)
        _SunDir ("Sun Direction", Vector) = (0.35, 0.55, 0.45, 0)
        _Haze ("Horizon Haze", Range(0, 2)) = 0.8
        _Stars ("Star Amount", Range(0, 1)) = 0.35
        _Clouds ("Cloud Amount", Range(0, 1)) = 0.45
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _MidColor;
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            fixed4 _SunColor;
            float4 _SunDir;
            float _Haze;
            float _Stars;
            float _Clouds;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            float Hash31(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise2(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash31(float3(i, 1.0));
                float b = Hash31(float3(i + float2(1.0, 0.0), 1.0));
                float c = Hash31(float3(i + float2(0.0, 1.0), 1.0));
                float d = Hash31(float3(i + float2(1.0, 1.0), 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float Fbm(float2 p)
            {
                return Noise2(p) * 0.52 + Noise2(p * 2.03 + 5.3) * 0.28 + Noise2(p * 4.07 + 11.7) * 0.14
                    + Noise2(p * 8.1 + 23.1) * 0.06;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float up = saturate(d.y);
                // Three-stop gradient: warm horizon, cool mid sky, deep zenith.
                float3 col = lerp(_HorizonColor.rgb, _MidColor.rgb, smoothstep(0.0, 0.32, up));
                col = lerp(col, _TopColor.rgb, smoothstep(0.22, 0.95, up));
                col = lerp(col, _GroundColor.rgb, saturate(-d.y * 4.0));

                float3 sun = normalize(_SunDir.xyz);
                float s = saturate(dot(d, sun));

                // Horizon glow pool under the sun.
                float azimuth = saturate(1.0 - length(normalize(float3(d.x, 0.0, d.z)) - normalize(float3(sun.x, 0.0, sun.z))));
                float lowBand = exp(-abs(d.y) * 7.0);
                col += _SunColor.rgb * pow(azimuth, 3.0) * lowBand * 0.30;

                // Sun disc, tight core, ring and wide halo.
                col += _SunColor.rgb * pow(s, 1600.0) * 6.0;
                col += _SunColor.rgb * pow(s, 220.0) * 0.9;
                col += _SunColor.rgb * pow(s, 24.0) * 0.32;
                col += _SunColor.rgb * pow(s, 6.0) * 0.16;

                // High cloud streaks, lit warm near the sun and cool away from it.
                if (d.y > 0.01 && _Clouds > 0.001)
                {
                    float2 cp = d.xz / (d.y + 0.16) * 1.5 + float2(1.7, 0.4);
                    float n = Fbm(cp * float2(1.0, 2.4));
                    float detail = Fbm(cp * float2(3.4, 6.2) + 4.7);
                    float density = smoothstep(0.46, 0.74, n + detail * 0.22);
                    float fade = smoothstep(0.01, 0.22, d.y) * (1.0 - smoothstep(0.75, 1.0, d.y) * 0.4);
                    float3 shadowSide = lerp(_MidColor.rgb * 1.15, _TopColor.rgb * 1.2, 0.4);
                    float3 litSide = lerp(_SunColor.rgb * 1.15, _HorizonColor.rgb * 1.2, 0.25);
                    float3 cloudCol = lerp(shadowSide, litSide, pow(s, 1.6) * 0.85 + density * 0.15);
                    col = lerp(col, cloudCol, density * fade * _Clouds * 0.72);
                }

                // Sparse stars in the clearer upper sky.
                if (d.y > 0.18 && _Stars > 0.001)
                {
                    float3 sp = d * 190.0;
                    float3 cellp = floor(sp);
                    float star = step(0.9978, Hash31(cellp));
                    float twinkle = 0.6 + 0.4 * sin(_Time.y * 2.0 + Hash31(cellp + 3.0) * 40.0);
                    col += star * twinkle * _Stars * smoothstep(0.18, 0.6, d.y) * float3(0.82, 0.90, 1.0);
                }

                float band = exp(-abs(d.y) * 10.0);
                col = lerp(col, _HorizonColor.rgb, saturate(_Haze * 0.32 * band));

                // Dither to hide 8-bit banding in the long sky gradient.
                col += (frac(sin(dot(i.pos.xy, float2(12.9898, 78.233))) * 43758.5453) - 0.5) * (1.5 / 255.0);
                return fixed4(saturate(col), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
