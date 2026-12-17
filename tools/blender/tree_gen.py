# 木のメッシュを作るスクリプト（Blender 5.3 系）。見た目の基準は docs/art.md の「デザインの基準」。
# マテリアル M_Bark（幹）と M_LeafCard（葉の板）があるファイルで使う。ArtSource/StyleBaseline.blend に入っている。
#
# Blender の Python（MCP の run_python など）から:
#   import runpy
#   ns = runpy.run_path(r"<リポジトリ>/tools/blender/tree_gen.py")
#   me = ns["build_tree_v4"]("Tree_M_0", 4.6, 301)   # 名前、高さ (m)、乱数の種
#
# 幹は高さの 45〜55% で 2〜3 本に分かれ、枝は黄金角でずらして出す。
# 葉は大きめの板（1 本 150〜270 枚）で、法線を樹冠の中心から外向きにして、ふんわりした陰影にする。

import bpy, bmesh, math, random
from mathutils import Vector, Matrix, noise

GOLDEN = math.radians(137.5)

def _perp(d):
    a = Vector((0, 0, 1)) if abs(d.z) < 0.9 else Vector((1, 0, 0))
    return d.cross(a).normalized()

def _rot_away(d, ang, spin):
    """d から ang だけ傾けた方向。傾ける向きは spin（d 周りの角度）"""
    ax = Matrix.Rotation(spin, 3, d) @ _perp(d)
    return (Matrix.Rotation(ang, 3, ax) @ d).normalized()

