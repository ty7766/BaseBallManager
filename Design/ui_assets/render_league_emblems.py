"""
리그 7종(베이직 ~ 레전드)의 엠블럼을 Blender 로 렌더링한다. 위 리그로 갈수록 금속과 장식이 좋아진다

사용법
    "C:/Program Files/Blender Foundation/Blender 4.5/blender.exe" -b -P Design/ui_assets/render_league_emblems.py -- [출력 폴더] [크기] [샘플 수] [이름 ...]

출력 (기본) Assets/Resources/UI/League/emblem_<이름>.png  — 투명 바탕
"""
import math
import sys
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

PROJECT = Path(__file__).resolve().parents[2]
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
OUT = Path(ARGS[0]) if len(ARGS) > 0 else PROJECT / "Assets" / "Resources" / "UI" / "League"
SIZE = int(ARGS[1]) if len(ARGS) > 1 else 512
SAMPLES = int(ARGS[2]) if len(ARGS) > 2 else 160
ONLY = ARGS[3:]

IRON = ((0.23, 0.25, 0.28), 0.42)
BRONZE = ((0.50, 0.22, 0.075), 0.30)
SILVER = ((0.74, 0.78, 0.84), 0.20)
GOLD = ((1.0, 0.60, 0.13), 0.20)

# 이름: 금속 · 칠 색 · 장식
LEAGUES = {
    "basic":   dict(metal=IRON,   enamel=(0.015, 0.16, 0.055), parts=()),
    "rookie":  dict(metal=BRONZE, enamel=(0.012, 0.11, 0.36),  parts=("star1",)),
    "amateur": dict(metal=BRONZE, enamel=(0.42, 0.045, 0.012), parts=("bats", "star1")),
    "pro":     dict(metal=SILVER, enamel=(0.010, 0.040, 0.24), parts=("bats", "star3")),
    "minor":   dict(metal=SILVER, enamel=(0.004, 0.20, 0.22),  parts=("wings2", "star3")),
    "major":   dict(metal=GOLD,   enamel=(0.40, 0.006, 0.022), parts=("wings3", "bats", "star3")),
    "legend":  dict(metal=GOLD,   enamel=(0.030, 0.006, 0.050), parts=("wings4", "crown", "star5")),
}


def material(name, color, metallic, roughness, coat=0.0, emission=0.0):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = (*color, 1)
    b.inputs["Metallic"].default_value = metallic
    b.inputs["Roughness"].default_value = roughness
    b.inputs["Coat Weight"].default_value = coat
    b.inputs["Coat Roughness"].default_value = 0.08
    if emission > 0:
        b.inputs["Emission Color"].default_value = (*color, 1)
        b.inputs["Emission Strength"].default_value = emission
    return m


# 면이 모두 바깥을 보게 맞춘다
def fix_normals(mesh):
    b = bmesh.new()
    b.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(b, faces=b.faces)
    b.to_mesh(mesh)
    b.free()


# 위는 밝고 아래로 갈수록 어두워지는 칠
def enamel_material(name, color):
    m = material(name, color, 0.0, 0.30, coat=1.0)
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    geo = nt.nodes.new("ShaderNodeNewGeometry")
    sep = nt.nodes.new("ShaderNodeSeparateXYZ")
    rng = nt.nodes.new("ShaderNodeMapRange")
    ramp = nt.nodes.new("ShaderNodeValToRGB")
    rng.inputs["From Min"].default_value = -1.1
    rng.inputs["From Max"].default_value = 1.0
    ramp.color_ramp.elements[0].color = (*(c * 0.22 for c in color), 1)
    ramp.color_ramp.elements[1].color = (*(min(1.0, c * 1.7 + 0.01) for c in color), 1)
    nt.links.new(geo.outputs["Position"], sep.inputs[0])
    nt.links.new(sep.outputs["Z"], rng.inputs["Value"])
    nt.links.new(rng.outputs["Result"], ramp.inputs["Fac"])
    nt.links.new(ramp.outputs["Color"], bsdf.inputs["Base Color"])
    return m


