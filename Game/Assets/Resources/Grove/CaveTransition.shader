Shader "PassingLight/CaveTransition"
{
    Properties
    {
        [PerRendererData] _MainTex ("Cave", 2D) = "white" {}
        _Inside ("Inside cave", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Inside;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 world : TEXCOORD1;
            };
            Varyings vert(appdata_base input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.world = mul(unity_ObjectToWorld, input.vertex).xy;
                output.uv = input.texcoord.xy;
                return output;
            }
            fixed4 frag(Varyings input) : SV_Target
            {
                // Let the cave show below the lip before the player enters the dark zone.
                float below = 1 - smoothstep(-2.3, 0, input.world.y);
                float underHill = smoothstep(65, 67, input.world.x) * below;
                fixed3 rock = tex2D(_MainTex, input.uv).rgb;
                // Outside the cave, shade deep cutouts to match the surrounding turf.
                float depth = 1 - smoothstep(-4.2, -1.4, input.world.y);
                fixed3 earth = fixed3(.004, .043, .016) + rock * .16;
                rock = lerp(rock, earth, depth * (1 - _Inside));
                return fixed4(rock, lerp(underHill, 1, _Inside));            }
            ENDCG
        }
    }
}
