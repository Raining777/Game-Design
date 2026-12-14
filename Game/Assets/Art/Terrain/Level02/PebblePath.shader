// Texture is the unmodified painted strip. Coordinates are in scene units.
Shader "Passing Light/Seabed Pebbles"
{
    Properties
    {
        _MainTex ("Pebble wash", 2D) = "white" {}
        _Banks ("Left lip, step end, right lip, repeat width", Vector) = (52,53.5,62,15.6)
        _Heights ("Left, step, floor, right", Vector) = (0,-1.5,-4,0)
        _Tint ("Water tint", Color) = (0.90,0.99,1,1)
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

            sampler2D _MainTex;
            float4 _Banks, _Heights;
            half4 _Tint;
            struct Varyings { float4 pos : SV_POSITION; float2 xy : TEXCOORD0; };

            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(vertex);
                o.xy = mul(unity_ObjectToWorld, vertex).xy;
                return o;
            }

            // Overlap the painted ends rather than stretching or mirroring the last pebble.
            half3 gravel(float u, float v, float2 gradX, float2 gradY)
            {
                float x = frac(u) * .9;
                half3 a = tex2Dgrad(_MainTex, float2(x, v), gradX, gradY).rgb;
                half3 b = tex2Dgrad(_MainTex, float2(x + .9, v), gradX, gradY).rgb;
                return lerp(b, a, smoothstep(0., .1, x));
            }

            half4 frag(Varyings i) : SV_Target
            {
                float x = i.xy.x;
                float3 dx = x - _Banks.xyz;
                float3 rise = _Heights.yzw - _Heights.xyz;
                // Round the two shoulders separately, preserving the return foothold.
                // The exit remains a steep bank beside the growing seaweed.
                float3 tBank = saturate((dx + float3(.26,.30,1.04)) / float3(1.06,1.46,1.22));
                float3 edge = tBank*tBank*tBank * (10. + tBank*(6.*tBank - 15.));
                float surface = _Heights.x + dot(edge, rise);

                // Keep the low pebble undulations on level sand, fading out at the crests.
                // A continuous signed height gives the same soft pixel edge at every angle.
                float bankDistance = min(min(abs(dx.x-.27),abs(dx.y-.43)),abs(dx.z+.43));
                float ripple = .067*sin(1.63*x) + .043*sin(3.48*x+.8) + .018*sin(6.7*x);
                float depth = surface + .26 + ripple*smoothstep(.48,1.55,bankDistance) - i.xy.y;
                float feather = max(.0001, .94*fwidth(depth));
                float coverage = smoothstep(-feather, feather, depth);
                float u = (x + .65*sin(.32*x) + .18*sin(.76*x)) / max(_Banks.w,1.) + .36;

                // Only the silhouette follows the steep contour. Project the stones in
                // world space with a gentler tilt so they keep their shape on each bank.
                float3 broad = smoothstep(float3(-1.65,-1.4,-2.25), float3(1.42,2.35,1.8), dx);
                float h = _Heights.x + .76 - i.xy.y + .18*dot(broad, rise);
                h += .095*sin(.89*x + .63*h) + .056*sin(2.3*x - .42*h);
                u += .017*sin(.54*x+.55*h);
                // Compute the pixel footprint before wrapping either axis to keep
                // the same mip level on both sides of the tile and row seams.
                float2 uv = float2(.9*u, -.136*h);
                float2 gradX = ddx(uv), gradY = ddy(uv);
                clip(depth + feather);
                float row = floor(h / 3.2);
                float t = h - 3.2*row;
                u += .36*row;
                half3 front = gravel(u, .552 - .136*t, gradX, gradY);
                half3 back = gravel(u - .36, .552 - .136*(t + 3.2), gradX, gradY);
                half3 paint = lerp(back,front,smoothstep(0.,.78,t));

                float spread = smoothstep(.05, 3.4, depth);
                float3 contour = lerp(edge, broad, .3+.7*spread);
                float d = depth + dot(contour - edge, rise);
                float3 slopes = 4. * contour * (1. - contour);
                float shade = max(max(slopes.x, slopes.y), slopes.z);
                float water = smoothstep(.7,5.35,d + .26*sin(.76*x));
                half3 color = paint * _Tint.rgb;
                color *= lerp(half3(1,1,1), half3(.24,.47,.59), shade*(1.-.5*spread));
                color *= lerp(half3(1,1,1), half3(.12,.31,.43), water);
                color *= 1. + .052*sin(.96*x+.36*d) + .048*sin(.48*x-1.1*d);
                return half4(color, coverage);
            }
            ENDCG
        }
    }
}
