// Water currents of Level 2. _Kind 0: soft body of moving water, 1: brush strokes, 2: bubbles and bits of weed.
Shader "PassingLight/Level02 Flow"
{
    Properties { _Kind ("Kind", Float) = 0  _Size ("Length, width, speed", Vector) = (15,4,3,0) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Kind; float4 _Size;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            Varyings vert(appdata_full v)
            {
                Varyings o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color; return o;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(41.3,289.1)))*43758.5453); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            half4 frag(Varyings i) : SV_Target
            {
                if (_Kind < .5)
                {
                    // uv.x runs with the flow in world units, uv.y across it from -1 to 1.
                    float u = i.uv.x, v = i.uv.y, t = _Time.y*_Size.z;
                    float2 q = float2(u, v*_Size.y*.5);
                    float bend = .28*sin(u*.7-t*.5)+.12*sin(u*1.9-t*.8);
                    float band = noise(float2(u*.30-t*.32,(q.y+bend*lerp(2.2,1,saturate(_Size.x/6)))*1.5))*.6+noise(float2(u*.62-t*.6,(q.y+bend)*3.6+7))*.4;
                    float edge = abs(v)+.34*(noise(float2(u*.55-t*.4,sign(v)*4))-.5);
                    float ends = smoothstep(0,min(2.2,_Size.x*.3),u)*smoothstep(_Size.x,_Size.x-min(3,_Size.x*.4),u);
                    float body = smoothstep(1.02,.35,edge)*ends;
                    float light = smoothstep(.50,.80,band);
                    float dark = smoothstep(.46,.24,band);
                    half3 rgb = lerp(half3(.30,.72,.74),half3(.80,1,.94),light);
                    rgb = lerp(rgb,half3(.05,.34,.42),dark*.8);
                    return half4(GammaToLinearSpace(rgb),body*(.07+.24*light+.13*dark)*lerp(.05,1,saturate((_Size.x-1)/5)))*i.color;
                }
                if (_Kind < 1.5)
                {
                    // A dry brush stroke: soft sides, a few bristles.
                    float v = i.uv.y*2-1;
                    float bristle = .72+.28*noise(float2(i.uv.x*2.2,v*3.1+5));
                    return half4(i.color.rgb,i.color.a*smoothstep(1,.45,abs(v))*bristle);
                }
                if (i.uv.x > 1.5)
                {
                    // Torn blade of seaweed.
                    float2 p = float2(i.uv.x-2,i.uv.y)*2-1;
                    float leaf = .34*(1-p.x*p.x)+.10*sin(p.x*4);
                    float a = smoothstep(.06,-.06,abs(p.y-.14*sin(p.x*2.4))-leaf);
                    return half4(i.color.rgb*(.8+.3*step(p.y,0)),a*i.color.a);
                }
                float2 p = i.uv*2-1;
                float r = length(p), aa = fwidth(r)*1.3;
                float disc = smoothstep(.92+aa,.92-aa,r);
                float rim = smoothstep(.52,.90,r);
                float shine = smoothstep(.26,.10,length(p-float2(-.36,.38)))+.5*smoothstep(.16,.05,length(p-float2(.34,-.40)));
                float a = disc*(.12+.58*rim*(.65+.35*p.y)+.85*shine);
                return half4(i.color.rgb,saturate(a)*i.color.a);
            }
            ENDCG
        }
    }
}
