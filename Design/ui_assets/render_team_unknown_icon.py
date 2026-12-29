"""
팀이 정해지지 않은 카드의 로고 자리에 놓는 물음표 (골든글러브 제작 미리보기)

사용법
    python Design/ui_assets/render_team_unknown_icon.py

출력
    Assets/Resources/UI/Card/icon_team_unknown.png    512×512

카드 숫자와 같은 이사만루 굵은체 물음표. 금빛 카드 위에서도 읽히게 흰 글자에 짙은 테두리와 밑그림자를 두른다
"""
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[2]
FONT = ROOT / "Assets" / "Resources" / "UI" / "Fonts" / "Card" / "esamanru Bold.ttf"
OUTPUT = ROOT / "Assets" / "Resources" / "UI" / "Card" / "icon_team_unknown.png"

SIZE = 512
SCALE = 4                    # 크게 그려 줄인다 (가장자리를 매끄럽게)
GLYPH_HEIGHT = 0.74          # 글자 높이 (그림 한 변 대비)
OUTLINE = 0.034              # 테두리 두께
SHADOW_OFFSET = 0.018
FILL = (255, 255, 255, 255)
EDGE = (22, 26, 40, 255)
SHADOW = (0, 0, 0, 120)


def main():
    side = SIZE * SCALE
    font = ImageFont.truetype(str(FONT), side)
    left, top, right, bottom = font.getbbox("?")
    font = ImageFont.truetype(str(FONT), round(side * side * GLYPH_HEIGHT / (bottom - top)))
    left, top, right, bottom = font.getbbox("?")
    origin = ((side - (left + right)) / 2, (side - (top + bottom)) / 2)
    outline = round(side * OUTLINE)

    shadow = Image.new("RGBA", (side, side), (0, 0, 0, 0))
    ImageDraw.Draw(shadow).text((origin[0], origin[1] + side * SHADOW_OFFSET), "?", font=font, fill=SHADOW,
                                stroke_width=outline, stroke_fill=SHADOW)
    canvas = shadow.filter(ImageFilter.GaussianBlur(side * 0.008))

    glyph = Image.new("RGBA", (side, side), (0, 0, 0, 0))
    ImageDraw.Draw(glyph).text(origin, "?", font=font, fill=FILL, stroke_width=outline, stroke_fill=EDGE)
    canvas.alpha_composite(glyph)
    canvas.resize((SIZE, SIZE), Image.LANCZOS).save(OUTPUT)
    print("저장", OUTPUT.relative_to(ROOT))


if __name__ == "__main__":
    main()