def assign(obj, mat):
    obj.data.materials.clear()
    obj.data.materials.append(mat)
    return obj


# 2D 점 목록을 두께 · 모따기가 있는 판으로 세운다 (xz 평면, 앞이 -y)
def plate(points, depth, bevel, mat, y=0.0, resolution=4, holes=()):
    curve = bpy.data.curves.new("plate", "CURVE")
    curve.dimensions = "2D"
    curve.fill_mode = "BOTH"
    curve.extrude = depth * 0.5
    curve.bevel_depth = bevel
    curve.bevel_resolution = resolution
    for ring in (points, *holes):
        s = curve.splines.new("POLY")
        s.points.add(len(ring) - 1)
        for p, (x, z) in zip(s.points, ring):
            p.co = (x, z, 0, 1)
        s.use_cyclic_u = True
    obj = bpy.data.objects.new("plate", curve)
    bpy.context.collection.objects.link(obj)
    obj.rotation_euler = (math.pi / 2, 0, 0)
    obj.location = (0, y, 0)
    return assign(obj, mat)


# 방패 윤곽. 위는 가운데가 살짝 솟고 아래는 뾰족하다
def shield(scale, steps=28):
    def bez(a, b, c, d, n):
        out = []
        for i in range(n):
            t = i / n
            u = 1 - t
            out.append(tuple(u ** 3 * a[k] + 3 * u * u * t * b[k] + 3 * u * t * t * c[k] + t ** 3 * d[k] for k in (0, 1)))
        return out

    right = []
    right += bez((0, 1.16), (0.22, 1.02), (0.50, 0.93), (0.92, 0.98), steps)
    right += bez((0.92, 0.98), (1.02, 0.55), (1.06, 0.15), (0.93, -0.25), steps)
    right += bez((0.93, -0.25), (0.78, -0.72), (0.40, -1.02), (0, -1.30), steps)
    left = [(-x, z) for x, z in reversed(right[1:])]
    pts = right + [(0, -1.30)] + left
    return resample([(x * scale, z * scale) for x, z in pts])


# 같은 간격으로 다시 찍고 모서리를 아주 살짝 굴린다. 간격이 들쭉날쭉하면 모따기가 모서리에서 길게 튄다
def resample(points, count=240, rounds=3):
    ring = points + [points[0]]
    lengths = [0.0]
    for a, b in zip(ring, ring[1:]):
        lengths.append(lengths[-1] + math.dist(a, b))
    out, k = [], 0
    for i in range(count):
        target = lengths[-1] * i / count
        while lengths[k + 1] < target or lengths[k + 1] == lengths[k]:
            k += 1
        t = (target - lengths[k]) / (lengths[k + 1] - lengths[k])
        out.append((ring[k][0] + (ring[k + 1][0] - ring[k][0]) * t, ring[k][1] + (ring[k + 1][1] - ring[k][1]) * t))
    for _ in range(rounds):
        n = len(out)
        out = [((out[i - 1][0] + 2 * out[i][0] + out[(i + 1) % n][0]) / 4, (out[i - 1][1] + 2 * out[i][1] + out[(i + 1) % n][1]) / 4)
               for i in range(n)]
    return out


# 윤곽을 안쪽으로 d 만큼 민다. 한 번에 밀면 모서리가 꼬이므로 조금씩 밀며 다시 고른다
def inset(points, d):
    steps = max(1, math.ceil(d / 0.02))
    for _ in range(steps):
        points = push_in(points, d / steps)
    return points


def push_in(points, d):
    n = len(points)
    out = []
    area = sum(points[i][0] * points[(i + 1) % n][1] - points[(i + 1) % n][0] * points[i][1] for i in range(n))
    sign = 1 if area > 0 else -1
    for i in range(n):
        a, b, c = points[i - 1], points[i], points[(i + 1) % n]
        e1 = Vector((b[0] - a[0], b[1] - a[1]))
        e2 = Vector((c[0] - b[0], c[1] - b[1]))
        if e1.length < 1e-6 or e2.length < 1e-6:
            out.append(b)
            continue
        n1 = Vector((-e1.y, e1.x)).normalized() * sign
        n2 = Vector((-e2.y, e2.x)).normalized() * sign
        m = (n1 + n2)
        if m.length < 1e-4:
            out.append(b)
            continue
        m.normalize()
        k = d / max(0.45, m.dot(n1))
        out.append((b[0] + m.x * k, b[1] + m.y * k))
    return resample(out, rounds=1)


