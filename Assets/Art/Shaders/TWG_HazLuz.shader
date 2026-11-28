// Haz de sol: aditivo, con polvo que se mueve y fundido contra la geometría y la cámara.
Shader "TWG/HazLuz"
{
    Properties
    {
        [HDR]_Color("Color",Color)=(1,0.8,0.5,1)
        _Fuerza("Fuerza",Range(0,3))=0.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        Pass
        {
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float _Fuerza;
            CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;float3 n:TEXCOORD2;};
            float h(float3 p){return frac(sin(dot(p,float3(12.9,78.2,37.7)))*43758.5);}
            float ns(float3 p)
            {
                float3 i=floor(p),f=frac(p);f=f*f*(3-2*f);
                return lerp(lerp(lerp(h(i),h(i+float3(1,0,0)),f.x),lerp(h(i+float3(0,1,0)),h(i+float3(1,1,0)),f.x),f.y),
                            lerp(lerp(h(i+float3(0,0,1)),h(i+float3(1,0,1)),f.x),lerp(h(i+float3(0,1,1)),h(i+float3(1,1,1)),f.x),f.y),f.z);
            }
            V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.uv=i.uv;o.n=TransformObjectToWorldNormal(i.n);return o;}
            half4 frag(V i):SV_Target
            {
                float lado=pow(saturate(sin(i.uv.x*3.14159)),1.6);
                float largo=smoothstep(0,0.12,i.uv.y)*smoothstep(1.0,0.35,i.uv.y);
                float polvo=0.55+0.75*ns(i.w*float3(0.9,0.5,0.9)+float3(_Time.y*0.12,_Time.y*0.05,0));
                float3 vd=normalize(GetCameraPositionWS()-i.w);
                float cara=smoothstep(0.05,0.5,abs(dot(normalize(i.n),vd)));
                float dz=LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.p)),_ZBufferParams)-i.p.w;
                float k=lado*largo*polvo*cara*saturate(dz*0.8)*saturate((i.p.w-0.6)*0.5);
                return half4(_Color.rgb*_Fuerza*k*0.35,0);
            }
            ENDHLSL
        }
    }
}
