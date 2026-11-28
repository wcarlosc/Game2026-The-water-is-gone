// Lámina de agua que corre: espuma, destellos al sol y borde suave contra el suelo.
Shader "TWG/Agua"
{
    Properties
    {
        _Color ("Agua", Color) = (0.16,0.62,0.68,0.62)
        _Claro ("Agua clara", Color) = (0.55,0.95,0.97,0.88)
        [HDR] _Destello ("Destello", Color) = (2.2,2.4,2.2,1)
        _Flujo ("Flujo (m/s)", Float) = 2
        _Caudal ("Caudal", Range(0,1)) = 1
        _Escala ("Escala", Float) = 1.4
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color,_Claro,_Destello; float _Flujo,_Caudal,_Escala;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float3 w:TEXCOORD0; float2 uv:TEXCOORD1; float f:TEXCOORD2; float3 n:TEXCOORD3; };
            float2 h2(float2 p){ p=float2(dot(p,float2(127.1,311.7)),dot(p,float2(269.5,183.3))); return frac(sin(p)*43758.5453); }
            float vor(float2 p)
            {
                float2 g=floor(p),f=frac(p); float d=8;
                for(int y=-1;y<=1;y++) for(int x=-1;x<=1;x++)
                { float2 o=float2(x,y); float2 r=o+0.5+0.45*sin(_Time.y*1.3+6.28*h2(g+o))-f; d=min(d,dot(r,r)); }
                return sqrt(d);
            }
            V vert(A i)
            {
                V o; float3 w=TransformObjectToWorld(i.p.xyz);
                w.y += (sin(i.uv.y*2.1+_Time.y*_Flujo*2.0)+sin(i.uv.x*9.0+_Time.y*2.3))*0.012*_Caudal;
                o.w=w; o.p=TransformWorldToHClip(w); o.uv=i.uv; o.f=ComputeFogFactor(o.p.z); o.n=TransformObjectToWorldNormal(i.n); return o;
            }
            half4 frag(V i):SV_Target
            {
                // uv.x 0..1 a lo ancho, uv.y en metros a lo largo (el agua baja hacia -y)
                float2 q=float2(i.uv.x*5.0, i.uv.y+_Time.y*_Flujo)*_Escala;
                q.x+=sin(q.y*0.8)*0.25;
                float v1=vor(q*float2(1,0.55)); float v2=vor(q*float2(2.1,1.1)+7.3);
                float espuma=smoothstep(0.55,0.95,v1)*0.6+smoothstep(0.72,0.95,v2)*0.5;
                float orilla=min(i.uv.x,1-i.uv.x);
                float ancho=lerp(0.5,0.0,saturate(_Caudal));
                float recorte=smoothstep(ancho-0.02, ancho+0.10, orilla+(v1-0.5)*0.10);
                float espOrilla=(1-smoothstep(ancho+0.04,ancho+0.16,orilla+(v2-0.5)*0.12));
                Light l=GetMainLight(TransformWorldToShadowCoord(i.w));
                float3 n=normalize(i.n+float3((v1-0.5)*0.55,0,(v2-0.5)*0.55));
                float3 vd=GetWorldSpaceNormalizeViewDir(i.w);
                float sp=pow(saturate(dot(n,normalize(l.direction+vd))),140)*l.shadowAttenuation;
                float dest=pow(saturate(v2),9)*l.shadowAttenuation*0.35;
                float fres=pow(1-saturate(dot(n,vd)),3);
                float3 amb=SampleSH(n);
                float3 luz=amb+l.color*l.shadowAttenuation*(0.35+0.65*saturate(dot(n,l.direction)));
                float3 c=lerp(_Color.rgb,_Claro.rgb,saturate(espuma+espOrilla*0.6))*luz;
                c=lerp(c,amb*1.15+0.05,fres*0.45);
                c+=_Destello.rgb*l.color*(sp+dest);
                float2 suv=GetNormalizedScreenSpaceUV(i.p);
                float dz=LinearEyeDepth(SampleSceneDepth(suv),_ZBufferParams)-i.p.w;
                float a=lerp(_Color.a,_Claro.a,saturate(espuma+espOrilla))*recorte*saturate(dz*18)*saturate(_Caudal*4);
                a=saturate(a+sp*recorte);
                c=MixFog(c,i.f);
                return half4(c,a);
            }
            ENDHLSL
        }
    }
}