def build_tree_v4(name, H, seed):
    rnd = random.Random(seed)
    bm = bmesh.new()
    uv = bm.loops.layers.uv.new("UVMap")
    tint = bm.loops.layers.color.new("tint")
    cards = []

    def curve(p0, d0, length, r0, r1, segs, up, wob, lvl):
        pts, rads = [p0.copy()], [r0]
        p, d = p0.copy(), d0.copy()
        for i in range(1, segs + 1):
            t = i / segs
            w = Vector((noise.noise(p * 0.8 + Vector((seed, lvl, 1))), noise.noise(p * 0.8 + Vector((lvl, seed, 2))), 0.3 * noise.noise(p * 0.8 + Vector((3, lvl, seed)))))
            d = (d + w * wob + Vector((0, 0, up))).normalized()
            p = p + d * (length / segs)
            pts.append(p.copy()); rads.append(r0 + (r1 - r0) * t)
        return pts, rads

    def tube(pts, rads, rs):
        rings = []
        u = _perp((pts[1] - pts[0]).normalized())
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            u = (u - d * u.dot(d)).normalized(); v = d.cross(u)
            rings.append([bm.verts.new(p + (u * math.cos(2 * math.pi * j / rs) + v * math.sin(2 * math.pi * j / rs)) * rads[i]) for j in range(rs)])
        for i in range(len(rings) - 1):
            for j in range(rs):
                k = (j + 1) % rs
                f = bm.faces.new((rings[i][j], rings[i][k], rings[i + 1][k], rings[i + 1][j])); f.material_index = 0; f.smooth = True
        f = bm.faces.new(list(reversed(rings[-1]))); f.material_index = 0

    def at(pts, rads, t):
        n = len(pts) - 1; x = t * n; i = min(int(x), n - 1); f = x - i
        return pts[i].lerp(pts[i + 1], f), rads[i] + (rads[i + 1] - rads[i]) * f, (pts[i + 1] - pts[i]).normalized()

    def card(c, size):
        n = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(-0.5, 1))).normalized()
        a = _perp(n); b = n.cross(a); r = rnd.uniform(0, 6.28)
        a, b = a * math.cos(r) + b * math.sin(r), -a * math.sin(r) + b * math.cos(r)
        vs = [bm.verts.new(c + (a * sx + b * sy) * size / 2) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        f = bm.faces.new(vs); f.material_index = 1
        for loop, t in zip(f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))): loop[uv].uv = t
        cards.append((f, c))

    leaf = 0.75 + 0.1 * H
    # 幹：全体の 45〜55% まで。根元を張り出す
    hs = H * rnd.uniform(0.45, 0.55)
    tp, tr = curve(Vector((0, 0, -0.15)), Vector((rnd.uniform(-.06, .06), rnd.uniform(-.06, .06), 1)).normalized(),
                   hs + 0.15, 0.08 + 0.045 * H, (0.08 + 0.045 * H) * 0.62, 7, 0.02, 0.10, 0)
    tr[0] *= 1.5; tr[1] *= 1.15
    tube(tp, tr, 12)
    top, rtop, dtop = tp[-1], tr[-1], (tp[-1] - tp[-2]).normalized()
    # 主枝：幹の先で 2〜3 本に分かれる＋幹の上部から 1〜2 本
    leaders = []
    k = rnd.randint(2, 3); spin0 = rnd.uniform(0, 6.28)
    for i in range(k):
        d = _rot_away(dtop, math.radians(rnd.uniform(18, 34)), spin0 + i * 2 * math.pi / k)
        leaders.append((top - dtop * rtop * 2.2 + d * rtop * 0.2, d, H * rnd.uniform(0.5, 0.6), rtop * 0.85))
    for i in range(rnd.randint(1, 2)):
        p, r, d0 = at(tp, tr, rnd.uniform(0.62, 0.85))
        d = _rot_away(d0, math.radians(rnd.uniform(48, 62)), rnd.uniform(0, 6.28))
        leaders.append((p - d * r * 0.5, d, H * rnd.uniform(0.35, 0.45), r * 0.6))
    for (p0, d0, L1, r1) in leaders:
        lp, lr = curve(p0, d0, L1, r1, r1 * 0.3, 6, 0.06, 0.18, 1)
        tube(lp, lr, 8)
        # 二次枝：らせん（黄金角）にずらしながら、下ほど長く
        k2 = rnd.randint(4, 5); spin = rnd.uniform(0, 6.28)
        for j in range(k2):
            t = 0.3 + 0.7 * (j + rnd.uniform(0.1, 0.9)) / k2
            p, r, d1 = at(lp, lr, t)
            d = _rot_away(d1, math.radians(rnd.uniform(38, 58)), spin + j * GOLDEN)
            L2 = L1 * rnd.uniform(0.45, 0.6) * (1.15 - 0.5 * t)
            bp, br = curve(p - d * r * 0.5, d, L2, max(r * 0.62, 0.02), 0.008, 4, 0.10, 0.30, 2)
            tube(bp, br, 5)
            # 小枝の先に葉の板
            for m in range(rnd.randint(2, 3)):
                q, rq, d2 = at(bp, br, rnd.uniform(0.45, 1.0))
                dd = _rot_away(d2, math.radians(rnd.uniform(25, 45)), rnd.uniform(0, 6.28))
                tip = q + dd * L2 * 0.35
                for c in range(5):
                    card(tip + Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(-0.4, 0.8))) * leaf * 0.3, leaf * rnd.uniform(0.8, 1.2))
            card(bp[-1], leaf * 1.1)
        card(lp[-1] + Vector((0, 0, leaf * 0.2)), leaf * 1.2)

    # 樹冠の中心と広がり → 板の色（内側は暗く、上は明るく）
    cs = [c for f, c in cards]
    cen = sum(cs, Vector()) / len(cs)
    ext = max((c - cen).length for c in cs) or 1
    zmin = min(c.z for c in cs); zmax = max(c.z for c in cs)
    for f, c in cards:
        depth = (c - cen).length / ext
        up = (c.z - zmin) / max(zmax - zmin, 0.01)
        g = (0.78 + 0.28 * depth) * (0.88 + 0.25 * up) * rnd.uniform(0.92, 1.08)
        col = (g * rnd.uniform(0.95, 1.1), g, g * 0.85, 1)
        for loop in f.loops: loop[tint] = col

    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    me.materials.append(bpy.data.materials["M_Bark"]); me.materials.append(bpy.data.materials["M_LeafCard"])
    # 葉の板の法線を「樹冠の中心から外向き」にして、ふんわりした陰影にする
    cn = [Vector(n.vector) for n in me.corner_normals]
    sq = Vector((1, 1, 1.25))
    for poly in me.polygons:
        if poly.material_index == 1:
            for li in poly.loop_indices:
                v = me.vertices[me.loops[li].vertex_index].co
                d = (v - cen); d = Vector((d.x / sq.x, d.y / sq.y, d.z / sq.z))
                cn[li] = d.normalized() if d.length > 1e-4 else Vector((0, 0, 1))
    me.normals_split_custom_set(cn)
    return me
