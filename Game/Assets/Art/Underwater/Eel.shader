Shader "PassingLight/Eel"
{
    Properties { [PerRendererData] _MainTex ("Painting", 2D) = "white" {} }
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
            sampler2D _MainTex;
            float _Right, _Charge;
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                uv.x = lerp(uv.x, 1-uv.x, _Right);
                uv.y += sin(uv.x*9 - _Time.y*5) * uv.x * uv.x * .057;
                fixed4 fish = tex2D(_MainTex, uv);
                float gold = smoothstep(.06,.24,fish.r-fish.b);
                fish.rgb += _Charge * (.12 + gold * float3(.55,.55,.35));
                return fish;
            }
            ENDCG
        }
    }
}
