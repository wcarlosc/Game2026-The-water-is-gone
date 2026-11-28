// Partícula suave sin textura. Destino 10 = normal, 1 = suma de luz.
Shader "TWG/Particula"
{
    Properties
    {
        [HDR]_Color("Color",Color)=(1,1,1,1)
        _Duro("Dureza",Range(0,1))=0.4
        [Enum(UnityEngine.Rendering.BlendMode)]_Dst("Destino",Float)=10
        _Iluminada("Iluminada",Range(0,1))=0
    }
    SubShader
    {
        Tags{"RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "PreviewType"="Plane"}
        Pass
        {
            Blend SrcAlpha [_Dst]
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float _Duro,_Dst,_Iluminada;
            CBUFFER_END
            struct A{float4 p:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
            struct V{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
            V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.c=i.c*_Color;o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target
            {
                float r=length(i.uv-0.5)*2;
                float a=1-smoothstep(_Duro*0.95,1,r);
                float dz=LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.p)),_ZBufferParams)-i.p.w;
                float3 c=i.c.rgb*lerp(float3(1,1,1),SampleSH(float3(0,1,0))+GetMainLight().color*0.55,_Iluminada);
                return half4(c,i.c.a*a*saturate(dz*3));
            }
            ENDHLSL
        }
    }
}