# 회전체 (야구 방망이). profile = (축 위치, 반지름)
def lathe(profile, mat, segments=48):
    verts, faces = [], []
    for z, r in profile:
        for i in range(segments):
            a = 2 * math.pi * i / segments
            verts.append((r * math.cos(a), r * math.sin(a), z))
    for j in range(len(profile) - 1):
        for i in range(segments):
            k = (i + 1) % segments
            faces.append((j * segments + i, j * segments + k, (j + 1) * segments + k, (j + 1) * segments + i))
    faces.append(tuple(range(segments - 1, -1, -1)))
    faces.append(tuple((len(profile) - 1) * segments + i for i in range(segments)))
    mesh = bpy.data.meshes.new("lathe")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    for p in mesh.polygons:
        p.use_smooth = True
    obj = bpy.data.objects.new("lathe", mesh)
    bpy.context.collection.objects.link(obj)
    return assign(obj, mat)


def bat(angle, y, wood, grip, metal):
    body = [(-1.55, 0.035), (-1.53, 0.095), (-1.47, 0.105), (-1.42, 0.075), (-1.36, 0.052), (-0.9, 0.055), (-0.4, 0.072),
            (0.1, 0.105), (0.6, 0.142), (1.0, 0.160), (1.35, 0.165), (1.50, 0.155), (1.58, 0.120), (1.61, 0.05)]
    grip_profile = [(-1.38, 0.058), (-1.36, 0.064), (-0.86, 0.066), (-0.84, 0.060)]
    ring = [(0.32, 0.120), (0.33, 0.140), (0.40, 0.146), (0.41, 0.126)]
    for profile, mat in ((body, wood), (grip_profile, grip), (ring, metal)):
        o = lathe(profile, mat)
        o.rotation_euler = (0, angle, 0)
        o.location = (0, y, 0.05)


# 야구공. 실밥 곡선 두 줄을 따라 V 자 땀을 박는다
def baseball(radius, center, leather, thread):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=96, ring_count=64, radius=radius, location=center)
    ball = bpy.context.object
    bpy.ops.object.shade_smooth()
    assign(ball, leather)

    spin = Matrix.Rotation(math.radians(-24), 3, "Y") @ Matrix.Rotation(math.radians(90), 3, "X") @ Matrix.Rotation(math.radians(38), 3, "Z")
    a = 0.44

    def seam(t):
        s = math.pi / 2 - (math.pi / 2 - a) * math.cos(t)
        p = t / 2 + a * math.sin(2 * t)
        return spin @ Vector((math.sin(s) * math.cos(p), math.sin(s) * math.sin(p), math.cos(s)))

    # 골
    curve = bpy.data.curves.new("seam", "CURVE")
    curve.dimensions = "3D"
    curve.bevel_depth = radius * 0.008
    s = curve.splines.new("POLY")
    n = 420
    s.points.add(n - 1)
    for i in range(n):
        s.points[i].co = (*(seam(4 * math.pi * i / n) * radius * 1.0), 1)
    s.use_cyclic_u = True
    obj = bpy.data.objects.new("seam", curve)
    bpy.context.collection.objects.link(obj)
    obj.location = center
    assign(obj, thread)

    # 땀
    stitches = bpy.data.curves.new("stitches", "CURVE")
    stitches.dimensions = "3D"
    stitches.bevel_depth = radius * 0.020
    stitches.bevel_resolution = 3
    stitches.use_fill_caps = True
    count = 108
    for i in range(count):
        t = 4 * math.pi * i / count
        p = seam(t)
        tangent = (seam(t + 0.01) - seam(t - 0.01)).normalized()
        side = p.cross(tangent).normalized()
        for sign in (-1, 1):
            inner = (p + side * sign * 0.012).normalized() * radius * 1.006
            outer = (p + side * sign * 0.115 + tangent * 0.060).normalized() * radius * 1.004
            sp = stitches.splines.new("POLY")
            sp.points.add(1)
            sp.points[0].co = (*inner, 1)
            sp.points[1].co = (*outer, 1)
    obj = bpy.data.objects.new("stitches", stitches)
    bpy.context.collection.objects.link(obj)
    obj.location = center
    assign(obj, thread)


