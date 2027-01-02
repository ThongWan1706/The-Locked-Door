// Darkens the view from the edges inwards, leaving a soft clear area
// in the direction the player is looking.
Shader "Custom/DarknessVision"
{
    Properties
    {
        _Edge ("Edge Darkness", Range(0,1)) = 0
        _Center ("Center Darkness", Range(0,1)) = 0
        _ClearAngle ("Clear Angle", Float) = 40
        _SoftAngle ("Soft Angle", Float) = 30
        _Width ("Width", Float) = 1.5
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
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float _Edge;
            float _Center;
            float _ClearAngle;
            float _SoftAngle;
            float _Width;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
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

                return fixed4(0, 0, 0, alpha);
            }
            ENDCG
        }
    }
}