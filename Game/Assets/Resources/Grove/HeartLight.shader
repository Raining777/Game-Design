Shader "PassingLight/HeartLight"
{
    // Amber light held inside the root frame of the tree heart.
    Properties { _Power ("Power", Float) = .4 }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Power;
            struct Output { float4 pos:SV_POSITION; float2 p:TEXCOORD0; };
            Output vert(appdata_base v) {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.p = v.texcoord.xy;
                return o;
            }
            fixed4 frag(Output i):SV_Target {
                float2 p = i.p;
                float d = dot(p,p)-1;
                float edge = d*d*d - p.x*p.x*p.y*p.y*p.y;
                float inside = 1-smoothstep(-.10,.06,edge);
                float2 q = p-float2(0,.12);
                float r = length(q*float2(1,.9));
                // Growth rings run around the light like the grain of cut wood.
                float a = atan2(q.y,q.x);
                float rings = .5+.5*sin(r*31 + 1.3*sin(a*3) + .7*sin(a*5+1.7));
                float vein = pow(saturate(1-abs(sin(a*4.5+r*2.2))),9)*saturate(1.2-r);
                float glow = exp(-r*r*2.7);
                fixed3 wood = lerp(fixed3(.20,.085,.03),fixed3(.42,.20,.065),rings);
                fixed3 rgb = wood*(.55+.5*_Power) + _Power*(fixed3(1,.60,.17)*glow + fixed3(1,.82,.36)*vein*.35);
                rgb += _Power*_Power*fixed3(1,.93,.66)*exp(-r*r*9)*.55;
                return fixed4(rgb*inside,inside);
            }
            ENDCG
        }
    }
}
