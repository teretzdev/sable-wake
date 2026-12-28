"""Small GLB 2.0 writer and mesh builder. No external 3D dependencies."""
import json
import math
import struct
import numpy as np


def srgb_to_linear(hex_color):
    h = hex_color.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4))
    f = lambda c: c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
    return [f(r), f(g), f(b)]


def normalize(v):
    l = math.sqrt(sum(c * c for c in v))
    if l < 1e-9:
        return (0.0, 1.0, 0.0)
    return tuple(c / l for c in v)


def cross(a, b):
    return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def sub(a, b):
    return (a[0] - b[0], a[1] - b[1], a[2] - b[2])


def rot_y(p, center, yaw):
    if not yaw:
        return p
    c, s = math.cos(yaw), math.sin(yaw)
    x, z = p[0] - center[0], p[2] - center[2]
    return (center[0] + x * c + z * s, p[1], center[2] - x * s + z * c)


def yaw_quat(yaw):
    return [0.0, math.sin(yaw / 2.0), 0.0, math.cos(yaw / 2.0)]


class MaterialLib:
    def __init__(self, manager):
        self.m = manager
        self.cache = {}

    def pbr(self, name, color, rough=0.8, metal=0.0, emissive=None, emissive_strength=1.0,
            alpha=1.0, tex=None, emissive_tex=None, unlit=False, double=False):
        if name in self.cache:
            return self.cache[name]
        mat = {
            "name": name,
            "pbrMetallicRoughness": {
                "baseColorFactor": srgb_to_linear(color) + [alpha],
                "metallicFactor": metal,
                "roughnessFactor": rough,
            },
            "doubleSided": bool(double),
        }
        if tex is not None:
            mat["pbrMetallicRoughness"]["baseColorTexture"] = {"index": tex}
        if emissive is not None:
            mat["emissiveFactor"] = srgb_to_linear(emissive)
        elif emissive_tex is not None:
            mat["emissiveFactor"] = [1.0, 1.0, 1.0]
        if emissive_tex is not None:
            mat["emissiveTexture"] = {"index": emissive_tex}
        if emissive_strength != 1.0:
            mat.setdefault("extensions", {})["KHR_materials_emissive_strength"] = {"emissiveStrength": emissive_strength}
            self.m.extensions.add("KHR_materials_emissive_strength")
        if alpha < 1.0:
            mat["alphaMode"] = "BLEND"
        if unlit:
            mat.setdefault("extensions", {})["KHR_materials_unlit"] = {}
            self.m.extensions.add("KHR_materials_unlit")
        idx = self.m.add_material(mat)
        self.cache[name] = idx
        return idx

    def neon(self, name, color, strength=2.4):
        return self.pbr(name, color, rough=0.35, emissive=color, emissive_strength=strength)

    def unlit_texture(self, name, tex, alpha_blend=False):
        if name in self.cache:
            return self.cache[name]
        mat = {
            "name": name,
            "pbrMetallicRoughness": {
                "baseColorTexture": {"index": tex},
                "metallicFactor": 0.0,
                "roughnessFactor": 1.0,
            },
            "doubleSided": True,
            "extensions": {"KHR_materials_unlit": {}},
        }
        if alpha_blend:
            mat["alphaMode"] = "BLEND"
        self.m.extensions.add("KHR_materials_unlit")
        idx = self.m.add_material(mat)
        self.cache[name] = idx
        return idx

    def facade(self, name, tex, emissive_strength=1.25, tint=None, rough=0.65, metal=0.15):
        if name in self.cache:
            return self.cache[name]
        mat = {
            "name": name,
            "pbrMetallicRoughness": {
                "baseColorTexture": {"index": tex},
                "metallicFactor": metal,
                "roughnessFactor": rough,
            },
            "emissiveTexture": {"index": tex},
            "emissiveFactor": [1.0, 1.0, 1.0],
        }
        if tint:
            mat["pbrMetallicRoughness"]["baseColorFactor"] = srgb_to_linear(tint) + [1.0]
        if emissive_strength != 1.0:
            mat.setdefault("extensions", {})["KHR_materials_emissive_strength"] = {"emissiveStrength": emissive_strength}
            self.m.extensions.add("KHR_materials_emissive_strength")
        idx = self.m.add_material(mat)
        self.cache[name] = idx
        return idx


