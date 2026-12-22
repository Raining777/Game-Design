// Trial ground for Level 2: mossy top over rock. World-space, no mesh UVs needed.
// The outline uses the same bank formula as Seabed Pebbles, so it matches the colliders the same way.
Shader "PassingLight/Level02 Ground Trial"
{
    Properties
    {
        _MainTex ("Mossy top", 2D) = "white" {}
        _Rock ("Rock", 2D) = "white" {}
        _Banks ("Left lip, step end, right lip", Vector) = (52,53.5,62,0)
        _Heights ("Left, step, floor, right", Vector) = (0,-1.5,-4,0)
        _Lift ("Top above collider", Float) = 0.12
        _Tint ("Tint", Color) = (1,1,1,1)
        _Dark ("Rock shadow", Color) = (0.03,0.09,0.17,1)
        _Light ("Rock light", Color) = (0.12,0.32,0.42,1)
        _Ramp ("Rock recolour", Range(0,1)) = 0.6
        _Ink ("Outline", Range(0,1)) = 0.45
        _Shade ("Wash shadow", Color) = (0.03,0.25,0.35,1)
        _Paper ("Wash light", Color) = (0.45,0.80,0.68,1)
        _Keep ("Original colour", Range(0,1)) = 0.25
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
            sampler2D _MainTex, _Rock;
            float4 _Banks, _Heights;
            half4 _Tint, _Dark, _Light;
            float _Lift, _Ramp, _Ink;

            // Pull the paint towards the muted sage and teal of the backdrop.
            half4 _Shade, _Paper;
            float _Keep;
            half3 grade(half3 c)
            {
                half3 g = LinearToGammaSpace(c);
                float l = dot(g, float3(.28,.58,.14));
                half3 wash = lerp(LinearToGammaSpace(_Shade.rgb), LinearToGammaSpace(_Paper.rgb), smoothstep(.02,.78,l));
                return GammaToLinearSpace(lerp(wash, g, _Keep));
            }
            struct Varyings { float4 pos : SV_POSITION; float2 xy : TEXCOORD0; };

            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(vertex);
                o.xy = mul(unity_ObjectToWorld, vertex).xy;
                return o;
            }

            float top(float x)
            {
                float3 dx = x - _Banks.xyz;
                float3 rise = _Heights.yzw - _Heights.xyz;
                float3 t = saturate((dx + float3(.26,.30,1.04)) / float3(1.06,1.46,1.22));
                float3 edge = t*t*t * (10. + t*(6.*t - 15.));
                float bank = min(min(abs(dx.x-.27),abs(dx.y-.43)),abs(dx.z+.43));
                float ripple = .035*sin(1.63*x) + .022*sin(3.48*x+.8) + .012*sin(9.7*x) + .008*sin(17.3*x+2.);
                return _Heights.x + dot(edge, rise) + _Lift + ripple*smoothstep(.48,1.55,bank);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float x = i.xy.x;
                float line0 = top(x);
                float slope = (top(x+.02) - top(x-.02)) / .04;
                float drop = line0 - i.xy.y;
                float depth = drop / sqrt(1. + slope*slope);      // Distance to the surface, also on the banks.
                float feather = max(.0001, fwidth(drop));
                float coverage = smoothstep(-feather, feather, drop);
                clip(drop + feather);

                // Moss follows the surface; rock is fixed in the world.
                // Walk the texture along the bank instead of stretching it down the slope.
                float lean = slope / sqrt(1. + slope*slope);
                float steep = lean * 1.15 * smoothstep(.45, 1.6, abs(slope)); // Leave the gentle ripples alone.
                const float period = 12.4, tall = 2.29;
                half3 moss = tex2Dlod(_MainTex, float4((x - steep*i.xy.y)/period, 1. - clamp(depth, .01, tall-.02)/tall, 0, 0)).rgb;
                half3 rock = tex2D(_Rock, i.xy / 7.5).rgb;
                float l = dot(LinearToGammaSpace(rock), float3(.25,.55,.2));
                rock = lerp(rock, lerp(_Dark.rgb, _Light.rgb, smoothstep(.12,.62,l)), _Ramp);
                float fringe = .16*sin(1.9*x) + .11*sin(4.3*x+1.);
                half3 col = lerp(moss, rock, smoothstep(.75, 1.7, depth + fringe + .75*lean*lean));
                col = grade(col);
                col *= lerp(1., .55, smoothstep(.6, 4.5, depth));
                float pen = .028 + .012*sin(5.3*x) + .008*sin(13.*x+1.);
                col *= 1. - _Ink*(1. - smoothstep(pen*.5, pen*1.6, depth)); // Thin ink line, like the backdrop.
                return half4(col * _Tint.rgb, coverage);
            }
            ENDCG
        }
    }
}
