// Arco iris tenue sobre el rocío.
Shader "TWG/Arcoiris"
{
    Properties { _Fuerza("Fuerza",Range(0,1))=0.3 }
    SubShader
    {
        Tags{"RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+15"}
        Pass
        {
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Fuerza;
            CBUFFER_END
            struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
            V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target
            {
                float2 q=float2(i.uv.x*2-1,i.uv.y); float r=length(q);
                float t=(1-saturate((r-0.72)/0.22))*0.83;
                float3 c=saturate(float3(abs(t*6-3)-1,2-abs(t*6-2),2-abs(t*6-4)));
                float m=smoothstep(0.70,0.76,r)*(1-smoothstep(0.90,0.96,r))*smoothstep(0.0,0.35,i.uv.y);
                return half4(c*m*_Fuerza,0);
            }
            ENDHLSL
        }
    }
}
