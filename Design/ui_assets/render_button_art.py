"""
공용 버튼 모양 — 왼쪽 위 · 오른쪽 아래는 각지고, 왼쪽 아래 · 오른쪽 위는 둥근 사각형 (9-슬라이스) · 공용 조작 아이콘

사용법
    python Design/ui_assets/render_button_art.py

출력 (48×48 → 2배 96×96 · PPU 200 · 9-슬라이스 테두리 36px)
    Assets/Resources/UI/Match/button_primary.png    주 버튼 흰 채움 (글자 #0A111D)
    Assets/Resources/UI/Match/button_normal.png     보조 버튼 흰 테두리 (색은 Image 색으로 틴트)
    Assets/Resources/UI/Match/button_normal_fill.png 보조 버튼 테두리 + 어두운 반투명 채움 (질감 배경 위에서 글자가 묻히지 않게)
    Assets/Resources/UI/Match/button_disabled.png   비활성 버튼
    Assets/Resources/UI/Match/tab_on.png            켜진 탭 (어두운 채움 + 아래 흰 줄)
    Assets/Resources/UI/Common/icon_filter.png      깔때기 필터 아이콘 48 → 2배
    Assets/Resources/UI/Common/icon_sort.png        정렬 아이콘 (길이가 줄어드는 막대 셋, Image 색으로 틴트) 48 → 2배
    Assets/Resources/UI/Common/icon_sort_direction.png 정렬 방향 화살표 (아래, 뒤집어 위로 쓴다) 48 → 2배
    Assets/Resources/UI/Common/checkbox_off.png     빈 체크박스 (흰 테 — Image 색으로 틴트) 48 → 2배
    Assets/Resources/UI/Common/checkbox_on.png      체크된 체크박스 (흰 채움 + 남색 체크) 48 → 2배
    Assets/Resources/UI/Common/scroll_handle.png    스크롤바 손잡이 · 홈 (둥근 막대, 9-슬라이스 10px) 12×24 → 2배
    Assets/Resources/UI/Common/check_circle.png     선택 표시 — 채움 없이 굵은 흰 선 원 + 체크 (강화 재료) 96 → 2배
    Assets/Resources/UI/Common/icon_minus.png       빼기 막대 (Image 색으로 틴트) 48 → 2배
    Assets/Resources/UI/Common/icon_plus.png        더하기 (빈 카드 자리 가운데, Image 색으로 틴트) 48 → 2배
    Assets/Resources/UI/Common/icon_speed_1~3.png   배속 단계 — 살짝 겹친 옆세모 1 · 2 · 3개 (Image 색으로 틴트) 72×48 → 2배
    Assets/Resources/UI/Common/corner_triangle.png  왼쪽 위가 직각인 세모 (칸 모서리 색 표시, Image 색으로 틴트) 48 → 2배

    Assets/Resources/UI/Common/progress_ring.png    굵은 고리 (진행률 · 승률 고리, Image Filled 로 잘라 쓴다) 256 → 2배

    중계 그래픽 판 (리그 화면 공용) — 카드와 같이 오른쪽 위 · 왼쪽 아래를 사선으로 깎는다
    Assets/Resources/UI/Match/cut_panel.png         어두운 판 + 윗변 빛줄 (96 → 2배 · 9-슬라이스 64px)
    Assets/Resources/UI/Match/cut_fill.png          흰 채움 (Image 색으로 틴트 · 마스크 모양) 96 → 2배 · 9-슬라이스 64px
    Assets/Resources/UI/Match/cut_outline.png       흰 테 3 (Image 색으로 틴트) 96 → 2배 · 9-슬라이스 64px
    Assets/Resources/UI/Match/cut_fill_small.png    작은 흰 채움 (칩 · 사진 칸 · 배지) 48 → 2배 · 9-슬라이스 32px
"""
import subprocess
import tempfile
import time
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
UI = ROOT / "Assets" / "Resources" / "UI"
WORK = Path(tempfile.gettempdir()) / "bbm_button_art"
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"

SIZE = 48
SCALE = 2
RADIUS = 16              # 둥근 모서리 반지름 (화면 단위)
BORDER_PX = 36           # 9-슬라이스 테두리 (내보낸 PNG 픽셀). 둥근 모서리를 다 담는다 = 화면 18


def corner_path(inset, radius):
    """왼쪽 위 · 오른쪽 아래는 직각, 오른쪽 위 · 왼쪽 아래만 둥근 사각형 (inset 만큼 안쪽)"""
    a, b, r = inset, SIZE - inset, max(0.0, radius - inset)
    return (f'M{a},{a} H{b - r} A{r},{r} 0 0 1 {b},{a + r} V{b} H{a + r} '
            f'A{r},{r} 0 0 1 {a},{b - r} Z')


