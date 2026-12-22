// One continuous reef wall for the end of Level 2: overlapping rock shelves with moss on their lips.
Shader "PassingLight/Level02 Cliff"
{
    Properties
    {
        _Rock ("Rock", 2D) = "white" {}
        _Moss ("Mossy top", 2D) = "white" {}
        _Edge ("Reef x, wall x, reef top", Vector) = (97.5,113,16.3,0)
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
            sampler2D _Rock, _Moss; float4 _Edge;
            // Same colour wash as the ground.
            half3 grade(half3 c)
            {
                half3 g = LinearToGammaSpace(c);
                float l = dot(g,float3(.28,.58,.14));
                half3 wash = lerp(half3(.03,.25,.35),half3(.45,.80,.68),smoothstep(.02,.78,l));
                return GammaToLinearSpace(lerp(wash,g,.25));
            }
            struct Varyings { float4 pos : SV_POSITION; float2 xy : TEXCOORD0; };
            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o; o.pos = UnityObjectToClipPos(vertex); o.xy = mul(unity_ObjectToWorld,vertex).xy; return o;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(41.3,289.1)))*43758.5453); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            // Lip of shelf k. Level02Reef.Shelf holds the same formula for the plants.
            float shelf(float k, float x)
            {
                return k*3.3-.7+.52*sin(x*.52+k*2.1)+.24*sin(x*1.27+k*4.7)+.06*sin(x*4.1+k);
            }
            float outline(float y, float at)
            {
                // Each shelf leans out at its lip and tucks in below the next one.
                float k = floor((y+.7)/3.3), s = 0;
                float f = frac((y-shelf(0,at)-k*0)/3.3);
                s = .22*smoothstep(.25,.92,f)-.30*smoothstep(.92,1,f);
                return at-s+.07*sin(y*2.3)+.04*sin(y*5.9+1);
            }
            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.xy;
                float reef = p.x-outline(p.y,_Edge.x), wall = p.x-outline(p.y+1.4,_Edge.y);
                float inside = p.y < _Edge.z ? reef : wall;
                float aa = fwidth(p.x)*1.2;
                clip(inside+aa);

                // Distance to open water, on the reef's face or over its top.
                float water = min(max(reef,0),length(float2(max(p.x-_Edge.y,0),max(_Edge.z-p.y,0))));

                // Nearest shelf lip above and below.
                float g = floor((p.y+.7)/3.3), lipBelow = -99, lipAbove = 99, id = 0;
                for (int n = -1; n <= 2; n++)
                {
                    float y = shelf(g+n,p.x);
                    if (y <= p.y && y > lipBelow) lipBelow = y;
                    if (y > p.y && y < lipAbove) { lipAbove = y; id = g+n; }
                }
                float under = lipAbove-p.y, over = p.y-lipBelow;
                // Shelves are clear beside the water and melt into plain rock further in.
                float near = smoothstep(7.5,2.5,max(reef,0));
                float strong = max(near,smoothstep(.50,.80,noise(float2(p.x*.19+id*9.7,id*3.1)))*.75);
                float below = max(near,smoothstep(.50,.80,noise(float2(p.x*.19+(id-1)*9.7,(id-1)*3.1)))*.75);

                // No fold right under the walking ledge, where it would look like a gap.
                float roof = p.x < _Edge.y ? smoothstep(_Edge.z-1.2,_Edge.z-2.6,p.y) : 1;
                below *= roof; strong *= lerp(roof,1,step(lipAbove,_Edge.z-1.6));

                // Each shelf shows another part of the painted rock, so nothing repeats across the lips.
                half3 rock = tex2D(_Rock,p/7.5+id*float2(.37,.21)*step(.3,strong)).rgb;
                half3 broad = tex2D(_Rock,p.yx/17+.3).rgb;
                rock = lerp(tex2D(_Rock,p/7.5).rgb,rock,strong);
                float l = dot(LinearToGammaSpace(rock),float3(.25,.55,.2))*.7+dot(LinearToGammaSpace(broad),float3(.25,.55,.2))*.3;
                rock = lerp(rock,lerp(GammaToLinearSpace(half3(.03,.09,.17)),GammaToLinearSpace(half3(.12,.32,.42)),smoothstep(.12,.56,l)),.45);
                float fringe = .16*sin(1.9*p.x+id)+.11*sin(4.3*p.x+1+id*2);
                half3 moss = tex2Dlod(_Moss,float4(p.x/12.4+id*.31,1-clamp(under,.01,2.27)/2.29,0,0)).rgb;
                half3 col = lerp(rock,moss,strong*smoothstep(1.55,.55,under+fringe));
                col = grade(col);
                col *= lerp(1,.52,smoothstep(.5,3.0,under)*strong);        // The shelf curves in below its lip,
                col *= 1-.52*below*exp(-over*1.9);                        // and the next one throws a fold of shadow.
                col *= lerp(1,.46,smoothstep(1.5,10,water));
                col *= lerp(.80,1,smoothstep(-1,7,p.y));
                float pen = .026+.012*sin(5.3*p.x)+.008*sin(13*p.x+1);
                col *= 1-.50*strong*(1-smoothstep(pen*.5,pen*1.7,under));
                col *= 1-.45*smoothstep(.07,.01,inside);
                col += col*.35*smoothstep(1.3,.1,inside);                 // Light from the open water.
                return half4(col*half3(.80,.90,.95),smoothstep(-aa,aa,inside));
            }
            ENDCG
        }
    }
}
