Shader "FrecuenciaCero/VentanasFunicular"
{
    Properties
    {
        _FarTex("Pared rocosa distante",2D)="black"{}
        _TreeTex("Galería subterránea",2D)="black"{}
        _RockTex("Rocas",2D)="black"{}
        _TreeRect("Tree atlas region",Vector)=(0,0,1,1)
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
                float2 farUV=float2(frac(i.uv.x*.12+_Travel*.003),lerp(.44,.97,i.uv.y));
                half3 color=SAMPLE_TEXTURE2D(_FarTex,sampler_FarTex,farUV).rgb*.3;
                float2 treeUV=float2(frac(i.uv.x*.55+_Travel*.04),lerp(.12,.98,i.uv.y));
                half4 tree=SAMPLE_TEXTURE2D(_TreeTex,sampler_TreeTex,_TreeRect.xy+treeUV*_TreeRect.zw);
                color=lerp(color,tree.rgb*half3(.22,.26,.32),tree.a*.65);
                float2 rockUV=float2(frac(i.uv.x*.24+_Travel*.12)*1.65-.3,lerp(.3,.96,i.uv.y));
                half4 rock=SAMPLE_TEXTURE2D(_RockTex,sampler_RockTex,_RockRect.xy+saturate(rockUV)*_RockRect.zw);
                float rockMask=step(0,rockUV.x)*step(rockUV.x,1);
                color=lerp(color,rock.rgb*half3(.22,.25,.3),rock.a*rockMask*.8);
                float reflection=saturate(1-abs(frac(i.uv.x*.3)-.22-i.uv.y*.08)/.012)*.025;
                return half4(color+reflection,1);
            }
            ENDHLSL
        }
    }
}
