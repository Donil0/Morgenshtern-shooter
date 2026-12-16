Shader "Morgen/Storm Drops"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            float4 _Field;
            float _Flash;
            float _WeatherTime;

            struct Vertex
            {
                float4 vertex : POSITION;
                float2 corner : TEXCOORD0;
                float2 seed : TEXCOORD1;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 corner : TEXCOORD0;
                half3 effect : TEXCOORD1;
            };

            Varyings Vert(Vertex input)
            {
                Varyings output;
                float seed = input.vertex.z;
                float kind = input.seed.x;
                float elapsed = _WeatherTime;
                float2 drift = float2(2.1, 0.9);
                float2 eye = _WorldSpaceCameraPos.xz;
                float2 origin = input.vertex.xy * _Field.x;
                // Select a tile in world space. Camera movement never shifts the drops within it.
                float2 unwrapped = origin + (1 - kind) * drift * elapsed;
                float2 tile = floor((unwrapped - eye) / _Field.x + 0.5);
                float2 planar = unwrapped - tile * _Field.x;
                float2 relative = (planar - eye) / _Field.x;
                float2 boundsFade = saturate((float2(0.5, 0.5) - abs(relative)) * 9.0);
                float radiusFade = boundsFade.x * boundsFade.y;

                float pace = lerp(14, 23, input.seed.y);
                float phase = frac(seed - elapsed * pace / _Field.z);
                float3 center = float3(planar.x, _Field.y + phase * _Field.z, planar.y);
                float3 fall = normalize(float3(drift.x, -pace, drift.y));
                float3 toward = center - _WorldSpaceCameraPos;
                float3 right = normalize(cross(fall, toward) + float3(0.00001, 0, 0));
                float width = lerp(0.012, 0.034, seed);
                float3 world = center + right * input.corner.x * width
                    - fall * input.corner.y * lerp(0.34, 0.71, input.seed.y);
                float fade = smoothstep(0.65, 2.3, length(toward)) * smoothstep(0, 0.07, phase)
                    * (1 - smoothstep(0.91, 1, phase)) * radiusFade;

                if (kind > 0.5)
                {
                    float age = frac(seed + elapsed * lerp(0.8, 1.55, input.seed.y));
                    float progress = saturate(age * 2.4);
                    float radius = lerp(0.045, lerp(0.17, 0.31, input.seed.y), progress);
                    world = float3(planar.x + radius*input.corner.x, _Field.y + 0.015,
                        planar.y + radius*input.corner.y);
                    fade = (1 - progress) * radiusFade;
                }

                output.position = UnityWorldToClipPos(world);
                output.corner = input.corner;
                output.effect = half3(kind, fade, seed);
                return output;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                half kind = input.effect.x;
                half seed = input.effect.z;
                half drop = saturate(1 - abs(input.corner.x))
                    * smoothstep(0, 0.15, input.corner.y) * (1 - input.corner.y);
                half ring = 1 - smoothstep(0.025, 0.16, abs(length(input.corner) - 0.79));
                half opacity = lerp(drop * lerp(0.25, 0.52, seed), ring * 0.22, kind) * input.effect.y;
                half3 tint = lerp(half3(0.62, 0.74, 0.86), half3(0.70, 0.81, 0.9), kind);
                return half4(lerp(tint, half3(0.91, 0.96, 1), saturate(_Flash)), opacity);
            }
            ENDCG
        }
    }
}
