Shader "PassingLight/ExitClam"
{
    Properties
    {
        [PerRendererData] _MainTex ("Open", 2D) = "white" {}
        _ClosedTex ("Closed", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _ClosedTex;
            float _Open, _Light, _Pulse;
            fixed4 frag(v2f_img i) : SV_Target
            {
                // Measurements in the two 1536 x 1024 paintings, from the bottom left.
                float2 p = i.uv*float2(1536,1024);
                float x = p.x-755;
                float seam = 380 - 20*cos(x*.0186);
                float shutY = p.y+80;
                float edge = seam-80;
                float t = _Open;
                // Unfold the interior behind the rising lid; keep the lower bowl fixed.
                float innerY = p.y + max(p.y-290,0)*(1/lerp(.48,1.,t)-1);
                fixed4 inner = tex2D(_MainTex,float2(i.uv.x,innerY/1024));
                float pearl = (1-smoothstep(93,99,length(float2(p.x-764,innerY-296)))) * smoothstep(247,264,innerY);
                inner.rgb *= 1+pearl*(_Pulse*.35-(1-_Light)*float3(.51,.39,.22));
                float fold = smoothstep(0,1,t);
                float raised = edge + (535-0.00055*x*x)*fold;
                float lidY = seam+(p.y-raised)/lerp(1.,.21,fold);
                float coverY = p.y>edge ? lidY : shutY;
                fixed4 cover = tex2D(_ClosedTex,float2(i.uv.x,coverY/1024));
                float glow = 1-smoothstep(0,54,abs(coverY-seam));
                cover.rgb += glow * float3(1,.72,.31)*(.38*_Light+.34*_Pulse);
                float lower = 1-smoothstep(edge-2,edge+1,p.y);
                float upper = smoothstep(raised-2,raised+1,p.y);
                float mask = max(lower*(1-smoothstep(.03,.5,t)), upper*(1-smoothstep(.33,.86,t)));
                return lerp(inner,cover,lerp(1,mask,smoothstep(0,.04,t)));
            }
            ENDCG
        }
    }
}