# 가운데가 솟은 별
def star(center, radius, mat, height=0.16):
    verts = [(0, -height, 0), (0, height * 0.4, 0)]
    for i in range(10):
        r = radius if i % 2 == 0 else radius * 0.44
        a = math.pi / 2 + i * math.pi / 5
        verts.append((r * math.cos(a), 0, r * math.sin(a)))
    faces = []
    for i in range(10):
        j = 2 + i
        k = 2 + (i + 1) % 10
        faces += [(0, j, k), (1, k, j)]
    mesh = bpy.data.meshes.new("star")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    fix_normals(mesh)
    obj = bpy.data.objects.new("star", mesh)
    bpy.context.collection.objects.link(obj)
    obj.location = center
    return assign(obj, mat)


# 깃 하나. 뿌리(0,0)에서 +x 로 뻗고 끝이 위로 살짝 휜다. 가운데 능선이 솟아 빛을 가른다
def feather(length, width, mat, root, angle, y, mirror):
    n = 22
    verts, faces = [], []
    for i in range(n + 1):
        t = i / n
        w = width * (0.45 + 0.55 * min(1.0, t * 2.2)) * math.sqrt(max(0.0004, 1 - max(0.0, (t - 0.62) / 0.38) ** 2.2))
        cx, cz = length * t, 0.20 * length * t * t
        verts += [(cx, 0.0, cz + w * 0.5), (cx, -0.055, cz + w * 0.08), (cx, 0.0, cz - w * 0.5), (cx, 0.05, cz)]
    for i in range(n):
        for k in range(4):
            a, b = i * 4 + k, i * 4 + (k + 1) % 4
            faces.append((a, b, b + 4, a + 4))
    mesh = bpy.data.meshes.new("feather")
    mesh.from_pydata(verts, [], faces)
    m = Matrix.Translation((root[0], y, root[1])) @ Matrix.Rotation(-angle, 4, "Y")
    if mirror:
        m = Matrix.Scale(-1, 4, (1, 0, 0)) @ m
    mesh.transform(m)
    fix_normals(mesh)
    mesh.update()
    obj = bpy.data.objects.new("feather", mesh)
    bpy.context.collection.objects.link(obj)
    return assign(obj, mat)


def wings(level, mat, accent, y):
    rows = {2: [(5, 1.30, 0.30)], 3: [(6, 1.48, 0.31), (5, 1.02, 0.26)], 4: [(7, 1.66, 0.33), (6, 1.22, 0.28), (4, 0.84, 0.23)]}[level]
    for r, (count, length, width) in enumerate(rows):
        for i in range(count):
            t = i / max(1, count - 1)
            angle = math.radians(56 - 72 * t)
            l = length * (1.0 - 0.45 * t)
            root = (0.62, 0.36 - 0.70 * t)
            for mirror in (False, True):
                feather(l, width, accent if r == 1 else mat, root, angle, y - r * 0.10 + i * 0.012, mirror)