def filled(color):
    return f'<path d="{corner_path(0, RADIUS)}" fill="{color}"/>'


def ringed(fill, ring, color):
    out = filled(fill) if fill else ""
    return out + (f'<path d="{corner_path(ring / 2, RADIUS)}" fill="none" stroke="{color}" '
                  f'stroke-width="{ring}"/>')


def chamfer_path(size, cut, inset=0.0):
    """오른쪽 위 · 왼쪽 아래를 사선으로 깎은 사각형 (카드 모양과 같은 방향, inset 만큼 안쪽)"""
    a, b = inset, size - inset
    c = max(0.0, cut - inset * 0.414)
    return f'M{a},{a} H{b - c} L{b},{a + c} V{b} H{a + c} L{a},{b - c} Z'


def cut_panel():
    clip = f'<defs><clipPath id="c"><path d="{chamfer_path(96, 22)}"/></clipPath></defs>'
    return (clip + f'<path d="{chamfer_path(96, 22)}" fill="rgba(25,27,30,0.94)"/>'
            '<rect width="96" height="2" fill="rgba(255,255,255,0.16)" clip-path="url(#c)"/>')


def tab_on():
    clip = f'<defs><clipPath id="c"><path d="{corner_path(0, RADIUS)}"/></clipPath></defs>'
    return clip + filled("#18233A") + f'<rect y="{SIZE - 5}" width="{SIZE}" height="5" fill="#F3F6FA" clip-path="url(#c)"/>'


def icon_filter():
    """깔때기: 위가 넓은 사다리꼴 + 아래로 좁은 목"""
    return ('<path d="M6,9 H42 L28,25 V38 L20,42 V25 Z" fill="#FFFFFF" stroke="#FFFFFF" stroke-width="3" '
            'stroke-linejoin="round"/>')


def icon_sort():
    """정렬: 위에서부터 짧아지는 둥근 막대 셋"""
    return "".join(f'<rect x="6" y="{y}" width="{width}" height="6" rx="3" fill="#FFFFFF"/>'
                   for y, width in ((9, 36), (21, 25), (33, 14)))


def icon_sort_direction():
    """정렬 방향: 아래 화살표"""
    return ('<path d="M24,8 V39 M11,27 L24,40 L37,27" fill="none" stroke="#FFFFFF" stroke-width="6" '
            'stroke-linecap="round" stroke-linejoin="round"/>')


def checkbox(checked):
    """체크박스 칸. 공용 버튼과 같은 모서리 (반지름 10)"""
    def box(inset):
        a, b, r = inset, 48 - inset, max(0.0, 10 - inset)
        return (f'M{a},{a} H{b - r} A{r},{r} 0 0 1 {b},{a + r} V{b} H{a + r} '
                f'A{r},{r} 0 0 1 {a},{b - r} Z')
    if checked:
        return (f'<path d="{box(0)}" fill="#F3F6FA"/>'
                '<path d="M12,25 L21,34 L37,15" fill="none" stroke="#0A111D" stroke-width="5.5" '
                'stroke-linecap="round" stroke-linejoin="round"/>')
    return f'<path d="{box(2)}" fill="none" stroke="#FFFFFF" stroke-width="4"/>'


def scroll_handle():
    return '<rect width="12" height="24" rx="6" fill="#FFFFFF"/>'


def check_circle():
    """어둡게 덮인 카드 위 선택 표시 — 채움 없이 굵은 흰 선 원 + 체크"""
    return ('<circle cx="48" cy="48" r="41" fill="none" stroke="#FFFFFF" stroke-width="8"/>'
            '<path d="M28,49 L42,63 L68,34" fill="none" stroke="#FFFFFF" stroke-width="10" '
            'stroke-linecap="round" stroke-linejoin="round"/>')


def icon_minus():
    return '<rect x="8" y="20" width="32" height="8" rx="4" fill="#FFFFFF"/>'


def icon_plus():
    return ('<rect x="8" y="21" width="32" height="6" rx="3" fill="#FFFFFF"/>'
            '<rect x="21" y="8" width="6" height="32" rx="3" fill="#FFFFFF"/>')


def corner_triangle():
    """칸 왼쪽 위 모서리에 꼭 맞는 직각삼각형"""
    return '<path d="M0,0 H48 L0,48 Z" fill="#FFFFFF"/>'


