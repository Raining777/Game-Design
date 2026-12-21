Shader "PassingLight/Meadow"
{
    Properties { _MainTex ("Watercolor cutouts", 2D) = "white" {} }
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
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            fixed4 sprig(float2 uv)
            {
                // Suppress translucent paper before averaging, to keep fine stems.
                fixed4 p = tex2Dbias(_MainTex, float4(uv, 0, -1.85));
                p.a = smoothstep(.37, .72, p.a);
                p.rgb *= p.a;
                return p;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float2 dx = .25 * ddx(i.uv), dy = .25 * ddy(i.uv);
                return .25 * (sprig(i.uv-dx-dy) + sprig(i.uv-dx+dy)
                            + sprig(i.uv+dx-dy) + sprig(i.uv+dx+dy));
            }
            ENDCG
        }
    }
}
