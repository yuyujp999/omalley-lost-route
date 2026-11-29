Shader "UI/BordeArcade"
{
 Properties
 {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _GlowColor ("Luz", Color) = (1,0.48,0.06,1)
  _UVRect ("UV sprite", Vector) = (0,0,1,1)
  _Size ("Tamano UI", Vector) = (200,80,0,0)
  _Effect ("Ancho, radio, fase, hover", Vector) = (1.2,7,0,0)
  _RoundedOutline ("Contorno exterior redondeado", Float) = 0
  _StencilComp ("Stencil Comparison", Float) = 8
  _Stencil ("Stencil ID", Float) = 0
  _StencilOp ("Stencil Operation", Float) = 0
  _StencilWriteMask ("Stencil Write Mask", Float) = 255
  _StencilReadMask ("Stencil Read Mask", Float) = 255
  _ColorMask ("Color Mask", Float) = 15
  [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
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
   #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
   #include "UnityCG.cginc"
   #include "UnityUI.cginc"
   struct appdata { float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct v2f { float4 vertex:SV_POSITION; float4 color:COLOR; float2 p:TEXCOORD0; float4 local:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
   sampler2D _MainTex;
   float4 _UVRect, _Size, _Effect, _GlowColor, _ClipRect;
   float _RoundedOutline;
   v2f vert(appdata v)
   {
    v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float2 p=(v.uv-_UVRect.xy)/max(_UVRect.zw,float2(0.000001,0.000001));
    float2 expansion=(p*2-1)*(_Effect.y+2);
    v.vertex.xy+=expansion;
    o.p=p+expansion/max(_Size.xy,1);
    o.local=v.vertex; o.vertex=UnityObjectToClipPos(v.vertex); o.color=v.color;
    return o;
   }
   float alphaAt(float2 p)
   {
    float inside=step(0,p.x)*step(0,p.y)*step(p.x,1)*step(p.y,1);
    return tex2D(_MainTex,_UVRect.xy+saturate(p)*_UVRect.zw).a*inside;
   }
   fixed4 frag(v2f i):SV_Target
   {
    float edge, halo;
    // Solo estas tarjetas usan el contorno del marco, sin muestrear la ilustracion.
    if (_RoundedOutline > 0.5)
    {
     float2 halfSize=max(_Size.xy,1)*0.5;
     float radius=min(halfSize.x,halfSize.y)*0.18;
     float2 q=abs((i.p-0.5)*_Size.xy)-(halfSize-radius);
     float distance=length(max(q,0))+min(max(q.x,q.y),0)-radius;
     float outside=step(0,distance);
     edge=(1-smoothstep(max(0,_Effect.x-0.75),_Effect.x+0.75,distance))*outside;
     halo=pow(saturate(1-distance/max(_Effect.y,1)),2)*outside;
    }
    else
    {
     float a=alphaAt(i.p), nearMax=0, glow=0;
     // Los demas botones conservan el borde basado en la silueta de su sprite.
     [unroll] for(int n=0;n<16;n++)
     {
      float angle=n*6.28318530718/16;
      float2 dir=float2(cos(angle),sin(angle))/max(_Size.xy,1);
      nearMax=max(nearMax,alphaAt(i.p+dir*_Effect.x));
      glow+=alphaAt(i.p+dir*_Effect.y);
     }
     float exterior=1-step(0.01,a);
     edge=saturate(nearMax)*exterior;
     halo=saturate(glow/16)*exterior;
    }
    float2 pos=(i.p-0.5)*_Size.xy;
    float phase=atan2(pos.y,pos.x)/6.28318530718+0.5;
    float trail=frac(_Effect.z-phase);
    float spark=exp(-trail*32);
    float intensity=(0.35+spark*1.2)*saturate(_Effect.w);
    if (_RoundedOutline > 0.5) intensity=(0.75+spark*0.75)*saturate(_Effect.w);
    float opacity=saturate(edge*intensity+halo*0.25*saturate(_Effect.w))*_GlowColor.a*i.color.a;
    #ifdef UNITY_UI_CLIP_RECT
    opacity*=UnityGet2DClipping(i.local.xy,_ClipRect);
    #endif
    #ifdef UNITY_UI_ALPHACLIP
    clip(opacity-0.001);
    #endif
    float3 col=_GlowColor.rgb;
    return fixed4(col*i.color.rgb,opacity);
   }
   ENDCG
  }
 }
}