def progress_ring():
    """굵기 28 고리. 한 바퀴를 Image 의 Radial 채우기로 잘라 쓴다"""
    return '<circle cx="128" cy="128" r="112" fill="none" stroke="#FFFFFF" stroke-width="28"/>'


def icon_speed(count):
    """옆세모 count 개. 왼쪽 세모의 끝이 다음 세모를 살짝 덮고, 겹친 둘레는 비워 낱개로 읽히게 한다"""
    width, half, step, gap, middle = 22, 15, 16, 3, 24
    left = (72 - width - step * (count - 1)) / 2

    def triangle(index, grow, color):
        x = left + step * index
        return (f'<path d="M{x},{middle - half} L{x + width},{middle} L{x},{middle + half} Z" fill="{color}" '
                f'stroke="{color}" stroke-width="{2 + grow * 2}" stroke-linejoin="round"/>')

    out = triangle(0, 0, "#FFFFFF")
    for i in range(1, count):
        out += (f'<mask id="m{i}"><rect width="72" height="48" fill="#FFFFFF"/>{triangle(i - 1, gap, "#000000")}</mask>'
                f'<g mask="url(#m{i})">{triangle(i, 0, "#FFFFFF")}</g>')
    return out


ICONS = {
    "icon_filter": (icon_filter(), 48, 48),
    "icon_sort": (icon_sort(), 48, 48),
    "icon_sort_direction": (icon_sort_direction(), 48, 48),
    "checkbox_off": (checkbox(False), 48, 48),
    "checkbox_on": (checkbox(True), 48, 48),
    "scroll_handle": (scroll_handle(), 12, 24),
    "check_circle": (check_circle(), 96, 96),
    "icon_minus": (icon_minus(), 48, 48),
    "icon_plus": (icon_plus(), 48, 48),
    "corner_triangle": (corner_triangle(), 48, 48),
    "progress_ring": (progress_ring(), 256, 256),
    "icon_speed_1": (icon_speed(1), 72, 48),
    "icon_speed_2": (icon_speed(2), 72, 48),
    "icon_speed_3": (icon_speed(3), 72, 48),
}

SPRITES = {
    "button_primary": filled("#F3F6FA"),
    "button_normal": ringed(None, 3, "#FFFFFF"),
    "button_normal_fill": ringed("rgba(115,115,115,0.82)", 3, "#FFFFFF"),
    "button_disabled": ringed("#121B2B", 2, "#1C2739"),
    "tab_on": tab_on(),
}

CUT_SPRITES = {
    "cut_panel": (cut_panel(), 96),
    "cut_fill": (f'<path d="{chamfer_path(96, 22)}" fill="#FFFFFF"/>', 96),
    "cut_outline": (f'<path d="{chamfer_path(96, 22, 1.5)}" fill="none" stroke="#FFFFFF" stroke-width="3"/>', 96),
    "cut_fill_small": (f'<path d="{chamfer_path(48, 12)}" fill="#FFFFFF"/>', 48),
}


def render(name, body, folder="Match", width=SIZE, height=SIZE):
    """SVG 한 장을 투명 PNG로 (Edge 헤드리스 스크린샷)"""
    WORK.mkdir(parents=True, exist_ok=True)
    path = UI / folder / f"{name}.png"
    svg = f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="0 0 {width} {height}">{body}</svg>'
    html, shot = WORK / f"{name}.html", WORK / f"{name}_shot.png"
    html.write_text(f'<html><body style="margin:0;background:transparent">{svg}</body></html>', encoding="utf-8")
    if shot.exists():
        shot.unlink()
    subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--no-first-run",
                    f"--user-data-dir={WORK / 'profile'}", "--default-background-color=00000000",
                    f"--force-device-scale-factor={SCALE}", "--window-size=300,300",
                    f"--screenshot={shot}", html.as_uri()],
                   stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=120)
    for _ in range(100):
        if shot.exists() and shot.stat().st_size > 0:
            break
        time.sleep(0.1)
    with Image.open(shot) as im:
        png = im.convert("RGBA").crop((0, 0, width * SCALE, height * SCALE))
    png.save(path, optimize=True)
    print(f"  {path.name} {png.size[0]}x{png.size[1]}")


if __name__ == "__main__":
    import sys
    only = set(sys.argv[1:])
    for sprite, svg_body in SPRITES.items():
        if not only or sprite in only:
            render(sprite, svg_body)
    for sprite, (svg_body, box) in CUT_SPRITES.items():
        if not only or sprite in only:
            render(sprite, svg_body, "Match", box, box)
    for icon, (svg_body, icon_width, icon_height) in ICONS.items():
        if not only or icon in only:
            render(icon, svg_body, "Common", icon_width, icon_height)
