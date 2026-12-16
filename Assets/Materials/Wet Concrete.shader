Shader "Morgen/Wet Concrete"
{
    Properties
    {
        _Color ("Concrete Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Concrete Albedo", 2D) = "white" {}
        [Normal] _BumpMap ("Concrete Normal", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0, 2)) = 1
        [NoScaleOffset] _MetallicGlossMap ("Dry Smoothness (A)", 2D) = "black" {}
        _GlossMapScale ("Dry Smoothness Scale", Range(0, 1)) = 1

        _PuddleMask ("Puddle Depth", 2D) = "black" {}
        _Wetness ("Wetness", Range(0, 1)) = 1
        _RippleStrength ("Ripple Strength", Range(0, 0.03)) = 0.006
        _ReflectionStrength ("Reflection Strength", Range(0, 2)) = 1
        [NoScaleOffset] _ReflectionCube ("Baked Room Reflection", Cube) = "" {}
        _ReflectionCenter ("Capture Position", Vector) = (-5, -12, -9, 0)
        _ReflectionMin ("Room Minimum", Vector) = (-43.143, -12.64, -45.596, 0)
        _ReflectionMax ("Room Maximum", Vector) = (19.257, 18.62, 16.804, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 250

        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard fullforwardshadows
        #include "UnityStandardUtils.cginc"

        sampler2D _MainTex, _BumpMap, _MetallicGlossMap, _PuddleMask;
        UNITY_DECLARE_TEXCUBE(_ReflectionCube);
        half4 _ReflectionCube_HDR;
        fixed4 _Color;
        half _BumpScale, _GlossMapScale, _Wetness, _RippleStrength, _ReflectionStrength;
        float3 _ReflectionCenter, _ReflectionMin, _ReflectionMax;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_PuddleMask;
            float3 worldPos;
            float3 worldNormal;
            INTERNAL_DATA
        };

        float3 RoomReflectionDirection(float3 position, float3 direction)
        {
            float3 raySign = step(0, direction) * 2 - 1;
            float3 bound = lerp(_ReflectionMin, _ReflectionMax, step(0, direction));
            float3 distances = (bound - position) / (raySign * max(abs(direction), 0.0001));
            float distance = max(0, min(distances.x, min(distances.y, distances.z)));
            return (position - _ReflectionCenter) + direction * distance;
        }

        void surf(Input input, inout SurfaceOutputStandard output)
        {
            float2 uv = input.uv_MainTex;
            half depth = tex2D(_PuddleMask, input.uv_PuddleMask).r;
            half damp = smoothstep(0.06, 0.45, depth * _Wetness);
            half pool = smoothstep(0.62, 0.75, depth * _Wetness);
            half3 concrete = UnpackScaleNormal(tex2D(_BumpMap, uv), _BumpScale);
            half3 baseColor = tex2D(_MainTex, uv).rgb * _Color.rgb;
            half drySmoothness = tex2D(_MetallicGlossMap, uv).a * _GlossMapScale;

            output.Albedo = baseColor * lerp(1, 0.66, damp) * lerp(1, 0.68, pool);
            output.Normal = normalize(lerp(concrete, half3(0, 0, 1), pool * 0.985));
            output.Smoothness = lerp(lerp(drySmoothness, 0.57, damp), 0.94, pool);
            output.Metallic = 0;
            output.Occlusion = 1;
            output.Alpha = 1;

            // Add the baked room only to the wet surface so other materials keep their lighting.
            float2 position = input.worldPos.xz;
            half2 ripple = half2(sin(dot(position, float2(9.4, 5.2)) + _Time.y * 1.5),
                                cos(dot(position, float2(-4.3, 10.1)) - _Time.y * 1.1));
            half3 waterNormal = normalize(WorldNormalVector(input, half3(ripple * _RippleStrength * pool, 1)));
            half3 view = normalize(_WorldSpaceCameraPos - input.worldPos);
            float3 reflected = RoomReflectionDirection(input.worldPos, reflect(-view, waterNormal));
            half mip = lerp(3.2, 0.4, pool);
            half3 room = DecodeHDR(UNITY_SAMPLE_TEXCUBE_LOD(_ReflectionCube, reflected, mip), _ReflectionCube_HDR);
            half grazing = 1 - saturate(dot(view, waterNormal));
            half fresnel = 0.12 + 0.88 * grazing * grazing * grazing * grazing * grazing;
            output.Emission = room * fresnel * (0.09 * damp + 0.91 * pool) * _ReflectionStrength;
        }
        ENDCG
    }

    Fallback "Standard"
}
