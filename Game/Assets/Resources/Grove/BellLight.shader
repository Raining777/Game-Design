Shader "PassingLight/BellLight"
{
    // One hanging bell flower. It is a grey closed bud until the checkpoint is reached.
    Properties {
        _Petal ("Petal", Color) = (.84,.80,1,1)
        _Shade ("Shade", Color) = (.34,.29,.72,1)
        _Calyx ("Calyx", Color) = (.42,.58,.24,1)
        _Lit ("Lit", Float) = 0
        _Grain ("Grain", Float) = 0
        _Halo ("Halo", Color) = (0,0,0,0)
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Petal, _Shade, _Calyx, _Halo;
            float _Lit, _Grain;
            struct Output { float4 pos:SV_POSITION; float2 p:TEXCOORD0; };
            Output vert(appdata_base v) {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.p = v.texcoord.xy;
                return o;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(41.3,289.1)))*43758.5453); }
            float noise(float2 p) {
                float2 i = floor(p), f = frac(p);
                f = f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            // Half width of the bell at depth t. The mouth flares as the flower opens.
            float profile(float t) {
                float s = saturate(t);
                float closed = .60*pow(saturate(s*(1.03-s)*3.6),.62);
                float open = .56*pow(smoothstep(0,.62,s),.62)+.24*pow(s,6);
                return lerp(closed,open,_Lit);
            }
            fixed4 frag(Output i):SV_Target {
                float2 p = i.p;
                if (_Halo.a > 0) {
                    // Soft light around the flower, fading to nothing before the quad ends.
                    float d = saturate(1-dot(p,p));
                    float haze = d*d*(.35+.65*exp(-dot(p,p)*5))*_Halo.a*_Lit;
                    return fixed4(_Halo.rgb*haze,haze*.35);
                }
                p.x += (noise(p*4+_Grain)-.5)*.035;
                float t = (.92-p.y)/lerp(1.62,1.46,_Lit);
                float w = profile(t);
                float u = p.x/max(w,.02);
                float aa = max(fwidth(p.x),.006)*1.3;
                // Three petal tips along the lower edge.
                float lobes = 1.02-.17*_Lit*abs(sin(u*4.712));
                float body = smoothstep(aa,-aa,abs(p.x)-w)*smoothstep(-.004,.03,t)*smoothstep(lobes+.012,lobes-.012,t);
                // Petal folds, fine veins and a soft round form.
                float fold = abs(abs(u)-.36);
                float crease = exp(-fold*fold*260)*smoothstep(.16,.45,t);
                float petal = abs(u)<.36 ? u/.36 : (abs(u)-.68)/.32;
                float veins = pow(saturate(.5+.5*cos(petal*17+noise(p*5+_Grain)*1.6)),5)*smoothstep(.12,.5,t);
                float form = saturate(1.05-.62*u*u-.24*u);
                float brush = noise(float2(p.x*13,p.y*4)+_Grain*3)*.6+noise(p*24+_Grain)*.4;
                float tone = saturate(form*(.62+.38*t)+.20*(brush-.5)-.40*crease-.13*veins);
                fixed3 rgb = lerp(_Shade.rgb,_Petal.rgb,smoothstep(.12,.95,tone));
                // Asleep petals keep their shape but lose their colour.
                float grey = dot(rgb,float3(.3,.55,.15));
                rgb = lerp(lerp(grey.xxx,rgb,.55)*float3(.66,.72,.80),rgb,_Lit);
                float edge = saturate(1-(w-abs(p.x))/.07)+saturate(1-(lobes-t)/.045)*.7;
                rgb = lerp(rgb,_Shade.rgb*lerp(.42,.8,_Lit),saturate(edge)*.62);
                // Light shines through the thin petals from the lower middle.
                float2 q = (p-float2(0,-.36))*float2(1.25,1);
                float glow = exp(-dot(q,q)*2.6)*_Lit;
                rgb = lerp(rgb,fixed3(1,.86,.47),glow*.80*(1-.45*veins));
                rgb += fixed3(1,.95,.72)*exp(-dot(q,q)*9)*_Lit*.42;
                float cap = smoothstep(.21+.05*sin(u*9),.13+.05*sin(u*9),t);
                rgb = lerp(rgb,_Calyx.rgb*(.55+.6*form)*lerp(.62,1,_Lit),cap);
                // The lit stamen hangs just below the mouth.
                float2 s = p-float2(0,lerp(-.50,-.74,_Lit));
                float r = length(s);
                float pearl = smoothstep(.135+aa,.135-aa,r)*_Lit*(1-body);
                fixed3 bead = lerp(fixed3(1,.74,.30),fixed3(1,.97,.80),smoothstep(.15,.0,length(s-float2(-.03,.03))));
                float a = saturate(body+pearl);
                return fixed4(rgb*body+bead*pearl,a);
            }
            ENDCG
        }
    }
}
