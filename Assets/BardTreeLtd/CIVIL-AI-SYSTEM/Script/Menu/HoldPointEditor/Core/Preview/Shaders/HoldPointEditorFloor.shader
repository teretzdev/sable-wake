// No LightMode tag (SRPDefaultUnlit) so every pipeline draws it. Object space, as HDRP renders
// camera-relative and a world-space grid would slide with the view.
Shader "Hidden/BardTreeLtd/Hold Point Editor Floor"
{
    Properties
    {
        _LineColor ("Line Colour", Color) = (0.8, 0.8, 0.8, 1)
        _FillColor ("Fill Colour", Color) = (0.5, 0.5, 0.5, 0.12)
        _MinorSpacing ("Minor Spacing (m)", Float) = 0.25
        _MajorSpacing ("Major Spacing (m)", Float) = 1
        _MinorAlpha ("Minor Alpha", Range(0, 1)) = 0.18
        _MajorAlpha ("Major Alpha", Range(0, 1)) = 0.45
        _AxisAlpha ("Axis Alpha", Range(0, 1)) = 0.8
        _FadeStart ("Fade Start (m)", Float) = 3
        _FadeEnd ("Fade End (m)", Float) = 18
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off
            ColorMask RGB

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5

            #include "UnityCG.cginc"

            float4 _LineColor;
            float4 _FillColor;
            float _MinorSpacing;
            float _MajorSpacing;
            float _MinorAlpha;
            float _MajorAlpha;
            float _AxisAlpha;
            float _FadeStart;
            float _FadeEnd;

            // Bound globally by HDRP, which pre-exposes everything by texel 0. Unbound (zero) elsewhere.
            Texture2D _ExposureTexture;

            float GetExposureMultiplier()
            {
                float exposure = _ExposureTexture.Load(int3(0, 0, 0)).x;
                return exposure > 0.0 ? exposure : 1.0;
            }

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 ground : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.ground = v.vertex.xz;
                return o;
            }

            // Crowding lets a dense grid fade out before it turns into moire.
            float GridLines(float2 ground, float spacing, out float crowding)
            {
                float2 coord = ground / spacing;
                float2 width = max(fwidth(coord), 1e-5);
                float2 distanceToLine = abs(frac(coord - 0.5) - 0.5) / width;

                crowding = max(width.x, width.y);
                return 1.0 - saturate(min(distanceToLine.x, distanceToLine.y));
            }

            float AxisLine(float value)
            {
                float width = max(fwidth(value), 1e-5);
                return 1.0 - saturate(abs(value) / (width * 1.5));
            }

            half4 frag(v2f i) : SV_Target
            {
                float minorCrowding;
                float majorCrowding;
                float minor = GridLines(i.ground, _MinorSpacing, minorCrowding);
                float major = GridLines(i.ground, _MajorSpacing, majorCrowding);
                float axis = max(AxisLine(i.ground.x), AxisLine(i.ground.y));

                minor *= saturate(1.0 - (minorCrowding - 0.15) / 0.2);
                major *= saturate(1.0 - (majorCrowding - 0.3) / 0.3);

                float lineAlpha = max(max(minor * _MinorAlpha, major * _MajorAlpha), axis * _AxisAlpha);
                float fade = 1.0 - saturate((length(i.ground) - _FadeStart) / max(1e-4, _FadeEnd - _FadeStart));

                float fillAlpha = _FillColor.a * (1.0 - lineAlpha);
                float3 premultiplied = (_LineColor.rgb * lineAlpha + _FillColor.rgb * fillAlpha) * fade;
                float alpha = (lineAlpha + fillAlpha) * fade;

                return half4(premultiplied * GetExposureMultiplier(), alpha);
            }
            ENDCG
        }
    }

    Fallback Off
}
