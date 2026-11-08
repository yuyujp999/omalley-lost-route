Shader "Omalley/MainMenu/HundimientoArcade"
{
 Properties
 {
  _DeformationStrength ("Deformacion de superficie", Range(0,1)) = 1
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _BevelColor ("Bisel", Color) = (0.22,0.11,0.055,1)
  _InnerShadowStrength ("Sombra interior al presionar", Range(0,1)) = 0.85
  _Relief ("Presion, ancho, hover, flash", Vector) = (0,5,0,0)
  _UVRect ("UV sprite", Vector) = (0,0,1,1)
  _Size ("Tamano UI", Vector) = (200,80,0,0)
  _Effect ("Ancho, radio, fase, hover", Vector) = (1.2,7,0,0)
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
   float4 _UVRect, _Size, _Effect, _BevelColor, _Relief, _ClipRect;
   float _InnerShadowStrength, _DeformationStrength;
   v2f vert(appdata v)
   {
    v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float2 p=(v.uv-_UVRect.xy)/max(_UVRect.zw,float2(0.000001,0.000001));
    o.p=p;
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
    float2 p=i.p;
    float a=alphaAt(p);
    // Deformacion centrada y sombra de contacto temporal; reposo/hover sin tinte.
    // La deformacion se anula cerca del contorno para mantenerlo fijo.
    float inner=1;
    float2 pixel=1/max(_Size.xy,1);
    [unroll] for(int n=0;n<8;n++)
    {
     float angle=n*6.28318530718/8;
     inner=min(inner,alphaAt(p+float2(cos(angle),sin(angle))*pixel*max(2,_Relief.y*2)));
    }
    float2 centered=p-0.5;
    float pin=pow(saturate(1-max(abs(centered.x),abs(centered.y))*2),2)*saturate(inner);
    float2 sampleP=p+centered*(0.06*saturate(_Relief.x)*pin*_DeformationStrength);
    fixed4 tex=tex2D(_MainTex,_UVRect.xy+saturate(sampleP)*_UVRect.zw);
    // Pared interior localizada: nunca aplicar un filtro sobre toda la cara.
    float width=max(1,_Relief.y);
    float2 ray=float2(0.35,1)*pixel;
    float contact=0;
    [unroll] for(int k=1;k<=4;k++)
    {
        float depth=width*(0.5+k*0.5);
        contact=max(contact,(a-alphaAt(p+ray*depth))*(1-k*0.16));
    }
    // Reservar el labio exterior para que la base conserve su relieve y color.
    float rim=1;
    [unroll] for(int m=0;m<8;m++)
    {
        float angle=m*6.28318530718/8;
        rim=min(rim,alphaAt(p+float2(cos(angle),sin(angle))*pixel*max(1,width*0.3)));
    }
    float shadow=saturate(contact)*saturate(rim)*saturate(_Relief.x)*_InnerShadowStrength;
    float3 col=tex.rgb*(1-shadow);
    float opacity=a*i.color.a;
    #ifdef UNITY_UI_CLIP_RECT
    opacity*=UnityGet2DClipping(i.local.xy,_ClipRect);
    #endif
    #ifdef UNITY_UI_ALPHACLIP
    clip(opacity-0.001);
    #endif
    return fixed4(col*i.color.rgb,opacity);
   }
   ENDCG
  }
 }
}