def crown(center, radius, mat, gem):
    points = []
    spikes = 5
    base, low, high = 0.0, 0.26, 0.62
    xs = [-1 + 2 * i / (spikes - 1) for i in range(spikes)]
    top = []
    for i, x in enumerate(xs):
        h = high * (1.0 if i == 2 else 0.86 if i in (1, 3) else 0.78)
        top.append((x * 1.12, h))
        if i < spikes - 1:
            top.append(((xs[i] + xs[i + 1]) / 2 * 1.02, low))
    points = [(-0.92, base), *top, (0.92, base)]
    pts = [(x * radius, z * radius) for x, z in points]
    o = plate(pts, 0.16, 0.025, mat, center[1])
    o.location = center
    band = plate([(-0.98 * radius, -0.06), (0.98 * radius, -0.06), (0.98 * radius, 0.10), (-0.98 * radius, 0.10)], 0.24, 0.03, mat)
    band.location = center
    for i, x in enumerate(xs):
        h = high * (1.0 if i == 2 else 0.86 if i in (1, 3) else 0.78)
        bpy.ops.mesh.primitive_uv_sphere_add(segments=32, ring_count=20, radius=0.075 * (1.25 if i == 2 else 1),
                                             location=(center[0] + x * 1.12 * radius, center[1], center[2] + h * radius + 0.05))
        bpy.ops.object.shade_smooth()
        assign(bpy.context.object, gem if i == 2 else mat)
    for x in (-0.55, 0, 0.55):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.062, location=(center[0] + x * radius, center[1] - 0.15, center[2] + 0.02))
        assign(bpy.context.object, gem)


def light(name, location, energy, size, color=(1, 1, 1)):
    data = bpy.data.lights.new(name, "AREA")
    data.energy = energy
    data.size = size
    data.color = color
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    obj.location = location
    direction = Vector((0, 0, 0)) - Vector(location)
    obj.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


# 금속이 비칠 바탕. 위가 밝고 아래가 어두운 띠를 둬 금속에 명암이 생긴다
def setup_world():
    world = bpy.data.worlds.new("studio")
    world.use_nodes = True
    nt = world.node_tree
    nt.nodes.clear()
    coord = nt.nodes.new("ShaderNodeTexCoord")
    sep = nt.nodes.new("ShaderNodeSeparateXYZ")
    ramp = nt.nodes.new("ShaderNodeValToRGB")
    mapr = nt.nodes.new("ShaderNodeMapRange")
    bg = nt.nodes.new("ShaderNodeBackground")
    out = nt.nodes.new("ShaderNodeOutputWorld")
    mapr.inputs["From Min"].default_value = -1
    nt.links.new(coord.outputs["Generated"], sep.inputs[0])
    nt.links.new(sep.outputs["Z"], mapr.inputs["Value"])
    nt.links.new(mapr.outputs["Result"], ramp.inputs["Fac"])
    e = ramp.color_ramp.elements
    e[0].position, e[0].color = 0.0, (0.015, 0.02, 0.035, 1)
    e[1].position, e[1].color = 1.0, (0.95, 0.97, 1.0, 1)
    for pos, col in ((0.42, (0.03, 0.04, 0.07, 1)), (0.50, (0.55, 0.60, 0.70, 1)), (0.56, (0.10, 0.12, 0.17, 1)), (0.80, (0.35, 0.40, 0.50, 1))):
        el = ramp.color_ramp.elements.new(pos)
        el.color = col
    nt.links.new(ramp.outputs["Color"], bg.inputs["Color"])
    bg.inputs["Strength"].default_value = 0.9
    nt.links.new(bg.outputs[0], out.inputs[0])
    bpy.context.scene.world = world


