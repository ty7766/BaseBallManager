// 강화 성공 순간의 섬광 · 얇은 충격파 · 가로 렌즈 빛줄기. _Progress(0 ~ 1) 하나로 처음부터 끝까지 그린다. 가산 합성.
// 텍스처는 노이즈(render_upgrade_fx.py), 정점색 = 안쪽 색, 정점색 알파 = 세기
Shader "BaseBallManager/UI/UpgradeImpact"
{
    Properties
    {
        [PerRendererData] _MainTex ("Energy Noise", 2D) = "gray" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _TipColor ("Tip Color", Color) = (1, 0.4, 0.1, 1)
        _Progress ("Progress", Range(0, 1)) = 0
        _Seed ("Seed", Float) = 0

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One One
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

            #include "CardUiCommon.cginc"

            half4 _TipColor;
            float _Progress;
            float _Seed;

            CardV2F vert(CardAppData v)
            {
                return CardVert(v);
            }

            fixed4 frag(CardV2F i) : SV_Target
            {
                float2 p = i.texcoord * 2.0 - 1.0;
                float r = length(p) + 1e-4;
                float2 direction = p / r;
                float rest = 1.0 - _Progress;
                float grown = 1.0 - pow(rest, 3.2);

                // 고리가 노이즈만큼 울퉁불퉁하고 군데군데 끊긴다. 안쪽에 가는 고리 하나와 짧은 잔상이 따라온다
                float bump = tex2Dlod(_MainTex, float4(direction * 0.22 + _Seed, 0, 0)).r;
                float broken = tex2Dlod(_MainTex, float4(direction * 1.5 + r * 0.5 - grown * 0.6 + _Seed, 0, 0)).b;
                float strand = tex2Dlod(_MainTex, float4(direction * 0.8 + r * 0.5 - grown * 0.7 + _Seed, 0, 0)).g;
                float radius = (0.12 + 0.76 * grown) * (1.0 + (bump - 0.5) * 0.09);
                float thickness = 0.020 * rest + 0.0045;
                float outer = (r - radius) / thickness;
                float inner = (r - radius * 0.8) / (thickness * 0.55);
                float ring = exp(-outer * outer) * (0.35 + 1.1 * broken) + exp(-inner * inner) * broken * 0.4;
                float trail = r < radius ? exp(-(radius - r) / (0.10 * rest + 0.012)) * (0.12 + 0.9 * strand) : 0.0;
                float fade = pow(rest, 1.5) * saturate((1.0 - r) / 0.12);

                // 가운데 섬광과 가로로 긴 렌즈 빛줄기
                float flash = exp(-r * r * (9.0 + 50.0 * _Progress)) * exp(-_Progress * 10.0);
                float streak = exp(-abs(p.y) * (85.0 + 260.0 * _Progress)) * exp(-p.x * p.x * (3.0 + 7.0 * _Progress))
                    * exp(-_Progress * 5.0) * saturate((1.0 - abs(p.x)) / 0.2);

                float hot = (ring * ring * 0.6 + trail * trail * 0.35) * fade + flash * 0.75 + streak * 0.8;
                float glow = (ring + trail) * fade + flash * 0.6 + streak * 0.7;
                half3 tint = lerp(_TipColor.rgb, i.color.rgb, 0.55);

                return fixed4((tint * glow + hot) * i.color.a * CardClip(i.mask), 0);
            }
            ENDCG
        }
    }
}
