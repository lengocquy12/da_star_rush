"""Build the original Star Rush Nova character from the turnaround proportions.

blender --background --factory-startup --python-exit-code 1 --python tools/nova.py
Append -- --review for front/back stills or -- --lookdev for stills only.
Authoring dimensions are in millimetres, exported positions are in metres.
"""
from math import cos, sin, pi, sqrt, radians, exp, copysign
from pathlib import Path
from functools import lru_cache
import sys
import bpy
from mathutils import Vector as V, Quaternion as Q

BASE = Path(__file__).resolve().parents[1]
OUT = BASE / "local/exports/Characters"
CHECK = BASE / "TestResults/Blender/Nova"
OPTIONS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
sys.path.insert(0, str(BASE / "tools"))
X, Y, Z = V((1, 0, 0)), V((0, 1, 0)), V((0, 0, 1))
LIMBS = ((1, 'L'), (-1, 'R'))
SLOTS = ("Cloth", "Face", "Armor", "Glow", "Hair", "Ink")

# Color names determine the Unity material family. Per-vertex variation within
# a family survives FBX as a single point-domain RGBA channel.
SWATCHES = (
    dict(suit="20284E", dark="141A34", hem="343B71", jacket="FAF8FF",
         shade="CCCEE9", blue="284CC8", piping="5884F4", scarf="FFB615",
         fold="ED7804", light="FFDB44", glove="E7E4FB"),
    dict(skin="FFBE93", ear="F08C63", nose="FFD1A4"),
    dict(pearl="F5F6FF", silver="BBC0E2", trim="151D46", ocean="1E3FAD",
         azure="305CED", gold="FFB10B", brass="C35D08", polish="FFE765"),
    dict(neon="2DE6FF", ice="BCFFFF", beam="FFFFFF"),
    dict(hair="232E67", shadow="151C42", shine="485CBA", teal="29DEFA"),
    dict(ink="1D1223", lip="6F282E", smile="FFF9F4", lash="151020",
         brow="1D1935", eye="1955D6", sky="38E8FF", pupil="091039",
         white="FFFFFF", cheek="F58068")
)
SLOT = {k: i for i, pal in enumerate(SWATCHES) for k in pal}
RGB = {k: V([int(hexval[j:j + 2], 16) / 255 for j in (0, 2, 4)])
       for pal in SWATCHES for k, hexval in pal.items()}
points, faces, colors, materials, smooth, skin = [], [], [], [], [], []


def sat(n):
    return min(1.0, max(0.0, n))


def blend(x, y, t):
    return x + (y - x) * sat(t)


def fade(x, y, t):
    t = sat((t - x) / (y - x))
    return t * t * (3.0 - 2.0 * t)


def joint(a, b, f):
    def mix(p):
        w = sat(f(p))
        return {a: 1 - w, b: w}
    return mix


def geometry(verts, polys, mat, bone, paint=None, flat=0):
    offset = len(points)
    for i, v in enumerate(verts):
        p = V(v)
        points.append(p * .001)
        skin.append(bone if isinstance(bone, str) else bone(p))
        c = RGB[mat] if paint is None else paint(p, i, RGB[mat])
        colors.append((*c, 1.0))
    faces.extend(tuple(offset + i for i in f) for f in polys)
    smooth.extend([True] * (len(polys) - flat) + [False] * flat)
    materials.extend([SLOT[mat]] * len(polys))


def link(rings, mat, bone, paint=None, caps=True):
    n = len(rings[0])
    verts = [v for ring in rings for v in ring]
    facets = []
    for k in range(0, len(verts) - n, n):
        for i in range(n):
            a, b = k + i, k + (i + 1) % n
            facets.append((a, b, b + n, a + n))
    if caps:
        facets.extend([tuple(reversed(range(n))), tuple(range(len(verts) - n, len(verts)))])
    geometry(verts, facets, mat, bone, paint, 2 if caps else 0)


