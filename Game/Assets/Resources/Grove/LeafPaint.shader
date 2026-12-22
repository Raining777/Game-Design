Shader "PassingLight/LeafPaint"
{
    Properties {
        [PerRendererData] _MainTex ("Leaf", 2D) = "white" {}
        _Fan ("Dry leaf", Float) = 0
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Fan;
            struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            Output vert(appdata_full v) {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Output i):SV_Target {
                fixed4 leaf = tex2D(_MainTex, i.uv);
                // LightReceiver fades from brown to green. Keep the vein contrast
                // and use the original alpha for crumble, regrowth and drift.
                if (_Fan > .5) {
                    half lit = smoothstep(-.12, .31, i.color.g - i.color.r);
                    leaf.rgb = lerp(leaf.rgb, half3(leaf.g*.88, leaf.r*.96, leaf.b*.85), lit);
                }
                leaf.a *= i.color.a;
                return leaf;
            }
            ENDCG
        }
    }
}
