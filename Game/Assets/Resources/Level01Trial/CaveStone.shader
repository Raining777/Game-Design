// Mossy cave rock drawn around a collider box. World-space, so neighbouring blocks share one texture.
Shader "PassingLight/Level01 Cave Stone"
{
    Properties
    {
        _Rock ("Rock", 2D) = "gray" {}
        _Moss ("Moss", 2D) = "gray" {}
        _Box ("Centre, half size", Vector) = (0,0,1,1)
        _Kind ("0 ledge, 1 block, 2 wall or fill", Float) = 0
    }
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
            sampler2D _Rock, _Moss;
            float4 _Box;
            float _Kind;
            struct Varyings { float4 pos : SV_POSITION; float2 p : TEXCOORD0; };
            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(vertex);
                o.p = mul(unity_ObjectToWorld, vertex).xy;
                return o;
            }
            float2 hash(float2 p) { return frac(sin(float2(dot(p,float2(127.1,311.7)),dot(p,float2(269.5,183.3))))*43758.5453); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f*f*(3-2*f);
                return lerp(lerp(hash(i).x,hash(i+float2(1,0)).x,f.x),lerp(hash(i+float2(0,1)).x,hash(i+1).x,f.x),f.y);
            }
            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.p;
                float x = p.x, hx = _Box.z, tall = _Box.w*2;
                bool ledge = _Kind < .5, bare = _Kind > 1.5;
                float top = _Box.y+_Box.w+(bare ? .02 : .045+.03*sin(1.9*x)+.018*sin(5.3*x+1));
                float drop = top-p.y;
                // Rough sides. A free ledge tapers into a ragged underside.
                float side = hx+(bare ? .10 : .05)+.05*sin(p.y*2.3+_Box.x)+.035*sin(p.y*6.1+_Box.x*3);
                float deep = tall+.06;
                if (ledge)
                {
                    float t = saturate(drop/(tall+.1));
                    side -= min(hx*.36,.75)*t*t;
                    deep = tall+.04+.13*sin(x*3.1+_Box.x)+.08*sin(x*7.7+2);
                }
                float reach = side-abs(x-_Box.x);
                if (!bare) drop -= .20*pow(saturate(1-reach/.34),2);
                float rim = min(min(drop,reach),deep-drop);
                float aa = max(fwidth(p.y),.004);
                float cover = smoothstep(-aa,aa,rim);
                clip(cover-.01);

                // Large boulders with bevelled edges, painted over with the brushwork texture.
                float2 q = p*float2(.50,.66)+.35*float2(noise(p*1.1),noise(p*1.1+9));
                float2 cell = floor(q), f = frac(q);
                float2 near = 0; float a = 9, b = 9;
                for (int k=-1;k<=1;k++) for (int j=-1;j<=1;j++)
                {
                    float2 o = float2(j,k), d = o+.15+.7*hash(cell+o)-f;
                    float l = dot(d,d);
                    if (l < a) { b = a; a = l; near = d; } else if (l < b) b = l;
                }
                float gap = sqrt(b)-sqrt(a);
                float crack = 1-smoothstep(.0,.05+.06*noise(p*2),gap);
                float bevel = dot(normalize(near+1e-4),normalize(float2(.45,-.9)))*smoothstep(.7,.0,gap);
                float paint = dot(LinearToGammaSpace(tex2D(_Rock,p/4.6).rgb),float3(.2,.5,.3));
                float grain = noise(p*float2(5,13))*.5+noise(p*float2(17,29))*.5;
                float tone = saturate(.20+smoothstep(.20,.50,paint)*.50+.20*bevel+.24*(grain-.5)+.30*(noise(p*float2(.9,2.1))-.5)-.20*crack);
                float3 rock = lerp(float3(.085,.150,.180),float3(.50,.62,.58),tone);
                rock *= lerp(1,.55,smoothstep(.6,5,drop));
                if (ledge) rock *= lerp(1,.60,smoothstep(.35,1,drop/deep));

                float3 col = rock;
                if (!bare)
                {
                    float fringe = .17+.09*sin(1.7*x+_Box.x)+.07*sin(4.3*x)+.16*pow(noise(float2(x*3.2,_Box.x)),2)+.07*noise(float2(x*26,p.y*3));
                    float moss = smoothstep(.05,-.05,drop-fringe);
                    float leaf = dot(LinearToGammaSpace(tex2D(_Moss,float2(x/7.5,1-saturate(drop+.03)/1.6)).rgb),float3(.3,.6,.1));
                    float light = saturate(.18+smoothstep(.25,.68,leaf)*.55+.38*smoothstep(.16,.0,drop)+.22*(noise(p*float2(34,15))-.5));
                    float3 green = lerp(float3(.075,.165,.115),float3(.56,.70,.36),light);
                    col *= 1-.45*smoothstep(.30,.0,drop-fringe)*(1-moss);
                    col = lerp(col,green,moss);
                }
                float ink = .024+.010*sin(5.3*x+p.y*4);
                col *= 1-.55*(1-smoothstep(ink*.5,ink*1.7,ledge ? rim : bare ? reach : min(drop,reach)));
                return half4(GammaToLinearSpace(col),cover);
            }
            ENDCG
        }
    }
}
