// Вода: цвет зависит от глубины, у берега белая пена.
Shader "Ostrov/Water"
{
    Properties
    {
        _Shallow("Shallow", Color) = (.25,.86,.80,.60)
        _Deep("Deep", Color) = (.03,.45,.68,.97)
        _Foam("Foam", Color) = (1,1,.96,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Shallow, _Deep, _Foam;
            CBUFFER_END
            struct V { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float fog : TEXCOORD1; };
            V vert(float4 p : POSITION)
            {
                V o; o.world = TransformObjectToWorld(p.xyz); o.pos = TransformWorldToHClip(o.world); o.fog = ComputeFogFactor(o.pos.z); return o;
            }
            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }
            float waves(float2 p) { return noise(p * .9 + _Time.y * .5) + .5 * noise(p * 2.1 - _Time.y * .7); }
            half4 frag(V i) : SV_Target
            {
                float3 bottom = ComputeWorldSpacePosition(i.pos.xy / _ScaledScreenParams.xy, SampleSceneDepth(i.pos.xy / _ScaledScreenParams.xy), UNITY_MATRIX_I_VP);
                float depth = max(0, i.world.y - bottom.y);
                float2 p = i.world.xz; float e = .08;
                depth = lerp(depth, 12, smoothstep(21, 29, max(abs(p.x), abs(p.y))));   // прячем квадратный край дна
                float h = waves(p);
                float3 n = normalize(float3((h - waves(p + float2(e,0))) * .5, 1, (h - waves(p + float2(0,e))) * .5));
                float3 view = normalize(_WorldSpaceCameraPos - i.world);
                Light sun = GetMainLight();
                half4 c = lerp(_Shallow, _Deep, saturate(1 - exp(-depth * 1.1)));
                float fresnel = pow(1 - saturate(dot(n, view)), 4);
                c.rgb = lerp(c.rgb, unity_FogColor.rgb, fresnel * .30);
                c.rgb += sun.color * pow(saturate(dot(n, normalize(view + sun.direction))), 220) * 1.2;
                // две линии пены, которые набегают на берег
                float edge = depth + (noise(p * 2.4 + _Time.y * .3) - .5) * .22;
                float line1 = 1 - smoothstep(.05, .10, edge);
                float line2 = smoothstep(.0, .03, edge - .30 - .10 * sin(_Time.y * 1.1)) * (1 - smoothstep(.04, .08, edge - .30 - .10 * sin(_Time.y * 1.1)));
                c = lerp(c, _Foam, saturate(line1 + line2 * .7));
                c.rgb = MixFog(c.rgb, i.fog);
                return c;
            }
            ENDHLSL
        }
    }
}
