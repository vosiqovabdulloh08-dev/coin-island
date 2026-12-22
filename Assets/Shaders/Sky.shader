// Небо: градиент и мультяшные облака.
Shader "Ostrov/Sky"
{
    Properties { _Top("Top", Color) = (.16,.50,.86,1) _Horizon("Horizon", Color) = (.99,.87,.68,1) _Cloud("Cloud", Color) = (1,.98,.94,1) }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Top, _Horizon, _Cloud;
            CBUFFER_END
            struct V { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.pos = TransformObjectToHClip(p.xyz); o.dir = p.xyz; return o; }
            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.dir); float up = saturate(d.y);
                float3 c = lerp(_Horizon.rgb, _Top.rgb, pow(up, .42));
                float2 p = d.xz / (up + .22) * 1.5 + _Time.y * .008;
                float n = noise(p) * .55 + noise(p * 2.3) * .3 + noise(p * 5) * .15;
                c = lerp(c, _Cloud.rgb, smoothstep(.52, .62, n) * smoothstep(.02, .18, up) * .9);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
