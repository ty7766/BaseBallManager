// 카드 둘레에서 솟는 기운 (강화 · 훈련). 카드 모양까지의 거리에 위로 흐르는 노이즈를 섞어 불길을 만든다. 가산 합성.
// 텍스처는 노이즈(render_upgrade_fx.py), 정점색 = 안쪽 색, 정점색 알파 = 세기. 시각은 _Clock 으로 스크립트가 넘긴다
Shader "BaseBallManager/UI/EnergyAura"
{
    Properties
    {
        [PerRendererData] _MainTex ("Energy Noise", 2D) = "gray" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _TipColor ("Tip Color", Color) = (1, 0.4, 0.1, 1)
        _Reach ("Reach (카드 폭 비율)", Float) = 0.34
        _Clock ("Clock (초)", Float) = 0
        _Span ("Span (xy = 칸 크기 ÷ 카드 폭, zw = 카드 가운데 uv)", Vector) = (2, 2.6, 0.5, 0.4)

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

            float4 _Span;
            half4 _TipColor;
            float _Reach;
            float _Clock;

            CardV2F vert(CardAppData v)
            {
                return CardVert(v);
            }

            // 깎인 귀퉁이까지 본 카드 테두리까지의 거리 (카드 폭 = 1, 밖이 +)
            float CardDistance(float2 p)
            {
                float2 extent = float2(0.5, CARD_ASPECT * 0.5);
                float2 q = abs(p) - extent;
                float box = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0);
                float corner = (abs(p.x + p.y) - (extent.x + extent.y - CARD_CHAMFER)) * 0.7071;
                return max(box, corner);
            }

            fixed4 frag(CardV2F i) : SV_Target
            {
                float2 p = (i.texcoord - _Span.zw) * _Span.xy;
                // 위로 갈수록 불길이 가운데로 모인다
                p.x *= 1.0 + 0.45 * max(0.0, p.y - CARD_ASPECT * 0.5);

                float edge = CardDistance(p);
                float outside = max(edge, 0.0);
                float up = saturate((p.y + CARD_ASPECT * 0.5) / 1.9);

                float sway = tex2D(_MainTex, float2(p.x * 0.42, p.y * 0.16 - _Clock * 0.34)).r;
                float reach = _Reach * (0.22 + 1.05 * up * up) * (0.45 + 1.1 * sway);
                float body = saturate(1.0 - outside / reach);
                body = body * body * (3.0 - 2.0 * body);

                float bend = (sway - 0.5) * 0.30;
                float strand = tex2D(_MainTex, float2(p.x * 1.05 + bend, p.y * 0.26 - _Clock * 0.72 + bend * 0.5)).g;
                float grain = tex2D(_MainTex, float2(p.x * 2.3 + bend * 1.6, p.y * 0.55 - _Clock * 1.35)).b;
                float tongue = saturate((strand * 0.75 + grain * 0.55) * 1.35 - (1.0 - body) * 0.62);

                float wisp = body * (0.12 + 1.5 * tongue * tongue);
                float rim = exp(-outside * 24.0);
                float inside = exp(min(edge, 0.0) * 16.0);
                float2 border = saturate(min(i.texcoord, 1.0 - i.texcoord) / 0.08);
                float strength = i.color.a * inside * border.x * border.y * CardClip(i.mask);

                float hot = rim * rim * 0.55 + wisp * wisp * tongue * 0.42;
                half3 tint = lerp(_TipColor.rgb, i.color.rgb, saturate(body * 1.5));

                return fixed4((tint * (wisp + rim * 0.5) + hot) * strength, 0);
            }
            ENDCG
        }
    }
}
