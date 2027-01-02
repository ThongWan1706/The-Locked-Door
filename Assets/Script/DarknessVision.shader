// Darkens the view from the edges inwards, leaving a soft clear area
// in the direction the player is looking. Can also blur the view.
Shader "Custom/DarknessVision"
{
    Properties
    {
        _Edge ("Edge Darkness", Range(0,1)) = 0
        _Center ("Center Darkness", Range(0,1)) = 0
        _ClearAngle ("Clear Angle", Float) = 40
        _SoftAngle ("Soft Angle", Float) = 30
        _Width ("Width", Float) = 1.5
        _Blur ("Blur", Range(0,1)) = 0
        _BlurSize ("Blur Size", Float) = 0.03
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
        }

        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float _Edge;
            float _Center;
            float _ClearAngle;
            float _SoftAngle;
            float _Width;
            float _Blur;
            float _BlurSize;

            // What the camera sees, without UI or see-through objects
            UNITY_DECLARE_SCREENSPACE_TEXTURE(_CameraOpaqueTexture);

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.screenPos = ComputeScreenPos(o.vertex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                // Direction of this pixel as seen from each eye, relative to the head
                float3 dir = normalize(i.worldPos - _WorldSpaceCameraPos);
                dir = normalize(mul((float3x3)unity_WorldToObject, dir));

                // Squash sideways, so the clear area becomes a wide oval
                dir = normalize(float3(dir.x / max(_Width, 0.1), dir.y, dir.z));
                float angle = degrees(acos(clamp(dir.z, -1, 1)));

                // Gentle fade that starts right at the clear area
                float t = saturate((angle - _ClearAngle) / max(_SoftAngle, 0.01));
                t = lerp(t, smoothstep(0, 1, t), 0.5);

                // Match how brightness looks to the eye (and in Figma)
                float brightness = 1 - lerp(_Center, _Edge, t);
                float alpha = 1 - pow(max(brightness, 0), 2.2);

                // Tiny noise hides the visible rings in dark gradients
                float noise = frac(52.9829189 * frac(dot(i.vertex.xy, float2(0.06711056, 0.00583715))));
                alpha = saturate(alpha + (noise - 0.5) / 255.0);

                if (_Blur <= 0.001) return fixed4(0, 0, 0, alpha);

                // Average points in a small spiral around this pixel
                float2 uv = i.screenPos.xy / i.screenPos.w;
                float2 size = float2(_ScreenParams.y / _ScreenParams.x, 1) * _BlurSize * _Blur;
                float3 sum = 0;
                for (int n = 0; n < 20; n++)
                {
                    float r = sqrt((n + 0.5) / 20.0);
                    float a = n * 2.39996 + noise * 6.28318;
                    float2 p = saturate(uv + float2(cos(a), sin(a)) * r * size);
                    sum += UNITY_SAMPLE_SCREENSPACE_TEXTURE(_CameraOpaqueTexture, p).rgb;
                }
                float3 blurred = sum / 20.0;

                // Ease from the sharp view into the blurred one, then apply the darkness
                float k = saturate(_Blur * 5);
                float cover = 1 - (1 - alpha) * (1 - k);
                return float4(blurred * (1 - alpha) * k / max(cover, 0.0001), cover);
            }
            ENDCG
        }
    }
}