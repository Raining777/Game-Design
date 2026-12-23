Shader "PassingLight/CanopyTint" {
 Properties {
  [PerRendererData] _MainTex ("Art", 2D) = "white" {}
  _Feather ("Feather",Float) = 0
  _Opaque ("Opaque back layer",Float) = 0
  _Reef ("Reef",Float) = 0
  _Silk ("Silk",Float) = 0
  _Wash ("Original colour",Range(0,1)) = 0
  _UseGround ("Terrain mask",Float) = 0
  _Ground ("Ground colour",2D) = "white" {}
  _Dark ("Shadow", Color) = (0,0,0,1)
  _Light ("Light", Color) = (1,1,1,1)
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct v2f { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; float2 world:TEXCOORD1; };
   sampler2D _MainTex, _Ground;
   float _UseGround, _Wash, _Reef;
   float _Feather, _Opaque, _Silk;
   fixed4 _Dark, _Light;
   v2f vert(appdata_full v) {
     v2f o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.color=v.color; o.world=mul(unity_ObjectToWorld,v.vertex).xy; return o;
   }
   fixed4 frag(v2f i):SV_Target {
     if (_Reef > .5) {
       i.uv+=float2(.0011*sin(i.world.y*2.2+_Time.y*1.4),.0016*cos(i.world.x*1.1+_Time.y));
     }
     fixed4 t=tex2D(_MainTex,i.uv);
     if (_UseGround > .5) {
       // Original terrain only supplies the cutout. Match texture phase across all six pieces.
       float2 uv = i.world * .135;
       float3 grass = tex2D(_Ground,uv).rgb;
       float grain = dot(LinearToGammaSpace(grass),float3(.3,.55,.15));
       float rim = 1 - tex2D(_MainTex,i.uv+float2(0,.028)).a;
       float rim2 = 1 - tex2D(_MainTex,i.uv+float2(0,.008)).a;
       float light = saturate(.035 + smoothstep(.16,.62,grain)*.58 + .27*rim + .25*rim2);
       return fixed4(lerp(_Dark.rgb,_Light.rgb,light), t.a)*i.color;
     }
     if (_Wash > 0) {
       // Keep the foreground more legible than the distant brushwork and coral.
       float2 dx = ddx(i.uv)*1.35, dy = ddy(i.uv)*1.35;
       float3 paint = (t.rgb*4 + tex2D(_MainTex,i.uv+dx).rgb + tex2D(_MainTex,i.uv-dx).rgb
                         + tex2D(_MainTex,i.uv+dy).rgb + tex2D(_MainTex,i.uv-dy).rgb)*.125;
       float value = dot(LinearToGammaSpace(paint),float3(.25,.58,.17));
       float3 toned = lerp(_Dark.rgb,_Light.rgb,smoothstep(.02,.86,value));
       float3 water=lerp(toned,paint,_Wash);
       if (_Reef > .5) {
         float q=i.world.x*.77-i.world.y*.32+.21*sin(_Time.y*.8+i.world.y*.12);
         float ray=pow(saturate(.5+.5*sin(q+.22*sin(3*q+_Time.y*.7))),7);
         water+=float3(.018,.064,.077)*ray*(.55+.45*sin(1.8*q+_Time.y*.36))*smoothstep(.08,.85,i.uv.y);
       }
       return fixed4(water,1)*i.color;
     }
     if (_Silk > .5) {
       // A fine specular core and soft rims along the short axis of a strand.
       float2 rate = fwidth(i.uv);
       float d = abs((rate.x > rate.y ? i.uv.x : i.uv.y) - .5) * 2;
       float along=rate.x>rate.y?i.uv.y:i.uv.x;
       float fragile = step(1.5, _Silk);
       float glint=pow(saturate(.5+.5*sin(along*13-_Time.y*2.2+i.world.y*.6)),12);
       d+=.055*sin(along*35+i.world.x+_Time.y);
       // Solid web colliders are 0.18 wide, fragile ones 0.12. Match the visible widths.
       d *= lerp(1.5, 1, fragile);
       float rim = 1 - smoothstep(.44,.94,d);
       float shine = 1 - smoothstep(.05,.46,d);
       float3 thread = float3(.94,.98,1);
       float pulse = .5 + .5 * sin(_Time.y * 2.3 + i.world.y * .7 + i.world.x * .35);
       float glow = fragile * (.04 + .18 * pulse) * (1 - smoothstep(.06,.48,abs(along-.5)));
       return fixed4(thread*(.79+.19*shine+.08*glint+glow), i.color.a*(.14+.86*rim)*(.74+glow));
     }
     t.a = lerp(t.a,1,_Opaque);
     t.a *= lerp(1,1-smoothstep(.05,.5,length(i.uv-.5)),_Feather);
     float l=dot(LinearToGammaSpace(t.rgb),float3(.28,.60,.12));
     return fixed4(lerp(_Dark.rgb,_Light.rgb,smoothstep(.035,.78,l)),t.a)*i.color;
   }
   ENDCG
  }
 }
}
