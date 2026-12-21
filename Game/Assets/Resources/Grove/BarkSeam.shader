Shader "PassingLight/BarkSeam"
{
    Properties
    {
        [PerRendererData] _MainTex ("Inner bark", 2D) = "white" {}
        _Exterior ("Outer bark", 2D) = "white" {}
        _Interior ("Inside", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Exterior;
            float _Interior;
            struct Varyings { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 tint:COLOR; };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.tint = v.color;
                return o;
            }
            fixed4 frag(Varyings i):SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * i.tint;
                float2 p = (i.uv * float2(887,1774) - float2(300,238)) / float2(260,592);
                // The exterior already contains the unbroken trunk. Let the
                // original WebStrand alpha reveal a hollow in that same bark.
                if (_Interior < .5)
                {
                    float h = saturate((p.y-.035)*1.32);
                    float axis = .57 + .08*h - .06*sin(h*4);
                    float dx = abs(p.x-axis);
                    float contour = length(float2(dx*2.25, max(0,h-.48)*1.94));
                    float mask = (1-smoothstep(.72,1,contour)) * smoothstep(.025,.09,p.y);
                    float2 uv = float2(430 + 94*p.x, 686 + 253*p.y) / float2(1122,1402);
                    fixed3 wood = tex2D(_Exterior, uv).rgb;
                    float closed = saturate((i.tint.a-.12)/.88);
                    fixed3 shade = fixed3(.003,.012,.015) + wood*.075;
                    fixed3 rgb = lerp(shade,wood*lerp(1.15,.6,contour),closed);
                    return fixed4(rgb*mask,mask);
                }
                c.a *= smoothstep(0,.15,p.y) * smoothstep(0,.24,1-p.y-.3*pow(abs(p.x-.5),2));
                c.rgb *= c.a * fixed3(.62,.72,.83);
                return c;
            }
            ENDCG
        }
    }
}
