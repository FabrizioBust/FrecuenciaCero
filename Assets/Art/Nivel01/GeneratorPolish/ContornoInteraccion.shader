Shader "FrecuenciaCero/ContornoInteraccion2D"
{
    Properties
    {
        _MainTex("Silhouette",2D)="white"{}
        _OutlineColor("Outline color",Color)=(.94,.96,.97,.9)
        _ScreenPixelOutline("One screen pixel",Float)=0
        _ClipVertexCount("Native silhouette vertices",Float)=0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            float4 _UVRect;
            float4 _OutlineStep;
            half4 _OutlineColor;
            float _ScreenPixelOutline;
            float _ClipVertexCount;
            float4 _ClipVertices[8];
            struct Attributes { float3 positionOS:POSITION;float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0; };
            Varyings Vert(Attributes i){Varyings o;o.positionCS=TransformObjectToHClip(i.positionOS);o.uv=i.uv;return o;}
            half Alpha(float2 uv)
            {
                if(any(uv<_UVRect.xy)||any(uv>_UVRect.zw))return 0;
                if(_ClipVertexCount>2)
                {
                    bool positive=true,negative=true;
                    [unroll] for(int k=0;k<8;k++)
                    {
                        if(k<(int)_ClipVertexCount)
                        {
                            int n=(k+1)%(int)_ClipVertexCount;
                            float2 a=_ClipVertices[k].xy,b=_ClipVertices[n].xy;
                            float cross=(b.x-a.x)*(uv.y-a.y)-(b.y-a.y)*(uv.x-a.x);
                            positive=positive&&(cross>=-0.000001);negative=negative&&(cross<=0.000001);
                        }
                    }
                    if(!positive&&!negative)return 0;
                }
                half alpha=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).a;
                return _ScreenPixelOutline > .5 ? step(.4,alpha) : alpha;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 s=_OutlineStep.xy;half around=0;
                if(_ScreenPixelOutline > .5) s=abs(ddx(i.uv))+abs(ddy(i.uv));
                around=max(around,Alpha(i.uv+float2(s.x,0)));around=max(around,Alpha(i.uv-float2(s.x,0)));
                around=max(around,Alpha(i.uv+float2(0,s.y)));around=max(around,Alpha(i.uv-float2(0,s.y)));
                around=max(around,Alpha(i.uv+s));around=max(around,Alpha(i.uv-s));
                around=max(around,Alpha(i.uv+float2(s.x,-s.y)));around=max(around,Alpha(i.uv+float2(-s.x,s.y)));
                return half4(_OutlineColor.rgb,saturate(around-Alpha(i.uv))*_OutlineColor.a);
            }
            ENDHLSL
        }
    }
}
