Shader "GraphNode/UI/Sewing"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _UseCircle ("Circular reveal", Float) = 0
        _RevealRadius ("Radius in world units", Float) = 10000
        _RevealCenter ("Circle center", Vector) = (0,0,0,0)
        _UseSheen ("Sheen", Float) = 0
        _SheenProgress ("Sheen progress", Float) = 0
        _LayoutScale ("World units per layout point", Float) = 1
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct appdata { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; float2 local:TEXCOORD2; UNITY_VERTEX_OUTPUT_STEREO };
            sampler2D _MainTex;
            float4 _Color, _TextureSampleAdd, _ClipRect, _RevealCenter;
            float _UseCircle, _RevealRadius, _UseSheen, _SheenProgress, _LayoutScale;
            v2f vert(appdata v)
            {
                v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex=UnityObjectToClipPos(v.vertex); o.color=v.color*_Color; o.uv=v.uv;
                o.world=mul(unity_ObjectToWorld,v.vertex).xy; o.local=v.vertex.xy; return o;
            }
            float4 frag(v2f i):SV_Target
            {
                float4 c=(tex2D(_MainTex,i.uv)+_TextureSampleAdd)*i.color;
                if (_UseCircle > .5)
                {
                    float distanceToCenter=length(i.world-_RevealCenter.xy);
                    c.a*=saturate((_RevealRadius-distanceToCenter)/max(fwidth(distanceToCenter),.0001)+.5);
                }
                if (_UseSheen > .5)
                {
                    float t=saturate(_SheenProgress);
                    float u=t<.5?2*t*t:1-pow(-2*t+2,2)/2;
                    float2 p=(i.world-_RevealCenter.xy)/max(_LayoutScale,.0001);
                    float x=p.x-(lerp(40,350,u)-195);
                    float cross=.9004471*x-.4349655*p.y;
                    c.rgb=1; c.a*=saturate(1-abs(cross)/34)*.6*sin(t*UNITY_PI);
                }
                #ifdef UNITY_UI_CLIP_RECT
                c.a*=UnityGet2DClipping(i.local,_ClipRect);
                #endif
                return c;
            }
            ENDCG
        }
    }
}