def sheet(rows, normal, mat, bone, paint=None):
    n = len(rows[0])
    verts = [v for row in rows for v in row]
    facets = []
    for j in range(len(rows) - 1):
        for i in range(n - 1):
            a = i + j * n
            facets.append((a, a + 1, a + n + 1, a + n))
    a, b, c, _ = facets[len(facets) // 2]
    if (verts[b] - verts[a]).cross(verts[c] - verts[a]).dot(normal) < 0:
        facets = [tuple(reversed(face)) for face in facets]
    geometry(verts, facets, mat, bone, paint)


def signedpow(x, power):
    return copysign(abs(x) ** power, x)


@lru_cache(maxsize=None)
def ellipse(n, power=1.0):
    return [(signedpow(cos(2 * pi * i / n), power),
             signedpow(sin(2 * pi * i / n), power)) for i in range(n)]


def loft(profiles, mat, bone, n=16, power=1.0, paint=None):
    # Each cross section is z, x radius, y radius, optional x and y center.
    rings = []
    for z, a, b, *center in profiles:
        x, y = (center + [0, 0])[:2]
        rings.append([V((x + u * a, y + v * b, z)) for u, v in ellipse(n, power)])
    link(rings, mat, bone, paint)


def ball(pos, size, mat, bone, n=12, lat=8, paint=None):
    x, y, z = pos
    w, d, h = size
    loft([(z + h * sin(t), w * cos(t), d * cos(t), x, y)
          for t in [pi * (i / lat - .5) * .98 for i in range(lat + 1)]],
         mat, bone, n, paint=paint)


def catmull(path, steps):
    if steps == 1:
        return path
    pad = [path[0], *path, path[-1]]
    result = []
    for i in range(1, len(path)):
        for j in range(steps):
            t = j / steps
            result.append([b + .5 * t * (c - a + t * (2*a - 5*b + 4*c - d
                            + t * (3*b - 3*c - a + d)))
                           for a, b, c, d in zip(*pad[i-1:i+3])])
    return [*result, path[-1]]


def sweep(path, mat, bone, normal=Y, n=10, steps=1, power=1., paint=None):
    """Loft around a spline. Knots are x,y,z,half width,optional half thickness."""
    coords = catmull(path, steps)
    spine = [V(p[:3]) for p in coords]
    rings = []
    for i, p in enumerate(spine):
        tangent = (spine[min(i + 1, len(spine) - 1)] - spine[max(i-1, 0)]).normalized()
        axis = normal.cross(tangent).normalized()
        if axis.length < .1:
            axis = X.cross(tangent).normalized()
        other = tangent.cross(axis)
        w, d = coords[i][3], coords[i][-1]
        rings.append([p + u * axis * max(.25, w) + v * other * max(.25, d)
                      for u, v in ellipse(n, power)])
    link(rings, mat, bone, paint)
    return rings


def tube(path, r, mat, bone, normal=Y, n=7, steps=1):
    sweep([(*p, r) for p in path], mat, bone, normal, n, steps)


def plaque(pos, contour, depth, bevel, mat, bone, front=-Y, up=Z):
    """Profile in local XY with radiused relief along the surface normal."""
    u = up.cross(front).normalized()
    v = front.cross(u).normalized()
    xy = list(contour)
    if sum(a[0]*b[1] - b[0]*a[1] for a, b in zip(xy, xy[1:] + xy[:1])) < 0:
        xy.reverse()
    border = min(depth * .45, bevel)
    small = max(.24, 1. - bevel / max(1., min(max(abs(p[i]) for p in xy) for i in (0, 1))))
    layers = [(0., small), (border, 1.), (depth-border, 1.), (depth, small)]
    link([[V(pos) + front * (z - depth / 2) + (x*u + y*v) * k for x, y in xy]
          for z, k in layers], mat, bone)


def panel(pos, w, h, d, radius, mat, bone, front=-Y, steps=3, up=Z):
    edge = []
    r = min(radius, w/2 - .1, h/2 - .1)
    for j, (sx, sy) in enumerate(((1,1), (-1,1), (-1,-1), (1,-1))):
        for i in range(steps + 1):
            a = (j + i/steps) * pi/2
            edge.append((sx * (w/2 - r) + r*cos(a), sy * (h/2 - r) + r*sin(a)))
    plaque(pos, edge, d, min(r*.5, d*.42), mat, bone, front, up)


def star(pos, radius, bone, front=-Y, turn=0, mat="gold"):
    def form(r):
        return [(r * (.56 if i % 2 else 1.) * sin(i*pi/5+turn),
                 r * (.56 if i % 2 else 1.) * cos(i*pi/5+turn)) for i in range(10)]
    plaque(pos, form(radius*1.1), radius*.21, radius*.08, "brass", bone, front)
    plaque(V(pos) + front*radius*.105, form(radius), radius*.29, radius*.18, mat, bone, front)


def feather(pos, r, bone, front, flip=1):
    silhouette = [(-.95, .82), (-.62,.61), (.15,.43), (.57,.31),
                  (.8,.08), (.82,-.18), (.66,-.47), (.3,-.56),
                  (-.12,-.54), (-.49,-.42), (-.17,-.37), (-.55,-.26),
                  (-.77,-.02), (-.26,-.05), (-.74,.18), (-.92,.48)]
    shape = [(x*r*flip, y*r) for x,y in silhouette]
    plaque(pos, shape, r*.32, r*.14, "brass", bone, front)
    plaque(V(pos)+front*r*.105, shape, r*.32, r*.24, "gold", bone, front)


def born(s):
    return {'Hips': (0, 0, 842), 'UpperLeg': (s*82, 0, 842),
            'LowerLeg': (s*104, -47, 488), 'Foot': (s*126, 0, 140),
            'Toe': (s*126, -87, 67), 'Shoulder': (s*43, 2, 1140),
            'UpperArm': (s*173, 0, 1142), 'LowerArm': (s*255, 8, 962),
            'Hand': (s*299, -23, 793)}


def make_rig():
    bones = {}

    def bone(name, parent, head, tail):
        bones[name] = (parent, head, tail)

    bone("Root", None, (0, 0, 0), (0, 0, 122))
    bone("Hips", "Root", born(1)['Hips'], (0, 0, 925))
    bone("Spine", "Hips", (0, 0, 925), (0, 0, 1042))
    bone("Chest", "Spine", (0, 0, 1042), (0, 0, 1186))
    bone("Neck", "Chest", (0, 0, 1186), (0, 0, 1288))
    bone("Head", "Neck", (0, 0, 1288), (0, 0, 1495))
    bone("Hair", "Head", (0, 8, 1575), (-36, 3, 1670))
    bone("Fringe", "Head", (35, -124, 1588), (-48, -197, 1453))
    bone("Scarf", "Chest", (45, 78, 1217), (207, 187, 1187))
    bone("ScarfTip", "Scarf", (207, 187, 1187), (363, 258, 1114))
    bone("Backpack", "Chest", (0, 115, 1127), (0, 171, 916))
    for s, suffix in LIMBS:
        ref = born(s)
        for chain, parent, end in [
            (("UpperLeg", "LowerLeg", "Foot", "Toe"), "Hips", (s*126, -182, 63)),
            (("Shoulder", "UpperArm", "LowerArm", "Hand"), "Chest", (s*299, -45, 695))
        ]:
            for i, jointname in enumerate(chain):
                tail = ref[chain[i+1]] if i+1 < len(chain) else end
                bone(jointname+suffix, parent, ref[jointname], tail)
                parent = jointname + suffix
        bone("Wing"+suffix, "Backpack", (s*92, 196, 1070), (s*268, 177, 1201))
        bone("Eyelid"+suffix, "Head", (s*73, -163, 1394), (s*73, -163, 1440))
    arm = bpy.data.armatures.new("Nova Skeleton")
    rig = bpy.data.objects.new("NovaRig", arm)
    bpy.context.scene.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    rig.select_set(True)
    arm.display_type = 'STICK'
    bpy.ops.object.mode_set(mode='EDIT')
    for name, (parent, h, t) in bones.items():
        b = arm.edit_bones.new(name)
        b.head, b.tail = V(h)*.001, V(t)*.001
        if parent:
            b.parent = arm.edit_bones[parent]
            b.use_connect = (b.parent.tail - b.head).length < .00001
    bpy.ops.object.mode_set(mode='OBJECT')
    return rig


def bind_mesh(rig):
    mesh = bpy.data.meshes.new("Nova")
    mesh.from_pydata(points, [], faces)
    ob = bpy.data.objects.new("Nova", mesh)
    bpy.context.scene.collection.objects.link(ob)
    ob.parent = rig
    for name in SLOTS:
        material = bpy.data.materials.new("Nova"+name+"_FFFFFF")
        material.use_nodes = True
        graph = material.node_tree
        vertex = graph.nodes.new("ShaderNodeVertexColor")
        vertex.layer_name = "Paint"
        vertex.location = (-480, 400)
        shader = graph.nodes.get("Principled BSDF")
        graph.links.new(vertex.outputs[0], shader.inputs["Base Color"])
        shader.inputs["Roughness"].default_value = .37 if name == "Armor" else .72
        if name == "Glow":
            graph.links.new(vertex.outputs[0], shader.inputs["Emission Color"])
            shader.inputs["Emission Strength"].default_value = .42
        mesh.materials.append(material)
    mesh.polygons.foreach_set("material_index", materials)
    mesh.polygons.foreach_set("use_smooth", smooth)
    paint = mesh.color_attributes.new(name="Paint", type="BYTE_COLOR", domain="POINT")
    paint.data.foreach_set("color_srgb", [c for color in colors for c in color])
    mesh.update()
    groups = {b.name: ob.vertex_groups.new(name=b.name) for b in rig.data.bones}
    rigid = {k: [] for k in groups}
    for i, entry in enumerate(skin):
        if isinstance(entry, str):
            rigid[entry].append(i)
        else:
            assert abs(sum(entry.values()) - 1.) < .0001
            for bone, w in entry.items():
                if w > 0:
                    groups[bone].add([i], w, 'REPLACE')
    for key, indices in rigid.items():
        if indices:
            groups[key].add(indices, 1., 'REPLACE')
    arm = ob.modifiers.new("Nova skin", 'ARMATURE')
    arm.object = rig
    ob.select_set(True)
    print("Nova mesh", len(mesh.vertices), "vertices", len(mesh.loop_triangles), "triangles")
    return ob


# The eye paintings and tapered lines follow the face surface, including the
# cheeks as they round towards the ears. Eyelid bones scale the whole eye.
FACE = [(1261, 13, 26, 0, -70), (1267, 47, 75, 0, -46),
        (1281, 80, 102, 0, -33), (1302, 113, 127, 0, -24),
        (1330, 143, 146, 0, -14), (1355, 157, 155, 0, -10),
        (1382, 165, 163, 0, -6), (1420, 170, 168, 0, -2),
        (1470, 172, 170, 0, 3), (1520, 163, 153, 0, 4),
        (1572, 136, 117, 0, 12), (1603, 77, 92, 0, 9), (1618, 15, 23)]


def face(x, z, relief):
    for lo, hi in zip(FACE, FACE[1:]):
        if z <= hi[0]:
            t = (z - lo[0]) / (hi[0] - lo[0])
            a, b, c = [blend(lo[i], hi[i], t) for i in (1, 2, 4)]
            y = c - b * max(0., 1. - abs(x/a)**2.5)**.4
            return V((x, y - relief, z))
    raise ValueError(z)


def inkline(knots, thickness, mat, parent, steps=3, paint=None):
    pairs = catmull(knots, steps)
    sheet([[face(x, z + w * side, thickness) for side in (-1., 0., 1.)]
           for x, z, w in pairs], -Y, mat, parent, paint)


def oval(x, z, w, h, depth, mat, parent, paint=None, n=20):
    # Horizontal strips let the iris gradient follow the pupil.
    rows = []
    for j in range(n//2+1):
        t = pi*(j/n*2-.5)*.991
        rows.append([face(x + w*cos(t)*k, z+h*sin(t), depth)
                     for k in (-1, -.5, 0., .5, 1)])
    sheet(rows, -Y, mat, parent, paint)


def portrait():
    def blush(p, i, c):
        cheek = exp(-((abs(p.x)-101)/36)**2 - ((p.z-1349)/18)**2)
        return blend(c, RGB["cheek"], .54*cheek) * blend(.86, 1.06, (p.z-1250)/115)
    loft(FACE, "skin", "Head", 48, .8, blush)
    loft([(1140, 56, 54), (1194, 53, 52), (1268, 57, 51), (1326, 69, 63)],
         "skin", joint("Neck", "Head", lambda p: fade(1260, 1300, p.z)))
    for s, side in LIMBS:
        bone = "Eyelid" + side
        ball((s*163, -4, 1381), (31, 24, 42), "ear", "Head")

        def grad(p, i, c):
            bright = blend(RGB["sky"], c, fade(1362, 1400, p.z))
            return blend(bright, RGB["pupil"], fade(1391, 1426, p.z))
        # Outer dark canthus, curved sclera, iris, pupil and dual catchlights.
        silhouette = [(s*31,1388,.8), (s*41,1391,20), (s*61,1396,33),
                      (s*82,1400,35), (s*101,1404,28), (s*114,1412,12), (s*116,1418,.4)]
        inkline(silhouette, 6, "lash", bone)
        inkline([(x, z-2, max(w-3.2, .1)) for x,z,w in silhouette], 7.5, "white", bone,
                paint=lambda p,i,c: blend(c, RGB["shade"], fade(1397, 1432, p.z)))
        oval(s*73,1398, 27.5, 33, 9., "pupil", bone)
        oval(s*73,1397, 24.3, 30.5, 10.2, "eye", bone, grad)
        oval(s*73,1401, 13, 19.4, 11.4, "pupil", bone)
        oval(s*73-9,1412, 7, 8.5, 12.7, "beam", bone, n=12)
        oval(s*73+12,1383, 3.6, 4.1, 12.7, "ice", bone, n=10)
        inkline([(s*30,1392,.2), (s*41,1410,3.4), (s*60,1426,5.7),
                 (s*82,1432,7.8), (s*103,1430,8), (s*115,1426,6.5),
                 (s*128,1432,.2)], 14., "lash", bone)
        inkline([(s*111,1426,5), (s*115,1415,6), (s*111,1402,4),
                 (s*106,1391,.5)], 14.8, "lash", bone)
        inkline([(s*25,1431,.7), (s*36,1437,6.6), (s*74,1458,8.1),
                 (s*99,1463,6.5), (s*122,1454,.3)], 6., "brow", "Head")
        for j in range(2):
            inkline([(s*(95+j*9),1347,.5), (s*(99+j*9),1352,1.6),
                     (s*(103+j*9),1357,.2)], 2.2, "cheek", "Head", steps=1)
    loft([(1345, 2, 2, 1, -163), (1352, 9, 13, 0, -162),
          (1357, 7, 10, 0, -163), (1371, 3, 8, 0, -162)], "skin", "Head", 7)
    oval(-3, 1357, 2.2, 1.25, 7, "smile", "Head", n=8)
    # Off-centre grin with a separate upper tooth line.
    inkline([(-39,1323,.6), (-26,1317,8), (0,1313,13),
             (24,1317,14), (41,1328,9), (44,1335,1)], 3.5, "lip", "Head")
    inkline([(-33,1322,.2), (-22,1316,6), (0,1313,9),
             (21,1316,9.8), (35,1324,6.9), (40,1330,.3)], 5, "smile", "Head")
    inkline([(-28,1319,.2), (-11,1313,.9), (11,1314,.8),
             (30,1321,.3)], 6.5, "shade", "Head")


def hairstyle():
    def lock(path, bone="Head", mat="hair", normal=-Y, n=10):
        # Paired high and low color bands give each swept lock its own edge light.
        def strands(p, i, color):
            t = (i//n) / ((len(path)-1)*3)
            u, v = ellipse(n)[i % n]
            bright = (1.-abs(t-.56))**3 * (max(.0,v)**2.5) * (.65 + .35*u)
            edge = max(0, 1.-abs(u+.58)*4) * max(0,v)
            if mat == "teal":
                return blend(RGB["azure"], color, .55+t) * (.88 + .32*v)
            base = blend(RGB["shadow"], color, .53 + .55*v)
            return blend(base, RGB["shine"], bright*.81 + edge*.4)
        sweep(path, mat, bone, normal, n, 3, paint=strands)
    # Undercut covers the back of the neck. The crown stops short of the eyes.
    loft([(1268,55,56,0,57), (1281,94,88,0,68), (1335,160,128,0,60),
          (1400,188,150,0,50), (1495,197,171,0,29), (1560,169,146,0,5),
          (1610,96,96), (1627,28,28)], "shadow", "Head", 26)
    loft([(1469,145,154), (1500,187,181), (1544,181,174),
          (1589,144,136), (1617,99,95), (1628,33,29)], "hair", "Head", 28)
    for s, _ in LIMBS:
        # Lower tier of flicks behind the ears.
        for j in range(3):
            lock([(s*57,95,1450+j*54,45,36), (s*119,113,1363+j*62,61,51),
                  (s*(163+j*10),91,1318+j*69,38,40), (s*(206+j*13),53,1317+j*71,1,1)],
                 normal=Y)
        lock([(s*18,75,1592,49,36), (s*96,120,1539,67,55),
              (s*174,103,1489,49,39), (s*228,86,1487,19,16), (s*255,77,1506,1,1)],
             "Hair", normal=Y)
        lock([(s*41,3,1590,40,32), (s*116,28,1584,57,48),
              (s*174,42,1558,40,35), (s*216,25,1575,1,1)], "Hair")
        lock([(s*106,-69,1541,49,35), (s*146,-92,1471,38,37),
              (s*153,-89,1397,25,28), (s*125,-92,1367,1,1)])
        # Back layers overlap the nape and wrap in towards one another.
        lock([(s*8,141,1430,53,44), (s*41,171,1366,55,39),
              (s*77,137,1291,32,26), (s*51,81,1259,1,1)], normal=Y)
    lock([(-10,100,1535,28,30), (-19,187,1465,62,54), (22,201,1389,54,49),
          (98,175,1344,32,35), (149,143,1353,1,1)], normal=Y)
    lock([(26,117,1503,30,29), (-47,179,1421,58,54), (-120,151,1391,42,39),
          (-200,106,1402,1,1)], normal=Y)
    lock([(-24,76,1600,44,46), (-63,150,1547,63,50), (-133,153,1504,53,35),
          (-212,96,1517,1,1)], "Hair", normal=Y)
    lock([(-98,82,1551,31,37), (-31,148,1535,66,52), (46,187,1483,68,58),
          (129,153,1438,36,37), (206,109,1462,1,1)], "Hair", normal=Y)
    lock([(-151,41,1579,16,27), (-73,115,1583,44,48), (10,135,1566,43,51),
          (111,102,1579,1,1)], "Hair", normal=Y)
    # Crest and two fan-shaped tufts establish Nova's asymmetric silhouette.
    lock([(45,-9,1583,36,39), (-7,-8,1639,44,50),
          (-83,0,1669,29,40), (-128,5,1699.8,.45,.45)], "Hair")
    lock([(51,-85,1577,34,34), (-24,-92,1621,45,45),
          (-117,-76,1618,40,41), (-168,-41,1647,.5,.5)], "Hair")
    lock([(30,-102,1581,26,28), (-67,-116,1586,43,34),
          (-142,-91,1532,58,46), (-206,-51,1510,36,38),
          (-259,-14,1536,1,1)], "Hair")
    lock([(77,-73,1550,33,28), (76,-48,1598,37,36),
          (112,-23,1618,26,29), (131,4,1651,.5,.5)], "Hair")
    # Forelocks contour the forehead, large central point between the eyebrows.
    lock([(47,-118,1580,26,24), (81,-151,1541,45,36),
          (120,-141,1485,37,31), (153,-118,1439,24,18),
          (145,-121,1392,.5,.5)], "Fringe")
    lock([(35,-121,1582,19,18), (12,-164,1544,45,41),
          (-18,-184,1481,44,33), (-25,-184,1437,20,16),
          (-14,-183,1405,.5,.5)], "Fringe")
    lock([(47,-129,1587,14,16), (-28,-157,1559,37,32),
          (-89,-159,1507,52,37), (-136,-138,1454,37,31),
          (-201,-94,1443,1,1)], "Fringe")
    lock([(-28,-175,1573,1,1), (-57,-194,1530,15,8),
          (-96,-192,1483,20,9), (-144,-164,1451,12,8),
          (-192,-113,1441,.8,.8)], "Fringe", "teal")


def phones():
    # The band passes below the crest with two brushed metal hinge clips.
    arc = [(206*sin(a), -9, 1397+211*cos(a), 12., 27.)
           for a in [i*pi/28 for i in range(-14,15)]]
    sweep(arc, "trim", "Head", power=.62)
    sweep([(x*1.042, y, 1397+(z-1397)*1.045, 9., 26.)
           for x,y,z,_,_ in arc], "pearl", "Head", power=.65)
    for s, _ in LIMBS:
        normal = V((s*.961,-.276,0)).normalized()
        center = V((s*177, -31, 1394))
        for a, b, r, mat in [(0,38,77,"trim"), (27,51,74,"silver"), (42,61,69,"pearl"),
                             (56,65,53,"trim"), (62,66,49,"neon"), (64,69,45,"pearl")]:
            sweep([(*(center+t*normal), radius) for t,radius in
                   ((a,r*.9), (blend(a,b,.28),r), (blend(a,b,.75),r), (b,r*.9))],
                  mat, "Head", Z, n=24)
        panel((s*201, -9, 1487), 62, 27, 30, 5, "silver", "Head", normal)
        feather(center+normal*73, 38, "Head", normal, s)


def comet(pos, radius, front, parent, flip=1):
    p = V(pos)
    axis = front.cross(Z)
    for j in (0,1):
        path = []
        for x,z,w in [(-2.55,-1.81-j*.54, .024), (-1.85,-.91-j*.54,.115),
                      (-.84,-.21-j*.46,.168), (.07,.1-j*.36,.17)]:
            f = p + axis * x*flip*radius + Z * z*radius + front * (2.0-j)
            path.append((*f, w*radius, w*.82*radius))
        sweep(path, "gold", parent, front, steps=3)
    star(p+front*4., radius, parent, front, radians(-8*flip))


def torso():
    def stretch(p):
        high = fade(993, 1090, p.z)
        low = 1-fade(905, 980, p.z)
        return {"Chest":high, "Spine":1.-high-low, "Hips":low}
    # Athletic base layer and short hip-length zip jacket.
    loft([(846,127,83), (914,121,85), (942,124,90), (998,118,87),
          (1090,141,95), (1148,157,98), (1176,119,76), (1198,67,58)],
         "suit", stretch, 20)
    sweep([(-76,-87,1134,10,4), (0,-95,1075,12,5),
           (76,-87,1134,10,4)], "jacket", "Chest", n=6)
    loft([(865,135,92), (869,142,99), (875,144,101),
          (903,140,99), (910,134,95)], "hem", "Hips", 28, .7)
    panel((0,-99,887), 88, 47, 16, 8, "silver", "Hips")
    panel((0,-108,887), 61, 31, 12, 5, "ocean", "Hips")
    panel((0,-115,887), 27, 5, 4, 2, "neon", "Hips")
    for s,side in LIMBS:
        # Continuous outer shell, folded hem, dark lining and zipper.
        def wrap(prof,mat,bone,steps=15,inside=False):
            rows = []
            for z,a,b,start in prof:
                rows.append([V((s*a*sin(t), -b*cos(t), z))
                             for t in [start + (pi-start)*j/steps for j in range(steps+1)]])
            sheet(rows, -s*X if inside else s*X, mat, bone)
            return rows
        coat = [(896,146,108,.58), (905,155,111,.53), (930,166,115,.45),
                (953,164,112,.36), (973,173,115,.28), (1034,149,110,.28),
                (1104,176,119,.29), (1158,180,108,.32), (1192,138,97,.39)]
        shell = wrap(coat,"jacket",stretch)
        liner = wrap([(z,a-14,b-14,start) for z,a,b,start in coat], "shade",stretch,inside=True)
        sheet([shell[0],liner[0]], -Z,"shade",stretch)
        sheet([[row[0] for row in shell],[row[0] for row in liner]], -s*X,"shade",stretch)
        wrap([(894,151,112,.54), (902,159,116,.52), (936,172,120,.43),
              (940,167,118,.43)], "glove",stretch)
        sweep([(*row[0], 8., 8.) for row in shell], "neon", stretch, steps=2)
        panel((s*58,-112,948),15,27,9,4,"silver",stretch)
        panel((s*58,-117,945),7,14,4,2,"ice",stretch)
        sweep([(s*81,-103,956,7), (s*109,-90,949,7), (s*140,-68,938,8)],
              "suit", stretch)
        # Harness wraps over the seam and connects to both pack anchors.
        sweep([(s*151,-62,967,9,7), (s*143,-85,1037,19,10),
               (s*129,-97,1125,24,13), (s*120,-67,1184,24,12),
               (s*120,17,1197,25,13), (s*120,79,1164,23,13),
               (s*114,111,1010,20,12)], "ocean",stretch,X,10,2,.55)
        panel((s*133,-112,1114), 41, 43, 15, 6, "gold", "Chest")
        panel((s*133,-121,1114), 28, 21, 6, 3, "trim", "Chest")
        panel((s*133,-125,1112), 23, 14, 5, 2, "gold", "Chest")
        if s == 1:
            comet((88,-118,1118), 23, -Y, "Chest")
        # Split stand collar showing the top of the jersey.
        rim = wrap([(1164,113,104,.49), (1188,143,119,.49), (1227,149,122,.52),
                    (1251,155,128,.52), (1259,151,124,.52)], "scarf", "Chest")
        inside = wrap([(1164,100,95,.51), (1188,129,106,.49), (1227,134,110,.52),
                       (1251,139,115,.52), (1259,141,117,.52)], "fold", "Chest",inside=True)
        sheet([rim[-1],inside[-1]], Z, "light","Chest")
        sheet([[row[0] for row in rim],[row[0] for row in inside]], -s*X,"light","Chest")
        tube(rim[-1], 4., "light", "Chest", Z, n=6)
        sweep([(*row[0],7,9) for row in rim], "neon", "Chest", steps=2)
    # Loose tail has two weighted segments and a narrow second fold below it.
    tail = joint("Scarf","ScarfTip", lambda p:fade(146,259,p.x))
    scarf = [(56,92,1221,27,12), (127,146,1241,32,12), (184,201,1235,41,9),
             (245,240,1196,40,10), (312,271,1181,26,9), (381,275,1131,1,1)]
    sweep(scarf,"scarf",tail,Y,12,4,.76)
    sweep([(x,y-13,z-9,w*.69,d*.64) for x,y,z,w,d in scarf],
          "fold",tail,Y,8,3,.76)


def backpack():
    b = "Backpack"
    panel((0,135,1036), 273,294,116, 65,"trim",b,Y,6)
    panel((0,176,1036), 257,287,96, 62,"ocean",b,Y,6)
    panel((0,206,1041), 235,264,60, 56,"azure",b,Y,6)
    panel((0,235,1039), 206,221,30, 34,"trim",b,Y,5)
    panel((0,246,1042), 192,207,26, 32,"pearl",b,Y,5)
    panel((0,211,1164), 131,40,27, 14,"silver",b,Y)
    panel((0,225,1166), 92,14,9, 6,"neon",b,Y)
    panel((0,232,931), 126,58,53, 18,"ocean",b,Y)
    panel((0,259,937), 84,23,9, 9,"neon",b,Y)
    panel((0,264,937), 54,9,5, 4,"ice",b,Y)
    comet((-34,261,1085), 40,Y,b)
    for s,side in LIMBS:
        for z in (973,1115):
            ball((s*74,259,z), (5,3,5), "silver", b, 8, 4)
        panel((s*135,170,984), 79,136,83, 36, "ocean",b,Y,5)
        panel((s*148,206,988), 54,99,22, 25, "silver",b,Y,4)
        panel((s*149,218,990), 31,72,11, 15, "gold",b,Y,4)
        panel((s*171,164,976), 52,73,19, 24, "neon",b,X*s,4)
        wing = "Wing"+side
        outline = [(-83,-46),(-74,-12),(-60,30),(18,59),(75,98),(88,99),
                   (90,82),(84,54),(53,18),(56,-8),(41,-35),(15,-57),
                   (-25,-73),(-67,-78)]
        # Local up = Z, local screen-right = -X on the rear shield.
        for shape, size, y, thick, tone in [
            (outline,1.04,168,46,"trim"), (outline,.97,182,43,"neon"),
            (outline[:8]+[(20,-2),(-12,-16),(-32,-54),(-63,-73),(-76,-67)],
             1.,197,35,"pearl")]:
            plaque((s*208,y,1096), [(-s*x*size,z*size) for x,z in shape],
                   thick,9,tone,wing,Y)


def arm(s, side):
    upper, lower, hand = [name+side for name in ("UpperArm","LowerArm","Hand")]
    elbow = joint(upper,lower,lambda p:fade(1001,920,p.z))
    shoulder = joint("Shoulder"+side,upper,lambda p:fade(127,215,abs(p.x)))
    wrist = joint(lower,hand,lambda p:fade(823,766,p.z))
    def sleeve(rows, mat, bone, n=14, power=1.):
        sweep([(s*x,y,z,a,d) for x,y,z,a,d in rows], mat,bone,Y,n,1,power)
    # Gusset and sleeve cuff molded around the arm rather than aligned to gravity.
    ball((s*173,1,1130), (75,82,72),"blue",shoulder,16,10)
    sleeve([(173,0,1178,54,62),(188,0,1163,64,81),(206,0,1116,68,83),
            (212,1,1095,67,79),(214,3,1069,69,77),(222,3,1044,74,77),
            (233,4,1012,70,72),(242,6,989,59,65)],"jacket",upper)
    sleeve([(161,-1,1191,42,52),(171,-1,1183,57,68),(193,-2,1151,67,82),
            (208,-2,1113,68,85),(212,-2,1098,68,84),(214,-2,1092,68,82)],
           "blue",upper)
    sleeve([(210,-2,1103,68,84),(212,-2,1098,70,86),(214,-2,1092,68,82)],
           "piping",upper)
    sleeve([(220,3,1047,66,78),(222,3,1045,78,83),(225,3,1039,79,85),
            (241,5,997,79,86),(245,5,990,75,82),(247,6,986,60,65)],
           "glove",upper)
    sleeve([(243,5,998,59,61),(251,6,972,60,60),(254,6,966,52,53)],"dark",elbow)
    sleeve([(240,5,1011,41,43),(248,8,986,45,48),(255,8,962,48,48),
            (264,4,930,45,46),(277,-4,895,43,43),(289,-14,842,37,37),
            (300,-24,777,34,34)],"skin",elbow)
    sleeve([(285,-14,856,42,44),(293,-19,836,44,45),(301,-24,794,43,46),
            (302,-28,782,45,46)],"dark",wrist)
    sleeve([(289,-15,846,41,43),(291,-16,842,51,53),(294,-19,838,54,55),
            (304,-24,803,54,56),(304,-24,798,50,53),(304,-25,794,43,47)],
           "glove",wrist)
    # Palm pad, white half-finger glove, curled exposed fingertips and thumb.
    sleeve([(298,-26,804,41,43),(300,-33,787,52,47),(299,-42,758,61,50),
            (295,-49,721,59,47),(292,-48,710,48,41)],"glove",hand,14,.74)
    ball((s*278,-23,738),(44,40,44),"suit",hand)
    norm=V((s*.58,-.82,.09)).normalized()
    panel((s*331,-78,769), 64, 37, 16, 8, "ocean",hand,norm)
    panel((s*336,-86,770), 44, 19, 8, 5, "neon",hand,norm)
    for j in range(4):
        pos=257+j*26
        dz=[7,0,3,12][j]
        sleeve([(pos,-54,741+dz,16,26),(pos,-59,720+dz,16,24),
                (pos-3,-56,710+dz,15,21)],"suit",hand,9,.76)
        sleeve([(pos-2,-55,720+dz,13,19),(pos-3,-53,703+dz,14,17),
                (pos-5,-43,690+dz,13,15),(pos-8,-21,692+dz,12,12),
                (pos-9,-15,699+dz,6,8)],"skin",hand,9)
    sweep([(s*263,-46,767,22),(s*242,-61,752,25),(s*242,-72,731,20)],
          "glove",hand,Y,10,2)
    sweep([(s*246,-63,742,19),(s*245,-77,729,19),(s*258,-83,717,14),
           (s*263,-83,716,6)],"skin",hand,Y,10,2)


def leg(s,side):
    upper, lower = "UpperLeg"+side, "LowerLeg"+side
    knee = joint(upper,lower,lambda p:fade(557,425,p.z))
    hip = joint("Hips",upper,lambda p:fade(866,725,p.z))
    def band(rows,mat,weights,n=18):
        loft([(z,r,d,x*s,y) for z,r,d,x,y in rows],mat,weights,n)
    band([(208,39,40,123,-8),(265,43,45,121,-12),(333,54,59,115,-14),
          (381,59,64,111,-19),(427,54,58,109,-35),(461,50,53,106,-40)],
         "skin",lower)
    band([(438,49,57,109,-38),(441,56,61,109,-38),(450,58,62,108,-41),
          (481,56,61,105,-45),(503,57,62,104,-42),(573,64,70,99,-33),
          (658,67,75,94,-23)],"dark",knee)
    trousers = [(593,96,114,110,-29),(616,100,116,109,-28),
                (664,95,112,102,-21),(732,88,109,91,-12),
                (784,81,106,84,-5),(820,78,103,79,0),(873,70,96,74,0)]
    band(trousers,"suit",hip,24)
    band([(587,91,108,111,-30),(589,98,116,111,-30),(598,100,117,110,-29),
          (619,101,118,108,-27),(623,98,116,108,-27)],"hem",upper,24)
    # The chevrons follow the tapered leg surface front and back.
    def stripe(tone, points, bone):
        rows=[]
        for z,a,b in points:
            for lo,hi in zip(trousers,trousers[1:]):
                if z<=hi[0]:
                    t=sat((z-lo[0])/(hi[0]-lo[0]))
                    r,d,x,y = [blend(lo[k],hi[k],t) for k in (1,2,3,4)]
                    r += 4 if z<625 else 2
                    d += 4 if z<625 else 2
                    rows.append([V((s*(x+r*cos(u)), y+d*sin(u), z))
                                 for u in [blend(a,b,i/12) for i in range(13)]])
                    break
        sheet(rows,s*X,tone,bone)
    for sign in (1,-1):
        stripe("neon",[(595,.93*sign,1.0*sign),(623,.88*sign,1.13*sign),
                       (727,.53*sign,.86*sign),(745,.53*sign,.81*sign)],hip)
        stripe("jacket",[(702,.0, .29*sign),(729,.0,.97*sign),
                         (755,.55*sign,1.07*sign),(775,.94*sign,1.09*sign)],hip)
        stripe("scarf",[(769,.0,.1*sign),(809,.0,.92*sign),
                        (858,.67*sign,1.0*sign),(873,.68*sign,1.03*sign)],hip)


def sneaker(s,side):
    foot, toe = "Foot"+side,"Toe"+side
    ankle = joint("LowerLeg"+side,foot,lambda p:fade(225,128,p.z))
    sole = joint(foot,toe,lambda p:fade(-55,-139,p.y))
    cx=126*s
    def layers(seq,mat,bone=sole,power=.74):
        loft([(z,a,b,cx,y) for z,a,b,y in seq],mat,bone,24,power)
    # Sculpted sole, rubber toe bumper, instep and folded ankle collar.
    layers([(3,99,154,-44),(5,107,162,-44),(13,110,166,-44),
            (31,109,165,-44),(40,106,160,-44)],"trim")
    # Raised rubber treads and an inset star are visible during heel recovery.
    for y,width in ((-176,104),(-150,145),(-122,169),(-94,173),(45,158),(74,128)):
        panel((cx,y,2.5),width,17,5,6,"ocean",sole,-Z,2,Y)
    panel((cx,-26,3),110,105,5,24,"ocean",sole,-Z,3,Y)
    plaque((cx,-26,2.1),[(sin(i*pi/5)*(22 if i%2 else 42),
                          cos(i*pi/5)*(22 if i%2 else 42)) for i in range(10)],
           4,.95,"piping",sole,-Z,Y)
    layers([(17,107,162,-44),(24,112,166,-44),(53,111,165,-44),
            (64,106,161,-44),(72,101,157,-44)],"pearl")
    layers([(55,100,152,-45),(75,103,155,-44),(99,101,152,-41),
            (118,97,143,-37),(134,87,121,-27),(145,81,98,-10),
            (168,83,94,0),(200,79,83,3)],"ocean")
    layers([(4,56,33,-180),(9,62,35,-180),(45,55,35,-179),
            (55,48,31,-179)],"azure")
    layers([(64,88,67,-133),(81,95,71,-130),(108,90,65,-126),
            (122,84,59,-122),(130,73,46,-115),(132,62,39,-114)],"pearl")
    layers([(148,78,81,0),(185,83,86,0),(218,84,91,6),
            (248,83,83,10),(257,73,79,10)],"pearl",foot)
    layers([(248,72,76,9),(264,68,69,8),(267,56,61,7),
            (294,49,53,4)],"dark",ankle)
    panel((cx,-69,219), 118,139,46,28,"ocean",foot)
    panel((cx,-91,237), 68,77,21,13,"pearl",foot)
    panel((cx,95,183), 48,87,24,13,"ocean",foot,Y)
    panel((cx,108,184), 23,58,9,7,"neon",foot,Y)
    panel((cx,114,184), 8,37,5,3,"ice",foot,Y)
    arch=[(-96,-105,73,32,9),(-81,-110,110,34,10),(-51,-113,149,36,11),
          (0,-113,161,37,11),(51,-113,149,36,11),(81,-110,110,34,10),
          (96,-105,73,32,9)]
    sweep([(cx+x,y,z,h,w) for x,y,z,w,h in arch],"azure",sole,Y,12,2,.78)
    sweep([(cx+x,y-16,z+7,6,10) for x,y,z,w,h in arch],"pearl",sole,Y,9,2)
    star((cx,-141,178),31,sole, V((0,-1,.33)).normalized())
    for k in (-1,1):
        n=V((k,-.31,0)).normalized()
        feather(V((cx+81*k,-6,193)),54,foot,n,-k)


def studio():
    scene = bpy.context.scene
    scene.world = bpy.data.worlds.new("Sky")
    scene.world.color = (.155, .272, .51)
    scene.view_settings.view_transform = 'Standard'
    scene.render.engine = "BLENDER_WORKBENCH"
    shading = scene.display.shading
    shading.light = "STUDIO"
    shading.color_type = "VERTEX"
    shading.background_type = "WORLD"
    shading.show_cavity = True
    shading.cavity_type = "BOTH"
    shading.curvature_ridge_factor = .57
    shading.curvature_valley_factor = .78
    shading.show_specular_highlight = False
    scene.display.render_aa = '8'
    scene.render.resolution_x = 860
    scene.render.resolution_y = 1200
    scene.render.resolution_percentage = 100
    cam = bpy.data.objects.new("Review", bpy.data.cameras.new("Character Camera"))
    scene.collection.objects.link(cam)
    scene.camera = cam
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = 1.93
    return cam


def look(cam, direction, height=.86):
    offset = V(direction).normalized()*4
    cam.location = V((0,0,height)) + offset
    cam.rotation_euler = (-offset).to_track_quat('-Z', 'Y').to_euler()


def stills(cam):
    CHECK.mkdir(exist_ok=True, parents=True)
    sc = bpy.context.scene
    for key, direction in (("front", (.07, -1, .075)), ("back", (-.15, 1, .1)),
                           ("three", (.88, -1, .12))):
        if "--portrait" in OPTIONS:
            sc.render.resolution_y = 820
            cam.data.ortho_scale = .615
        look(cam, direction, 1.478 if "--portrait" in OPTIONS else .86)
        sc.render.filepath = str(CHECK / (key+".png"))
        bpy.ops.render.render(write_still=True)


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version = 0
    scene = bpy.context.scene
    scene.render.fps = 60
    scene.frame_start, scene.frame_end = 1, 240
    rig = make_rig()
    portrait()
    hairstyle()
    phones()
    torso()
    backpack()
    loft([(751,51,66),(767,96,81),(781,143,94),(826,149,100),
          (866,136,99),(882,124,86)], "suit","Hips",24)
    for s,side in LIMBS:
        arm(s,side)
        leg(s,side)
        sneaker(s,side)
    bind_mesh(rig)
    cam = studio()
    look(cam, (.55, -1, .05))
    if "--lookdev" not in OPTIONS:
        from nova_motion import animate
        animate(rig)
        OUT.mkdir(exist_ok=True, parents=True)
        bpy.ops.wm.save_as_mainfile(filepath=str(OUT / 'Nova.blend'), compress=True,copy=True)
        bpy.ops.export_scene.fbx(
            filepath=str(OUT / 'Nova.fbx'), use_selection=True,
            object_types={'MESH', 'ARMATURE'}, axis_forward='-Z', axis_up='Y',
            apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
            add_leaf_bones=False, colors_type='SRGB', use_mesh_modifiers=True,
            use_triangles=True, bake_anim=True, bake_anim_use_nla_strips=False,
            bake_anim_use_all_actions=True, bake_anim_use_all_bones=True,
            bake_anim_force_startend_keying=True, bake_anim_step=1.,
            bake_anim_simplify_factor=.15, path_mode='STRIP')
    if "--lookdev" in OPTIONS or "--review" in OPTIONS:
        stills(cam)


if __name__ == "__main__":
    main()