class GLB:
    def __init__(self):
        self.materials = []
        self.material_index = {}
        self.samplers = []
        self.sampler_index = {}
        self.images = []
        self.textures = []
        self.texture_index = {}
        self.meshes = []
        self.nodes = []
        self.accessors = []
        self.bufferViews = []
        self.bin = bytearray()
        self.extensions = set()
        self.texture_counter = 0

    def add_material(self, mat):
        idx = len(self.materials)
        self.materials.append(mat)
        return idx

    def _add_view(self, data, target=None):
        while len(self.bin) % 4:
            self.bin.append(0)
        offset = len(self.bin)
        self.bin.extend(data)
        view = {"buffer": 0, "byteOffset": offset, "byteLength": len(data)}
        if target is not None:
            view["target"] = target
        self.bufferViews.append(view)
        return len(self.bufferViews) - 1

    def add_texture(self, name, png_bytes, wrap="repeat"):
        if name in self.texture_index:
            return self.texture_index[name]
        if wrap not in self.sampler_index:
            self.sampler_index[wrap] = len(self.samplers)
            if wrap == "repeat":
                self.samplers.append({"magFilter": 9729, "minFilter": 9987, "wrapS": 10497, "wrapT": 10497})
            else:
                self.samplers.append({"magFilter": 9729, "minFilter": 9987, "wrapS": 33071, "wrapT": 33071})
        bv = self._add_view(png_bytes)
        self.images.append({"name": name, "mimeType": "image/png", "bufferView": bv})
        image_idx = len(self.images) - 1
        self.textures.append({"name": name, "sampler": self.sampler_index[wrap], "source": image_idx})
        idx = len(self.textures) - 1
        self.texture_index[name] = idx
        return idx

    def _add_accessor(self, arr, component_type, type_, target, count=None, minmax=False):
        view = self._add_view(arr.tobytes(), target)
        acc = {
            "bufferView": view,
            "componentType": component_type,
            "count": int(count if count is not None else len(arr)),
            "type": type_,
        }
        if minmax:
            acc["min"] = [float(x) for x in arr.min(axis=0)]
            acc["max"] = [float(x) for x in arr.max(axis=0)]
        self.accessors.append(acc)
        return len(self.accessors) - 1

    def make_mesh(self, mb):
        prims = []
        for mat_idx, pr in mb.prims.items():
            if not pr["i"]:
                continue
            pos = np.asarray(pr["p"], dtype="<f4").reshape(-1, 3)
            nrm = np.asarray(pr["n"], dtype="<f4").reshape(-1, 3)
            uv = np.asarray(pr["uv"], dtype="<f4").reshape(-1, 2)
            idxs = np.asarray(pr["i"], dtype="<u4")
            attrs = {
                "POSITION": self._add_accessor(pos, 5126, "VEC3", 34962, minmax=True),
                "NORMAL": self._add_accessor(nrm, 5126, "VEC3", 34962),
                "TEXCOORD_0": self._add_accessor(uv, 5126, "VEC2", 34962),
            }
            ia = self._add_accessor(idxs, 5125, "SCALAR", 34963, count=len(idxs))
            prims.append({"attributes": attrs, "indices": ia, "material": mat_idx, "mode": 4})
        mesh = {"name": mb.name, "primitives": prims}
        self.meshes.append(mesh)
        return len(self.meshes) - 1

    def new_node(self, name, translation=None, rotation=None, extras=None, mesh=None):
        node = {"name": name}
        if translation is not None:
            node["translation"] = [float(v) for v in translation]
        if rotation is not None:
            node["rotation"] = [float(v) for v in rotation]
        if extras is not None:
            node["extras"] = extras
        if mesh is not None:
            node["mesh"] = mesh
        idx = len(self.nodes)
        self.nodes.append(node)
        return idx

    def save(self, path, scene_name="Sablewake"):
        gltf = {
            "asset": {"version": "2.0", "generator": "Sablewake city builder (Freebuff)"},
            "scene": 0,
            "scenes": [{"name": scene_name, "nodes": []}],
            "nodes": self.nodes,
            "meshes": self.meshes,
            "materials": self.materials,
            "accessors": self.accessors,
            "bufferViews": self.bufferViews,
            "buffers": [{"byteLength": len(self.bin)}],
            "samplers": self.samplers,
            "images": self.images,
            "textures": self.textures,
        }
        if self.extensions:
            gltf["extensionsUsed"] = sorted(self.extensions)
        roots = [i for i, n in enumerate(self.nodes) if n.get("_root")]
        for n in self.nodes:
            n.pop("_root", None)
        gltf["scenes"][0]["nodes"] = roots
        js = json.dumps(gltf, separators=(",", ":")).encode("utf-8")
        js += b" " * ((4 - len(js) % 4) % 4)
        bn = bytes(self.bin) + b"\x00" * ((4 - len(self.bin) % 4) % 4)
        total = 12 + 8 + len(js) + 8 + len(bn)
        with open(path, "wb") as f:
            f.write(struct.pack("<4sII", b"glTF", 2, total))
            f.write(struct.pack("<I4s", len(js), b"JSON"))
            f.write(js)
            f.write(struct.pack("<I4s", len(bn), b"BIN\x00"))
            f.write(bn)
        return total