def build(name, spec):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    setup_world()
    color, rough = spec["metal"]
    parts = spec["parts"]
    metal = material("metal", color, 1.0, rough)
    bright = material("bright", tuple(min(1.0, c * 1.5) for c in color), 1.0, 0.34)
    dark = material("dark", tuple(c * 0.35 for c in color), 1.0, rough + 0.12)
    enamel = enamel_material("enamel", spec["enamel"])
    leather = material("leather", (0.86, 0.84, 0.80), 0.0, 0.42)
    thread = material("thread", (0.55, 0.008, 0.012), 0.0, 0.45)
    wood = material("wood", (0.42, 0.17, 0.045), 0.0, 0.28, coat=0.8)
    grip = material("grip", (0.012, 0.013, 0.017), 0.0, 0.6)
    gem = material("gem", (0.60, 0.004, 0.03), 0.0, 0.05, coat=1.0, emission=0.12)

    outline = shield(1.0)
    plate(outline, 0.26, 0.050, metal, 0.06)
    plate(inset(outline, 0.105), 0.10, 0.018, dark, -0.09)
    plate(inset(outline, 0.150), 0.10, 0.022, enamel, -0.115)
    if name not in ("basic", "rookie"):
        ring = inset(outline, 0.235)
        plate(ring, 0.06, 0.012, metal, -0.165, holes=(inset(outline, 0.275),))

    baseball(0.60, (0, -0.42, 0.10), leather, thread)

    # 공 받침 고리
    bpy.ops.mesh.primitive_torus_add(major_radius=0.655, minor_radius=0.052, major_segments=96, minor_segments=20,
                                     location=(0, -0.19, 0.10), rotation=(math.pi / 2, 0, 0))
    bpy.ops.object.shade_smooth()
    assign(bpy.context.object, metal)

    stars = 5 if "star5" in parts else 3 if "star3" in parts else 1 if "star1" in parts else 0
    spots = {1: [(0, -0.90, 0.17)], 3: [(-0.27, -0.76, 0.12), (0, -0.90, 0.16), (0.27, -0.76, 0.12)],
             5: [(-0.46, -0.58, 0.095), (-0.26, -0.78, 0.115), (0, -0.92, 0.155), (0.26, -0.78, 0.115), (0.46, -0.58, 0.095)]}.get(stars, [])
    for x, z, r in spots:
        star((x, -0.24, z), r, bright, 0.075)

    if "bats" in parts:
        bat(math.radians(43), 0.34, wood, grip, metal)
        bat(math.radians(-43), 0.52, wood, grip, metal)
    for level in (2, 3, 4):
        if f"wings{level}" in parts:
            wings(level, metal, material("feather", tuple(min(1, c * 0.62 + 0.30) for c in color), 1.0, rough + 0.04), 0.90 if "bats" in parts else 0.30)
    if "crown" in parts:
        crown((0, -0.02, 1.12), 0.52, metal, gem)

    light("key", (-3.2, -5.0, 4.2), 620, 2.4)
    light("rim", (3.6, 1.6, 3.2), 420, 1.6, (0.75, 0.86, 1.0))
    light("fill", (3.4, -5.0, -0.6), 130, 3.0, (1.0, 0.93, 0.85))

    cam_data = bpy.data.cameras.new("cam")
    cam_data.type = "ORTHO"
    cam = bpy.data.objects.new("cam", cam_data)
    bpy.context.collection.objects.link(cam)
    cam.location = (0, -9, 1.1)
    cam.rotation_euler = (Vector((0, 0, 0)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam_data.ortho_scale = 3.75
    # 배율은 모두 같게 두고, 왕관 · 날개까지 넣은 그림의 가운데만 화면 가운데로 옮긴다
    cam.location.z += {"legend": 0.24, "major": 0.02}.get(name, -0.05)
    scene = bpy.context.scene
    scene.camera = cam
    scene.render.engine = "CYCLES"
    try:
        prefs = bpy.context.preferences.addons["cycles"].preferences
        prefs.compute_device_type = "OPTIX"
        prefs.get_devices()
        for d in prefs.devices:
            d.use = d.type != "CPU"
        scene.cycles.device = "GPU"
    except Exception as ex:
        print("CPU 로 렌더링합니다", ex)
    scene.cycles.samples = SAMPLES
    scene.cycles.use_denoising = True
    scene.render.film_transparent = True
    scene.render.resolution_x = scene.render.resolution_y = SIZE
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA"
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Punchy"
    scene.view_settings.exposure = 0.35
    scene.render.filepath = str(OUT / f"emblem_{name}.png")
    bpy.ops.render.render(write_still=True)


OUT.mkdir(parents=True, exist_ok=True)
for league, league_spec in LEAGUES.items():
    if not ONLY or league in ONLY:
        build(league, league_spec)
