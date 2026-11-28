// Montañas lejanas: color de vértice, luz facetada y bruma por altura (sin niebla de escena).
Shader "TWG/Lejano"
{
    Properties
    {
        _Bruma("Bruma",Color)=(0.80,0.84,0.92,1)
        _AltoBruma("Altura bruma",Float)=30
        _Fuerza("Bruma global",Range(0,1))=0.30
    }
    SubShader
    {
        Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
        Pass
        {
            Tags{"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Bruma; float _AltoBruma,_Fuerza;
            CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
            struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;};
            V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.c=i.c;return o;}
            half4 frag(V i):SV_Target
            {
                Light l=GetMainLight(); float3 n=normalize(i.n);
                float3 c=i.c.rgb*(SampleSH(n)*0.8+l.color*saturate(dot(n,l.direction))*0.75+0.12);
                float b=saturate(_Fuerza+exp(-max(0,i.w.y)/_AltoBruma)*0.75);
                return half4(lerp(c,_Bruma.rgb,b),1);
            }
            ENDHLSL
        }
    }
}
