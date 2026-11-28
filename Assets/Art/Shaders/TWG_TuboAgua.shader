// Tubería que se llena: gris seca por delante del frente, cian con franjas móviles por detrás.
Shader "TWG/TuboAgua"
{
    Properties
    {
        _Seco ("Color seco", Color) = (0.45,0.48,0.50,1)
        _Mojado ("Color con agua", Color) = (0.12,0.62,0.66,1)
        [HDR] _Brillo ("Brillo franjas", Color) = (0.25,1.6,1.7,1)
        _Progreso ("Progreso", Range(0,1)) = 0
        _Largo ("Largo (m)", Float) = 10
        _Vel ("Velocidad franjas", Float) = 1.6
        _Resalte ("Resalte del pulso", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Seco, _Mojado, _Brillo; float _Progreso, _Largo, _Vel, _Resalte;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; float f:TEXCOORD3; };
            V vert(A i){ V o; o.w=TransformObjectToWorld(i.p.xyz); o.p=TransformWorldToHClip(o.w); o.n=TransformObjectToWorldNormal(i.n); o.uv=i.uv; o.f=ComputeFogFactor(o.p.z); return o; }
            half4 frag(V i):SV_Target
            {
                float m = i.uv.x*_Largo;
                float lleno = step(i.uv.x, _Progreso) * step(0.0005,_Progreso);
                float franja = smoothstep(0.55,0.95, sin(m*5.0 - _Time.y*_Vel*6.283)*0.5+0.5);
                float borde = lleno * smoothstep(0.35,0.0,(_Progreso-i.uv.x)*_Largo) * step(_Progreso,0.999);
                SurfaceData s=(SurfaceData)0;
                s.albedo = lerp(_Seco.rgb,_Mojado.rgb,lleno);
                s.metallic=0.1; s.smoothness=lerp(0.25,0.7,lleno); s.occlusion=1; s.alpha=1;
                float puls = 0.5+0.5*sin(_Time.y*5.0);
                s.emission = _Brillo.rgb*(franja*0.45*lleno + borde*2.0) + _Resalte*(1-lleno)*float3(0.9,0.5,0.1)*puls;
                InputData d=(InputData)0;
                d.positionWS=i.w; d.normalWS=normalize(i.n); d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.w);
                d.shadowCoord=TransformWorldToShadowCoord(i.w); d.bakedGI=SampleSH(d.normalWS);
                d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p); d.shadowMask=half4(1,1,1,1);
                half4 c=UniversalFragmentPBR(d,s);
                c.rgb=MixFog(c.rgb,i.f);
                return c;
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
