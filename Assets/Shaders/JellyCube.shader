Shader "HappyCube/Jelly Cube"
{
    Properties
    {
        [Header(Body)]
        [MainColor] _BaseColor ("Base Color", Color) = (1, 0.41, 0.32, 1)
        _Glow ("Glow", Range(0, 12)) = 6
        _Lean ("Lean (XZ)", Vector) = (0, 0, 0, 0)
        _BaseHeight ("Base Height", Float) = 0

        [Header(Face)]
        _FaceColor ("Face Color", Color) = (1, 0.84, 0.64, 1)
        _Look ("Look Direction", Vector) = (0, 0, 0, 0)

        [Header(Eyes)]
        _EyeOpen ("Open", Range(0, 1.4)) = 1
        _EyeHappy ("Happy", Range(0, 1)) = 0
        _EyeSqueeze ("Squeeze", Range(0, 1)) = 0
        _EyeDizzy ("Dizzy", Range(0, 1)) = 0
        _DizzyAngle ("Dizzy Angle", Float) = 0
        _Wink ("Wink", Range(0, 1)) = 0

        [Header(Mouth)]
        _MouthWidth ("Half Width", Range(0.01, 0.35)) = 0.12
        _MouthTop ("Top Lip Height", Range(-0.2, 0.2)) = -0.03
        _MouthBottom ("Bottom Lip Height", Range(-0.25, 0.2)) = -0.075
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex JellyVertex
            #pragma fragment JellyFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _FaceColor;
                float4 _Lean;
                float4 _Look;
                float _Glow;
                float _BaseHeight;
                float _EyeOpen;
                float _EyeHappy;
                float _EyeSqueeze;
                float _EyeDizzy;
                float _DizzyAngle;
                float _Wink;
                float _MouthWidth;
                float _MouthTop;
                float _MouthBottom;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 normalOS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
            };

            Varyings JellyVertex(Attributes input)
            {
                Varyings output;
                output.positionOS = input.positionOS.xyz;
                output.normalOS = input.normalOS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);

                // Bends the cube sideways: the higher the vertex, the further it moves.
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float height = max(0.0, positionWS.y - _BaseHeight);
                positionWS.xz += _Lean.xy * height * height;
                output.positionCS = TransformWorldToHClip(positionWS);
                return output;
            }

            // ---------- Face shapes (signed distances, negative = inside) ----------

            float SegmentDistance(float2 p, float2 a, float2 b)
            {
                float2 pa = p - a;
                float2 ba = b - a;
                return length(pa - ba * saturate(dot(pa, ba) / max(dot(ba, ba), 0.000001)));
            }

            // Filled shape between two curves that meet at both ends: a smile, a frown or an "o".
            float CrescentDistance(float2 p, float halfWidth, float top, float bottom, float thickness)
            {
                const int SegmentCount = 14;
                float2 previousTop = float2(-halfWidth, 0.0);
                float2 previousBottom = previousTop;
                float outline = 10.0;

                for (int i = 1; i <= SegmentCount; i++)
                {
                    float t = -cos(PI * i / SegmentCount);
                    float arch = pow(saturate(1.0 - t * t), 0.75);
                    float2 topPoint = float2(t * halfWidth, top * arch);
                    float2 bottomPoint = float2(t * halfWidth, bottom * arch);
                    outline = min(outline, SegmentDistance(p, previousTop, topPoint));
                    outline = min(outline, SegmentDistance(p, previousBottom, bottomPoint));
                    previousTop = topPoint;
                    previousBottom = bottomPoint;
                }

                float across = p.x / halfWidth;
                float archHere = pow(saturate(1.0 - across * across), 0.75);
                bool isInside = abs(across) < 1.0 && p.y < top * archHere && p.y > bottom * archHere;
                return (isInside ? -outline : outline) - thickness;
            }

            // Happy eye of the achievement icon: a raised arc over a small filled one.
            float HappyEyeDistance(float2 p)
            {
                const int SegmentCount = 8;
                float2 start = float2(0.072, 0.052);
                float2 control = float2(0.02, 0.17);
                float2 end = float2(-0.075, 0.092);
                float2 previousPoint = start;
                float upperArc = 10.0;

                for (int i = 1; i <= SegmentCount; i++)
                {
                    float t = (float)i / SegmentCount;
                    float2 nextPoint = lerp(lerp(start, control, t), lerp(control, end, t), t);
                    upperArc = min(upperArc, SegmentDistance(p, previousPoint, nextPoint));
                    previousPoint = nextPoint;
                }

                float lowerArc = CrescentDistance(p + float2(0.0, 0.088), 0.074, 0.074, 0.02, 0.009);
                return min(upperArc - 0.018, lowerArc);
            }

            float SpiralDistance(float2 p)
            {
                float pitch = 0.052;
                float turns = length(p) / pitch - (atan2(p.y, p.x) + _DizzyAngle) / TWO_PI;
                return max(abs(frac(turns) - 0.5) * pitch - 0.0125, length(p) - 0.115);
            }

            float OpenEyeDistance(float2 p)
            {
                p.y -= 0.055;
                float halfHeight = 0.028 * _EyeOpen;
                float open = SegmentDistance(p, float2(0.0, -halfHeight), float2(0.0, halfHeight)) - 0.05;
                float closed = SegmentDistance(p, float2(-0.066, 0.0), float2(0.066, 0.0)) - 0.017;
                return lerp(closed, open, saturate(_EyeOpen * 2.0));
            }

            float SqueezedEyeDistance(float2 p)
            {
                return SegmentDistance(float2(p.x, abs(p.y)), float2(-0.055, 0.0), float2(0.055, 0.06)) - 0.018;
            }

            // Shapes never morph into each other: the eye closes, changes shape and opens again.
            float EyeDistance(float2 p, float side)
            {
                p.x *= side;
                float happy = saturate(_EyeHappy + (side > 0.0 ? _Wink : 0.0));
                float3 closing = abs(2.0 * float3(happy, _EyeSqueeze, _EyeDizzy) - 1.0);
                float openness = max(closing.x * closing.y * closing.z, 0.12);
                p.y = (p.y - 0.03) / openness + 0.03;

                if (_EyeDizzy > 0.5) return SpiralDistance(p);
                if (_EyeSqueeze > 0.5) return SqueezedEyeDistance(p);
                // The wink sits higher so it lines up with the open eye.
                if (happy > 0.5) return HappyEyeDistance(p - float2(0.0, side > 0.0 ? 0.05 * _Wink : 0.0));
                return OpenEyeDistance(p);
            }

            float Fill(float signedDistance)
            {
                float smoothing = max(fwidth(signedDistance) * 0.75, 0.0005);
                return 1.0 - smoothstep(-smoothing, smoothing, signedDistance);
            }

            float FaceMask(float2 p)
            {
                p -= _Look.xy * 0.06;
                float side = p.x < 0.0 ? -1.0 : 1.0;
                float eyes = Fill(EyeDistance(p - float2(0.31 * side, 0.1), side));
                float mouth = Fill(CrescentDistance(p - float2(0.0, -0.112), _MouthWidth, _MouthTop, _MouthBottom, 0.014));
                return max(eyes, mouth);
            }

            // ---------- Shading ----------

            // Flat color for each side of the cube, blended while it turns.
            float3 ShadeBody(float3 normal)
            {
                float3 weight = normal * normal;
                float3 color = _BaseColor.rgb;
                float3 topColor = color + float3(0.06, 0.115, 0.108);
                float3 bottomColor = color * float3(0.8, 0.4, 0.9);
                float3 leftColor = color * float3(1.0, 0.45, 1.2);
                float3 rightColor = color * float3(0.98, 0.88, 0.92);
                float3 vertical = normal.y > 0.0 ? topColor : bottomColor;
                float3 horizontal = normal.x > 0.0 ? rightColor : leftColor;
                return horizontal * weight.x + vertical * weight.y + color * weight.z;
            }

            half4 JellyFragment(Varyings input) : SV_Target
            {
                float3 color = ShadeBody(normalize(input.normalWS));
                // Pushes only the brightest channel over 1, so bloom makes a colored halo.
                color += smoothstep(0.75, 1.0, color) * _Glow;

                float isFrontSide = step(0.5, -input.normalOS.z);
                float face = FaceMask(input.positionOS.xy) * isFrontSide;
                return half4(lerp(color, _FaceColor.rgb, face), 1);
            }
            ENDHLSL
        }
    }
}
