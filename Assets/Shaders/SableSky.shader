// Sable-Wake skybox (Built-in pipeline): hazy dusk gradient with a warm sun disc and glow.
// Set as RenderSettings.skybox by SableLookBuilder; the sun direction is opposite the key light.
Shader "Sable/Sky"
{
    Properties
    {
        _TopColor ("Zenith Color", Color) = (0.10, 0.16, 0.26, 1)
        _HorizonColor ("Horizon Color", Color) = (0.62, 0.52, 0.42, 1)
        _GroundColor ("Below Horizon Color", Color) = (0.08, 0.09, 0.11, 1)
        _SunColor ("Sun Color", Color) = (1.0, 0.82, 0.58, 1)
        _SunDir ("Sun Direction", Vector) = (0.35, 0.55, 0.45, 0)
        _Haze ("Horizon Haze", Range(0, 2)) = 0.8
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
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            fixed4 _SunColor;
            float4 _SunDir;
            float _Haze;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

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
                float3 col = lerp(_HorizonColor.rgb, _TopColor.rgb, pow(up, 0.45));
                col = lerp(col, _GroundColor.rgb, saturate(-d.y * 4.0));

                float3 sun = normalize(_SunDir.xyz);
                float s = saturate(dot(d, sun));
                col += _SunColor.rgb * pow(s, 900.0) * 2.0;
                col += _SunColor.rgb * pow(s, 8.0) * 0.22;

                float band = exp(-abs(d.y) * 10.0);
                col = lerp(col, _HorizonColor.rgb, saturate(_Haze * 0.35 * band));
                return fixed4(saturate(col), 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
