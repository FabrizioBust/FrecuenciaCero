Shader "FrecuenciaCero/VentanasFunicular"
{
    Properties
    {
        _FarTex("Pared rocosa distante",2D)="black"{}
        _TreeTex("Soportes, tuberías y roca de la mina",2D)="black"{}
        _RockTex("Rocas",2D)="black"{}
        _TreeRect("Región de la galería",Vector)=(0,.35,1,.6)
        _RockRect("Rock atlas region",Vector)=(0,0,1,1)
        _Travel("Travel",Float)=0
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderPipeline"="UniversalPipeline"}
        ZWrite Off Cull Off
        Pass
        {
            Tags {"LightMode"="Universal2D"}
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_FarTex);SAMPLER(sampler_FarTex);
            TEXTURE2D(_TreeTex);SAMPLER(sampler_TreeTex);
            TEXTURE2D(_RockTex);SAMPLER(sampler_RockTex);
            float4 _TreeRect,_RockRect;float _Travel;
            struct A {float3 vertex:POSITION;float2 uv:TEXCOORD0;};
            struct V {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
            V Vert(A i){V o;o.vertex=TransformObjectToHClip(i.vertex);o.uv=i.uv;return o;}
            half4 Frag(V i):SV_Target
            {
                // All samples come from the existing mine, never from the vegetation atlas.
                float2 farUV=float2(frac(i.uv.x*.24+_Travel*.006),lerp(.42,.92,i.uv.y));
                half3 farRock=SAMPLE_TEXTURE2D(_FarTex,sampler_FarTex,farUV).rgb*half3(.18,.22,.29);
                float2 galleryUV=float2(frac(i.uv.x*.65+_Travel*.035),i.uv.y);
                half3 gallery=SAMPLE_TEXTURE2D(_TreeTex,sampler_TreeTex,_TreeRect.xy+galleryUV*_TreeRect.zw).rgb;
                float cavity=.18+.12*sin(galleryUV.x*21);
                half3 color=lerp(gallery*half3(.48,.51,.58),farRock,cavity);
                float2 nearUV=float2(frac(i.uv.x*.8+_Travel*.11),i.uv.y);
                half3 rock=SAMPLE_TEXTURE2D(_RockTex,sampler_RockTex,_RockRect.xy+nearUV*_RockRect.zw).rgb;
                float ridge=.08+.055*sin(nearUV.x*19)+.025*sin(nearUV.x*43);
                float rockMask=1-smoothstep(ridge,ridge+.025,min(i.uv.y,1-i.uv.y));
                color=lerp(color,rock*half3(.31,.34,.4),rockMask);
                float lamp=saturate(1-abs(galleryUV.x-.48)/.012)*saturate(1-abs(i.uv.y-.79)/.055);
                float dust=step(.995,frac(sin(dot(floor(nearUV*float2(180,48)),float2(12.9898,78.233)))*43758.5453));
                return half4(color+lamp*half3(.15,.075,.025)+dust*.025,1);
            }
            ENDHLSL
        }
    }
}
