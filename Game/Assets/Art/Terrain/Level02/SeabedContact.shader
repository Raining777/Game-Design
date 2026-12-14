Shader "Passing Light/Seabed Contact"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment frag
            #include "UnitySprites.cginc"

            fixed4 frag(v2f i) : SV_Target
            {
                // The source circle has nonzero alpha at the texture edges.
                float2 p = 2.0 * i.texcoord - 1.0;
                fixed4 tint = i.color;
                tint.a *= 1.0 - smoothstep(0.04, 1.0, dot(p,p));
                return tint;
            }
            ENDCG
        }
    }
}
