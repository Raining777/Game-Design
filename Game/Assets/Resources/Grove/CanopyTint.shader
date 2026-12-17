Shader "PassingLight/CanopyTint" {
 Properties {
  [PerRendererData] _MainTex ("Art", 2D) = "white" {}
  _Feather ("Feather",Float) = 0
  _Dark ("Shadow", Color) = (0,0,0,1)
  _Light ("Light", Color) = (1,1,1,1)
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct v2f { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
   sampler2D _MainTex;
   float _Feather;
   fixed4 _Dark, _Light;
   v2f vert(appdata_full v) {
     v2f o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.color=v.color; return o;
   }
   fixed4 frag(v2f i):SV_Target {
     fixed4 t=tex2D(_MainTex,i.uv);
     t.a *= lerp(1,1-smoothstep(.05,.5,length(i.uv-.5)),_Feather);
     float l=dot(LinearToGammaSpace(t.rgb),float3(.28,.60,.12));
     return fixed4(lerp(_Dark.rgb,_Light.rgb,smoothstep(.035,.78,l)),t.a)*i.color;
   }
   ENDCG
  }
 }
}