class MeshBuilder:
    def __init__(self, name="mesh"):
        self.name = name
        self.prims = {}

    def _prim(self, mat):
        return self.prims.setdefault(int(mat), {"p": [], "n": [], "uv": [], "i": []})

    def vertex(self, mat, p, n, uv=(0.0, 0.0)):
        pr = self._prim(mat)
        idx = len(pr["p"])
        pr["p"].append((float(p[0]), float(p[1]), float(p[2])))
        pr["n"].append((float(n[0]), float(n[1]), float(n[2])))
        pr["uv"].append((float(uv[0]), float(uv[1])))
        return idx

    def tri(self, mat, p0, p1, p2, normals=None, uvs=None):
        pr = self._prim(mat)
        if normals is None:
            n = normalize(cross(sub(p1, p0), sub(p2, p0)))
            normals = [n, n, n]
        if uvs is None:
            uvs = [(0, 0), (1, 0), (0.5, 1)]
        base = len(pr["p"])
        for p, n, uv in zip((p0, p1, p2), normals, uvs):
            self.vertex(mat, p, n, uv)
        pr["i"].extend([base, base + 1, base + 2])

    def quad(self, mat, p0, p1, p2, p3, normal=None, uvs=None):
        """Counter-clockwise quad seen from the front. p0=bottom-left, p1=bottom-right, p2=top-right, p3=top-left."""
        pr = self._prim(mat)
        if normal is None:
            normal = normalize(cross(sub(p1, p0), sub(p2, p0)))
        if uvs is None:
            uvs = [(0, 1), (1, 1), (1, 0), (0, 0)]
        base = len(pr["p"])
        for p, uv in zip((p0, p1, p2, p3), uvs):
            self.vertex(mat, p, normal, uv)
        pr["i"].extend([base, base + 1, base + 2, base, base + 2, base + 3])

    def quad_auto(self, mat, p0, p1, p2, p3, uvs=None):
        self.quad(mat, p0, p1, p2, p3, uvs=uvs)

    def box(self, mat, cx, cy, cz, sx, sy, sz, yaw=0.0, skip_bottom=False, top_mat=None):
        """Axis-aligned box. (cx,cy,cz) is the center; size is full extents. yaw rotates around Y."""
        hx, hy, hz = sx / 2.0, sy / 2.0, sz / 2.0
        c = (cx, cy, cz)

        def P(x, y, z):
            return rot_y((cx + x * hx, cy + y * hy, cz + z * hz), c, yaw)

        def N(n):
            if not yaw:
                return n
            cs, sn = math.cos(yaw), math.sin(yaw)
            return (n[0] * cs + n[2] * sn, n[1], -n[0] * sn + n[2] * cs)

        faces = [
            # (p0,p1,p2,p3, normal, uv)
            (P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), N((0, 0, 1)), [(0, sz), (sx, sz), (sx, 0), (0, 0)]),
            (P(1, -1, -1), P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), N((0, 0, -1)), [(0, sz), (sx, sz), (sx, 0), (0, 0)]),
            (P(1, -1, 1), P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), N((1, 0, 0)), [(0, sz), (sx, sz), (sx, 0), (0, 0)]),
            (P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), N((-1, 0, 0)), [(0, sz), (sx, sz), (sx, 0), (0, 0)]),
            (P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), P(-1, 1, -1), N((0, 1, 0)), [(0, 0), (sx, 0), (sx, sz), (0, sz)]),
        ]
        if not skip_bottom:
            faces.append((P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), P(-1, -1, 1), N((0, -1, 0)), [(0, 0), (sx, 0), (sx, sz), (0, sz)]))
        for p0, p1, p2, p3, n, uvs in faces:
            is_top = n[1] > 0.9
            m = top_mat if (is_top and top_mat is not None) else mat
            self.quad(m, p0, p1, p2, p3, normal=n, uvs=uvs)

    def box_geom(self, mat, cx, cy, cz, sx, sy, sz, yaw=0.0):
        """Untextured-scale box: useful for colored props, UVs are simple 0..1 per face."""
        hx, hy, hz = sx / 2.0, sy / 2.0, sz / 2.0
        c = (cx, cy, cz)

        def P(x, y, z):
            return rot_y((cx + x * hx, cy + y * hy, cz + z * hz), c, yaw)

        def N(n):
            if not yaw:
                return n
            cs, sn = math.cos(yaw), math.sin(yaw)
            return (n[0] * cs + n[2] * sn, n[1], -n[0] * sn + n[2] * cs)

        F = [
            (P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), N((0, 0, 1))),
            (P(1, -1, -1), P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), N((0, 0, -1))),
            (P(1, -1, 1), P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), N((1, 0, 0))),
            (P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), N((-1, 0, 0))),
            (P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), P(-1, 1, -1), N((0, 1, 0))),
            (P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), P(-1, -1, 1), N((0, -1, 0))),
        ]
        for p0, p1, p2, p3, n in F:
            self.quad(mat, p0, p1, p2, p3, normal=n)

    def box_uv(self, mat, cx, y0, cz, sx, sy, sz, yaw=0.0, top_mat=None, bottom=False, skip_top=False):
        """Like box(), but (cx,y0,cz) is the middle of the bottom face and side UVs use local meters."""
        hx, hy, hz = sx / 2.0, sy / 2.0, sz / 2.0
        cy = y0 + hy
        c = (cx, cy, cz)

        def P(x, y, z):
            return rot_y((cx + x * hx, cy + y * hy, cz + z * hz), c, yaw)

        def N(n):
            if not yaw:
                return n
            cs, sn = math.cos(yaw), math.sin(yaw)
            return (n[0] * cs + n[2] * sn, n[1], -n[0] * sn + n[2] * cs)

        F = [
            (P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), N((0, 0, 1)), False),
            (P(1, -1, -1), P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), N((0, 0, -1)), False),
            (P(1, -1, 1), P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), N((1, 0, 0)), False),
            (P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), N((-1, 0, 0)), False),
            (P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), P(-1, 1, -1), N((0, 1, 0)), True),
            (P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), P(-1, -1, 1), N((0, -1, 0)), True),
        ]
        for p0, p1, p2, p3, n, horizontal in F:
            if horizontal and skip_top and n[1] > 0.9:
                continue
            if horizontal and not bottom and n[1] < -0.9:
                continue
            if horizontal:
                m = top_mat if n[1] > 0.9 and top_mat is not None else mat
                uvs = [(0, 0), (sx, 0), (sx, sz), (0, sz)]
            else:
                m = mat
                if abs(n[2]) > 0.5:
                    uvs = [(0, sy), (sx, sy), (sx, 0), (0, 0)]
                else:
                    uvs = [(0, sy), (sz, sy), (sz, 0), (0, 0)]
            self.quad(m, p0, p1, p2, p3, normal=n, uvs=uvs)

    def facade_box(self, mat, cx, y0, cz, sx, sy, sz, yaw=0.0, tile_w=16.0, tile_h=16.0, roof_mat=None):
        """Box with facade UVs tiled in meters so window textures repeat naturally."""
        hx, hy, hz = sx / 2.0, sy / 2.0, sz / 2.0
        cy = y0 + hy
        c = (cx, cy, cz)

        def P(x, y, z):
            return rot_y((cx + x * hx, cy + y * hy, cz + z * hz), c, yaw)

        def N(n):
            if not yaw:
                return n
            cs, sn = math.cos(yaw), math.sin(yaw)
            return (n[0] * cs + n[2] * sn, n[1], -n[0] * sn + n[2] * cs)

        roof = roof_mat if roof_mat is not None else mat
        sides = [
            (P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), N((0, 0, 1)), sx),
            (P(1, -1, -1), P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), N((0, 0, -1)), sx),
            (P(1, -1, 1), P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), N((1, 0, 0)), sz),
            (P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), N((-1, 0, 0)), sz),
        ]
        for p0, p1, p2, p3, n, length in sides:
            u = max(1.0, round(length / tile_w))
            v = max(1.0, round(sy / tile_h))
            self.quad(mat, p0, p1, p2, p3, normal=n, uvs=[(0, v), (u, v), (u, 0), (0, 0)])
        self.quad(roof, P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), P(-1, 1, -1), normal=N((0, 1, 0)), uvs=[(0, 0), (1, 0), (1, 1), (0, 1)])

    def cylinder(self, mat, p0, p1, r0, r1=None, segments=8, caps=True):
        """Tapered cylinder between two arbitrary points."""
        if r1 is None:
            r1 = r0
        a = tuple(float(v) for v in p0)
        b = tuple(float(v) for v in p1)
        axis = normalize(sub(b, a))
        # pick a perpendicular basis
        up = (0.0, 1.0, 0.0) if abs(axis[1]) < 0.9 else (1.0, 0.0, 0.0)
        u = normalize(cross(axis, up))
        v = cross(axis, u)
        ring0, ring1 = [], []
        for i in range(segments):
            ang = 2 * math.pi * i / segments
            d = (u[0] * math.cos(ang) + v[0] * math.sin(ang), u[1] * math.cos(ang) + v[1] * math.sin(ang), u[2] * math.cos(ang) + v[2] * math.sin(ang))
            ring0.append((a[0] + d[0] * r0, a[1] + d[1] * r0, a[2] + d[2] * r0))
            ring1.append((b[0] + d[0] * r1, b[1] + d[1] * r1, b[2] + d[2] * r1))
        for i in range(segments):
            j = (i + 1) % segments
            n0 = normalize((ring0[i][0] - a[0], ring0[i][1] - a[1], ring0[i][2] - a[2]))
            n1 = normalize((ring0[j][0] - a[0], ring0[j][1] - a[1], ring0[j][2] - a[2]))
            pr = self._prim(mat)
            base = len(pr["p"])
            for p, n in ((ring0[i], n0), (ring0[j], n1), (ring1[j], n1), (ring1[i], n0)):
                self.vertex(mat, p, n, (0, 0))
            pr["i"].extend([base, base + 1, base + 2, base, base + 2, base + 3])
        if caps:
            for ring, n_sign, center in ((ring0, -1, a), (ring1, 1, b)):
                pr = self._prim(mat)
                base = len(pr["p"])
                n = (axis[0] * n_sign, axis[1] * n_sign, axis[2] * n_sign)
                for p in ring:
                    self.vertex(mat, p, n, (0, 0))
                for i in range(1, segments - 1):
                    if n_sign > 0:
                        pr["i"].extend([base, base + i, base + i + 1])
                    else:
                        pr["i"].extend([base, base + i + 1, base + i])

    def sphere(self, mat, center, radii, lat=6, lon=10, y_min=-1.0, y_max=1.0):
        cx, cy, cz = center
        rx, ry, rz = radii if isinstance(radii, (tuple, list)) else (radii, radii, radii)
        rings = []
        for i in range(lat + 1):
            t = i / lat
            y_frac = y_min + (y_max - y_min) * t
            # y_frac from -1..1; convert to angle
            ang = math.asin(max(-1.0, min(1.0, y_frac)))
            rad = math.cos(ang)
            yy = math.sin(ang)
            ring = []
            for j in range(lon):
                a = 2 * math.pi * j / lon
                x, z = math.cos(a) * rad, math.sin(a) * rad
                p = (cx + x * rx, cy + yy * ry, cz + z * rz)
                n = normalize((x / rx, yy / ry, z / rz))
                ring.append((p, n))
            rings.append(ring)
        for i in range(lat):
            for j in range(lon):
                j2 = (j + 1) % lon
                a, b = rings[i][j], rings[i][j2]
                d, c = rings[i + 1][j2], rings[i + 1][j]
                pr = self._prim(mat)
                base = len(pr["p"])
                for p, n in (a, b, d, c):
                    self.vertex(mat, p, n, (j / lon, 1 - i / lat))
                pr["i"].extend([base, base + 2, base + 1, base, base + 3, base + 2])

    def ribbon(self, mat, path, y, width, thickness=0.0, closed=False):
        """Flat road/track ribbon along an XZ polyline. path: list of (x,z). Top at y; extrude downward by thickness."""
        pts = list(path)
        n = len(pts)
        seg_count = n if closed else n - 1
        lefts, rights = [], []
        for i in range(n):
            if closed:
                a = pts[(i - 1) % n]
                b = pts[(i + 1) % n]
            else:
                a = pts[max(0, i - 1)]
                b = pts[min(n - 1, i + 1)]
            dx, dz = b[0] - a[0], b[1] - a[1]
            l = math.hypot(dx, dz) or 1.0
            nx, nz = -dz / l, dx / l
            lefts.append((pts[i][0] + nx * width / 2, pts[i][1] + nz * width / 2))
            rights.append((pts[i][0] - nx * width / 2, pts[i][1] - nz * width / 2))
        for i in range(seg_count):
            j = (i + 1) % n
            l0, r0, l1, r1 = lefts[i], rights[i], lefts[j], rights[j]
            # ensure top normal +Y: order right0 -> right1 -> left1 -> left0? check cross
            # For path heading +X: left=(x,-z?), let's rely on quad_auto and flip if normal is negative.
            p0 = (r0[0], y, r0[1]); p1 = (r1[0], y, r1[1]); p2 = (l1[0], y, l1[1]); p3 = (l0[0], y, l0[1])
            nrm = cross(sub(p1, p0), sub(p2, p0))
            if nrm[1] < 0:
                p0, p1, p2, p3 = p1, p0, p3, p2
            self.quad(mat, p0, p1, p2, p3, normal=(0, 1, 0))
            if thickness > 0:
                yb = y - thickness
                # side walls
                for (pa, pb) in (((r0[0], yb, r0[1]), (r1[0], yb, r1[1])), ((l1[0], yb, l1[1]), (l0[0], yb, l0[1]))):
                    pass
                # outer edges: right side and left side quads (ordered so normals face outward)
                self._wall(mat, (r1[0], y, r1[1]), (r0[0], y, r0[1]), yb)
                self._wall(mat, (l0[0], y, l0[1]), (l1[0], y, l1[1]), yb)

    def _wall(self, mat, top_a, top_b, yb, side=1):
        p0 = (top_a[0], yb, top_a[2]); p1 = (top_b[0], yb, top_b[2]); p2 = (top_b[0], top_a[1], top_b[2]); p3 = (top_a[0], top_a[1], top_a[2])
        nrm = normalize(cross(sub(p1, p0), sub(p2, p0)))
        # Check outward: use midpoint relative to ribbon center is hard; caller passes correct order for right/left
        # For right edge heading +X, top_b - top_a = +X, cross(+X, +Y) = +Z. Right edge when heading +X has normal -Z? We flip by side convention.
        # Simpler: caller passes right edge forward and left edge reversed; test and let quad normal follow order.
        self.quad(mat, p0, p1, p2, p3)

    def add_labels(self, label_fn, items):
        """items: list of dicts {text,x,y,z,w,h,facing,color,sub,style,tilt}"""
        for it in items:
            label_fn(self, **it)

    def vertex_count(self):
        return sum(len(pr["p"]) for pr in self.prims.values())
