// 선수 사진과 사진 뒤 그림자(오른쪽 아래) · 빛 번짐(왼쪽 위)을 한 번에 그린다. 이미지 칸은 카드 전체이고 사진은 _PhotoRect 안에 있다.
// 사진은 배경 쪽 빛이 왼쪽 위 가장자리를 감싸고(림 라이트) 색을 배경 쪽으로 살짝 물들인다.
// 사진이 불투명한 픽셀은 그림자 · 빛 번짐이 가려 보이지 않으므로 흐림 계산(텍스처 8번)을 건너뛴다
Shader "BaseBallManager/UI/CardPhoto"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _PhotoRect ("Photo Rect (카드 uv x, y, w, h)", Vector) = (0, 0.0036, 1, 0.8932)
        _RimColor ("Rim Color", Color) = (1,1,1,1)
        _RimOffset ("Rim Offset (사진 uv, 빛 쪽)", Vector) = (0.0064, 0.0063, 0, 0)
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.7
        _RimBias ("Rim Softness (mip bias)", Range(0, 4)) = 1.5
        _GradeColor ("Grade Color", Color) = (1,1,1,1)
        _GradeAmount ("Grade Amount", Range(0, 1)) = 0.14
        _ShadowColor ("Shadow Color", Color) = (0,0,0,0.8)
        _ShadowOffset ("Shadow Offset (사진 uv)", Vector) = (0.0172, 0.0172, 0, 0)
        _ShadowBlur ("Shadow Blur (사진 폭 비율)", Float) = 0.0115
        _GlowColor ("Glow Color", Color) = (1,1,1,0.32)
        _GlowOffset ("Glow Offset (사진 uv)", Vector) = (0.0186, 0.0172, 0, 0)
        _GlowBlur ("Glow Blur (사진 폭 비율)", Float) = 0.0315
        _Grayscale ("Grayscale (1 = 흑백)", Range(0, 1)) = 0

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
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex CardVert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

            #include "CardUiCommon.cginc"

            float4 _PhotoRect;
            fixed4 _RimColor;
            float4 _RimOffset;
            half _RimStrength;
            half _RimBias;
            fixed4 _GradeColor;
            half _GradeAmount;
            fixed4 _ShadowColor;
            float4 _ShadowOffset;
            float _ShadowBlur;
            fixed4 _GlowColor;
            float4 _GlowOffset;
            float _GlowBlur;
            half _Grayscale;

            // 흐림 반경(사진 폭 비율)에 맞는 밉 단계에서 네 점을 찍어 평균. 사진 칸 밖은 비어 있다
            half BlurredAlpha(float2 uv, float blur)
            {
                float2 radius = float2(blur, blur * _MainTex_TexelSize.z / _MainTex_TexelSize.w);
                float lod = log2(max(1.0, blur * _MainTex_TexelSize.z * 1.5));
                half sum = 0;
                sum += tex2Dlod(_MainTex, float4(uv + float2(-0.5, -0.5) * radius, 0, lod)).a;
                sum += tex2Dlod(_MainTex, float4(uv + float2( 0.5, -0.5) * radius, 0, lod)).a;
                sum += tex2Dlod(_MainTex, float4(uv + float2(-0.5,  0.5) * radius, 0, lod)).a;
                sum += tex2Dlod(_MainTex, float4(uv + float2( 0.5,  0.5) * radius, 0, lod)).a;
                float2 inside = step(0, uv) * step(uv, 1);
                return sum * 0.25 * inside.x * inside.y;
            }

            fixed4 frag(CardV2F i) : SV_Target
            {
                float2 photoUv = (i.texcoord - _PhotoRect.xy) / _PhotoRect.zw;
                float2 inPhoto = step(0, photoUv) * step(photoUv, 1);
                half cover = CardClip(i.mask) * CardShapeAlpha(i.texcoord);

                // 사진: 빛이 오는 쪽(왼쪽 위) 이웃이 비어 있으면 그 가장자리가 빛을 받는다
                half4 photo = i.color * (tex2D(_MainTex, photoUv) + _TextureSampleAdd);
                float2 lightSide = photoUv + float2(-_RimOffset.x, _RimOffset.y);
                half neighbor = tex2Dbias(_MainTex, float4(lightSide, 0, _RimBias)).a;
                half rim = photo.a * saturate(1 - neighbor);
                half luma = dot(photo.rgb, half3(0.299, 0.587, 0.114));
                half3 photoRgb = lerp(photo.rgb, luma * _GradeColor.rgb * 1.25, _GradeAmount) + _RimColor.rgb * rim * _RimStrength;
                half photoAlpha = photo.a * inPhoto.x * inPhoto.y * cover;

                // 그림자 · 빛 번짐: 사진이 다 덮는 픽셀은 계산하지 않는다 (사진 아래라 보이지 않는다)
                half backAlpha = 0;
                half3 backRgb = 0;

                UNITY_BRANCH
                if (photoAlpha < 0.999)
                {
                    half shadow = BlurredAlpha(photoUv + float2(-_ShadowOffset.x, _ShadowOffset.y), _ShadowBlur) * _ShadowColor.a;
                    half glow = BlurredAlpha(photoUv + float2(_GlowOffset.x, -_GlowOffset.y), _GlowBlur) * _GlowColor.a;

                    backAlpha = shadow + glow * (1 - shadow);
                    backRgb = (_ShadowColor.rgb * shadow + _GlowColor.rgb * glow * (1 - shadow)) / max(backAlpha, 0.0001);
                    backAlpha *= i.color.a * cover;
                }

                // 그림자 위에 사진을 얹은 것과 같다 (프리멀티플라이)
                half alpha = photoAlpha + backAlpha * (1 - photoAlpha);
                half3 rgb = photoRgb * photoAlpha + backRgb * backAlpha * (1 - photoAlpha);
                return half4(lerp(rgb, Luminance(rgb).xxx, _Grayscale), alpha);
            }
            ENDCG
        }
    }
}
