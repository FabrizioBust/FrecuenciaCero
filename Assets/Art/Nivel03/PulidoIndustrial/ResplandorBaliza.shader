Shader "FrecuenciaCero/ResplandorBaliza"
{
    Properties { _MainTex("Sprite",2D)="white"{} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha One
        ZWrite Off Cull Off
        Pass
        {
            Tags {"LightMode"="Universal2D"}
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A {float3 vertex:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            struct V {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            V Vert(A i){V o;o.vertex=TransformObjectToHClip(i.vertex);o.uv=i.uv;o.color=i.color;return o;}
            half4 Frag(V i):SV_Target {float r=length((i.uv-.5)*2);return half4(i.color.rgb,i.color.a*pow(saturate(1-r),2.5));}
            ENDHLSL
        }
    }
}
