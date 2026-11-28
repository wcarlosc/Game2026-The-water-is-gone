// Cielo de altura: degradado, halo del sol y nubes pintadas que derivan despacio.
Shader "TWG/CieloAndino"
{
    Properties
    {
        _Cenit("Cenit",Color)=(0.20,0.42,0.80,1)
        _Medio("Medio",Color)=(0.50,0.70,0.94,1)
        _Horizonte("Horizonte",Color)=(0.98,0.86,0.72,1)
        _Suelo("Suelo",Color)=(0.50,0.45,0.42,1)
        [HDR]_Sol("Sol",Color)=(1.6,1.25,0.85,1)
        _TamSol("Tamano sol",Range(0.9,1))=0.9985
        _NubeLuz("Nube luz",Color)=(1,0.95,0.88,1)
        _NubeSombra("Nube sombra",Color)=(0.66,0.70,0.84,1)
        _Nubes("Cantidad nubes",Range(0,1))=0.42
    }
    SubShader
    {
        Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Cenit,_Medio,_Horizonte,_Suelo,_Sol,_NubeLuz,_NubeSombra; float _TamSol,_Nubes;
            CBUFFER_END
            struct A{float4 p:POSITION;};
            struct V{float4 p:SV_POSITION;float3 d:TEXCOORD0;};
            float h(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
            float ns(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(h(i),h(i+float2(1,0)),f.x),lerp(h(i+float2(0,1)),h(i+1),f.x),f.y);}
            float fbm(float2 p){float v=0,a=.5;for(int k=0;k<5;k++){v+=a*ns(p);p=p*2.03+17.1;a*=.5;}return v;}
            V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.d=i.p.xyz;return o;}
            half4 frag(V i):SV_Target
            {
                float3 d=normalize(i.d); float3 s=normalize(_MainLightPosition.xyz);
                float y=saturate(d.y);
                float3 c=lerp(_Horizonte.rgb,_Medio.rgb,smoothstep(0.0,0.22,y));
                c=lerp(c,_Cenit.rgb,smoothstep(0.18,0.75,y));
                float sd=saturate(dot(d,s));
                c+=_Sol.rgb*(pow(sd,6)*0.16+pow(sd,40)*0.35);
                float2 q=d.xz/(max(d.y,0)+0.22)*1.25+_Time.y*float2(0.006,0.002);
                float n=fbm(q); float n2=fbm(q+s.xz*0.12);
                float cub=smoothstep(1.0-_Nubes*0.72-0.18,1.0-_Nubes*0.72+0.10,n)*smoothstep(0.02,0.16,d.y);
                float luz=saturate((n-n2)*3.0+0.55);
                float3 nc=lerp(_NubeSombra.rgb,_NubeLuz.rgb,luz)+_Sol.rgb*pow(sd,10)*0.35;
                c=lerp(c,nc,cub*0.9);
                c+=_Sol.rgb*smoothstep(_TamSol,_TamSol+0.0008,sd)*3*(1-cub*0.7);
                c=lerp(c,_Suelo.rgb,smoothstep(0.0,-0.12,d.y));
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
