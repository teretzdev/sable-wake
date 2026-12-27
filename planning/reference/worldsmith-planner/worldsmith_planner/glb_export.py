"""Dependency-free glTF 2.0 binary (.glb) export for WorldSmith planner scenes.

The planner ships without third-party dependencies, so this module writes real
.glb files (JSON chunk + BIN chunk, glTF 2.0) using only the standard library.
Coordinates are metres, Y is up, right-handed, as glTF requires.
"""

from __future__ import annotations

import hashlib
import json
import math
import struct
from typing import Any, Dict, List, Optional, Sequence, Tuple

ARRAY_BUFFER = 34962
ELEMENT_ARRAY_BUFFER = 34963
FLOAT = 5126
UNSIGNED_INT = 5125
TRIANGLES = 4

_COMPONENT_BYTES = {5120: 1, 5121: 1, 5122: 2, 5123: 2, 5125: 4, 5126: 4}
_TYPE_COUNT = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4, "MAT2": 4, "MAT3": 9, "MAT4": 16}

# Unit-cube faces: (normal, 4 corners counter-clockwise seen from outside).
_BOX_FACES = (
    ((1.0, 0.0, 0.0), ((0.5, -0.5, 0.5), (0.5, -0.5, -0.5), (0.5, 0.5, -0.5), (0.5, 0.5, 0.5))),
    ((-1.0, 0.0, 0.0), ((-0.5, -0.5, -0.5), (-0.5, -0.5, 0.5), (-0.5, 0.5, 0.5), (-0.5, 0.5, -0.5))),
    ((0.0, 1.0, 0.0), ((-0.5, 0.5, 0.5), (0.5, 0.5, 0.5), (0.5, 0.5, -0.5), (-0.5, 0.5, -0.5))),
    ((0.0, -1.0, 0.0), ((-0.5, -0.5, -0.5), (0.5, -0.5, -0.5), (0.5, -0.5, 0.5), (-0.5, -0.5, 0.5))),
    ((0.0, 0.0, 1.0), ((-0.5, -0.5, 0.5), (0.5, -0.5, 0.5), (0.5, 0.5, 0.5), (-0.5, 0.5, 0.5))),
    ((0.0, 0.0, -1.0), ((0.5, -0.5, -0.5), (-0.5, -0.5, -0.5), (-0.5, 0.5, -0.5), (0.5, 0.5, -0.5))),
)


def srgb_to_linear(c: float) -> float:
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


def hex_to_rgba(hex_color: str, alpha: float = 1.0) -> List[float]:
    """Convert an sRGB hex colour to a linear RGBA factor (glTF uses linear)."""
    h = hex_color.lstrip("#")
    r, g, b = (int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4))
    return [round(srgb_to_linear(r), 4), round(srgb_to_linear(g), 4), round(srgb_to_linear(b), 4), alpha]


def _rotate(x: float, y: float, z: float, rx: float, ry: float) -> Tuple[float, float, float]:
    if rx:
        c, s = math.cos(rx), math.sin(rx)
        y, z = y * c - z * s, y * s + z * c
    if ry:
        c, s = math.cos(ry), math.sin(ry)
        x, z = x * c + z * s, -x * s + z * c
    return x, y, z


class _Prim:
    __slots__ = ("positions", "normals", "indices")

    def __init__(self) -> None:
        self.positions: List[float] = []
        self.normals: List[float] = []
        self.indices: List[int] = []


class _Node:
    __slots__ = ("name", "extras", "prims")

    def __init__(self, name: str, extras: Optional[dict]) -> None:
        self.name = name
        self.extras: Dict[str, Any] = dict(extras or {})
        self.prims: Dict[int, _Prim] = {}


class GlbBuilder:
    """Collects named nodes of coloured primitives and writes one .glb.

    ``palette`` maps material names to an sRGB hex string or a dict with keys
    ``color``, ``emissive`` (hex), ``roughness`` and ``metallic``.
    """

    def __init__(self, palette: Optional[Dict[str, Any]] = None,
                 generator: str = "worldsmith-planner glb_export") -> None:
        self.palette = dict(palette or {})
        self.generator = generator
        self.pass_number = 0
        self.asset_extras: Dict[str, Any] = {}
        self._nodes: List[_Node] = []
        self._node_by_name: Dict[str, _Node] = {}
        self._materials: List[dict] = []
        self._mat_index: Dict[str, int] = {}

    # -- nodes and materials ------------------------------------------- #
    def node(self, name: str, extras: Optional[dict] = None) -> _Node:
        nd = self._node_by_name.get(name)
        if nd is None:
            merged: Dict[str, Any] = {"pass": self.pass_number}
            merged.update(extras or {})
            nd = _Node(name, merged)
            self._nodes.append(nd)
            self._node_by_name[name] = nd
        elif extras:
            for key, value in extras.items():
                nd.extras.setdefault(key, value)
        return nd

    def _mat(self, name: str) -> int:
        idx = self._mat_index.get(name)
        if idx is not None:
            return idx
        if name not in self.palette:
            raise KeyError(f"material {name!r} is not in the palette")
        entry = self.palette[name]
        if isinstance(entry, str):
            entry = {"color": entry}
        pbr: Dict[str, Any] = {
            "baseColorFactor": hex_to_rgba(entry["color"]),
            "metallicFactor": float(entry.get("metallic", 0.0)),
            "roughnessFactor": float(entry.get("roughness", 0.85)),
        }
        mat: Dict[str, Any] = {"name": name, "pbrMetallicRoughness": pbr}
        if entry.get("emissive"):
            mat["emissiveFactor"] = hex_to_rgba(entry["emissive"])[:3]
        self._materials.append(mat)
        idx = len(self._materials) - 1
        self._mat_index[name] = idx
        return idx

    def _prim(self, node_name: str, material: str) -> _Prim:
        nd = self.node(node_name)
        mi = self._mat(material)
        prim = nd.prims.get(mi)
        if prim is None:
            prim = _Prim()
            nd.prims[mi] = prim
        return prim

    # -- primitives ----------------------------------------------------- #
    def add_box(self, node: str, material: str, center: Sequence[float], size: Sequence[float],
                ry: float = 0.0, rx: float = 0.0) -> None:
        """Axis-aligned (or rotated around its centre) box."""
        prim = self._prim(node, material)
        cx, cy, cz = center
        hx, hy, hz = size[0] / 2.0, size[1] / 2.0, size[2] / 2.0
        rx_r, ry_r = math.radians(rx), math.radians(ry)
        base = len(prim.positions) // 3
        for normal, corners in _BOX_FACES:
            nx, ny, nz = _rotate(normal[0], normal[1], normal[2], rx_r, ry_r)
            for mx, my, mz in corners:
                px, py, pz = _rotate(mx * hx, my * hy, mz * hz, rx_r, ry_r)
                prim.positions += [cx + px, cy + py, cz + pz]
                prim.normals += [nx, ny, nz]
            prim.indices += [base, base + 1, base + 2, base, base + 2, base + 3]
            base += 4

    def add_cylinder(self, node: str, material: str, base: Sequence[float], radius: float,
                     height: float, segments: int = 16, top_radius: Optional[float] = None) -> None:
        """Upright cylinder along +Y with caps."""
        rt = radius if top_radius is None else top_radius
        prim = self._prim(node, material)
        bx, by, bz = base
        start = len(prim.positions) // 3
        ring: List[Tuple[float, float]] = []
        for i in range(segments):
            a = 2.0 * math.pi * i / segments
            ca, sa = math.cos(a), math.sin(a)
            prim.positions += [bx + radius * ca, by, bz + radius * sa]
            prim.normals += [ca, 0.0, sa]
            prim.positions += [bx + rt * ca, by + height, bz + rt * sa]
            prim.normals += [ca, 0.0, sa]
            ring.append((ca, sa))
        for i in range(segments):
            b0 = start + 2 * i
            t0 = b0 + 1
            j = (i + 1) % segments
            b1 = start + 2 * j
            t1 = b1 + 1
            prim.indices += [b0, t1, b1, b0, t0, t1]
        # top cap (+Y)
        c_idx = len(prim.positions) // 3
        prim.positions += [bx, by + height, bz]
        prim.normals += [0.0, 1.0, 0.0]
        top_ring: List[int] = []
        for i in range(segments):
            ca, sa = ring[i]
            top_ring.append(len(prim.positions) // 3)
            prim.positions += [bx + rt * ca, by + height, bz + rt * sa]
            prim.normals += [0.0, 1.0, 0.0]
        for i in range(segments):
            j = (i + 1) % segments
            prim.indices += [c_idx, top_ring[j], top_ring[i]]
        # bottom cap (-Y)
        c_idx = len(prim.positions) // 3
        prim.positions += [bx, by, bz]
        prim.normals += [0.0, -1.0, 0.0]
        bot_ring: List[int] = []
        for i in range(segments):
            ca, sa = ring[i]
            bot_ring.append(len(prim.positions) // 3)
            prim.positions += [bx + radius * ca, by, bz + radius * sa]
            prim.normals += [0.0, -1.0, 0.0]
        for i in range(segments):
            j = (i + 1) % segments
            prim.indices += [c_idx, bot_ring[i], bot_ring[j]]

    def add_sphere(self, node: str, material: str, center: Sequence[float], radius: float,
                   segments: int = 10, rings: int = 6) -> None:
        """UV sphere."""
        prim = self._prim(node, material)
        cx, cy, cz = center
        start = len(prim.positions) // 3
        for r in range(rings + 1):
            phi = math.pi * r / rings
            py = math.cos(phi) * radius
            rr = math.sin(phi) * radius
            for s in range(segments + 1):
                theta = 2.0 * math.pi * s / segments
                dx, dz = math.cos(theta), math.sin(theta)
                prim.positions += [cx + rr * dx, cy + py, cz + rr * dz]
                prim.normals += [rr * dx / radius, py / radius, rr * dz / radius]
        row = segments + 1
        for r in range(rings):
            for s in range(segments):
                a = start + r * row + s
                b = a + 1
                c = a + row
                d = c + 1
                prim.indices += [a, b, d, a, d, c]

    # -- stats and output ----------------------------------------------- #
    def stats(self) -> Dict[str, int]:
        triangles = 0
        vertices = 0
        used = set()
        for nd in self._nodes:
            for mi, prim in nd.prims.items():
                used.add(mi)
                vertices += len(prim.positions) // 3
                triangles += len(prim.indices) // 3
        return {
            "nodes": len(self._nodes),
            "triangles": triangles,
            "vertices": vertices,
            "materials": len(used),
        }

    def to_glb(self, scene_name: str = "scene") -> bytes:
        """Serialise every node into one glTF 2.0 binary (.glb) byte string."""
        buffer = bytearray()
        views: List[dict] = []
        accessors: List[dict] = []

        def add_view(data: bytes, target: int) -> int:
            while len(buffer) % 4:
                buffer.append(0)
            offset = len(buffer)
            buffer.extend(data)
            views.append({"buffer": 0, "byteOffset": offset, "byteLength": len(data), "target": target})
            return len(views) - 1

        meshes: List[dict] = []
        nodes: List[dict] = []
        for nd in self._nodes:
            prims: List[dict] = []
            for mi, prim in nd.prims.items():
                if not prim.indices:
                    continue
                pos, nor = prim.positions, prim.normals
                n = len(pos) // 3
                mins = [min(pos[i::3]) for i in range(3)]
                maxs = [max(pos[i::3]) for i in range(3)]
                pv = add_view(struct.pack(f"<{len(pos)}f", *pos), ARRAY_BUFFER)
                accessors.append({"bufferView": pv, "componentType": FLOAT, "count": n,
                                  "type": "VEC3", "min": mins, "max": maxs})
                p_acc = len(accessors) - 1
                nv = add_view(struct.pack(f"<{len(nor)}f", *nor), ARRAY_BUFFER)
                accessors.append({"bufferView": nv, "componentType": FLOAT, "count": n, "type": "VEC3"})
                n_acc = len(accessors) - 1
                iv = add_view(struct.pack(f"<{len(prim.indices)}I", *prim.indices), ELEMENT_ARRAY_BUFFER)
                accessors.append({"bufferView": iv, "componentType": UNSIGNED_INT,
                                  "count": len(prim.indices), "type": "SCALAR"})
                i_acc = len(accessors) - 1
                prims.append({
                    "attributes": {"POSITION": p_acc, "NORMAL": n_acc},
                    "indices": i_acc,
                    "material": mi,
                    "mode": TRIANGLES,
                })
            if not prims:
                continue
            meshes.append({"name": nd.name, "primitives": prims})
            node_json: Dict[str, Any] = {"name": nd.name, "mesh": len(meshes) - 1}
            if nd.extras:
                node_json["extras"] = nd.extras
            nodes.append(node_json)

        while len(buffer) % 4:
            buffer.append(0)
        gltf: Dict[str, Any] = {
            "asset": {"version": "2.0", "generator": self.generator},
            "scene": 0,
            "scenes": [{"name": scene_name, "nodes": list(range(len(nodes)))}],
            "nodes": nodes,
            "meshes": meshes,
            "materials": self._materials,
            "accessors": accessors,
            "bufferViews": views,
            "buffers": [{"byteLength": len(buffer)}],
        }
        if self.asset_extras:
            gltf["asset"]["extras"] = self.asset_extras
        json_bytes = json.dumps(gltf, separators=(",", ":"), ensure_ascii=True).encode("utf-8")
        while len(json_bytes) % 4:
            json_bytes += b" "
        total = 12 + 8 + len(json_bytes) + 8 + len(buffer)
        out = bytearray()
        out += struct.pack("<4sII", b"glTF", 2, total)
        out += struct.pack("<I4s", len(json_bytes), b"JSON")
        out += json_bytes
        out += struct.pack("<I4s", len(buffer), b"BIN\x00")
        out += bytes(buffer)
        return bytes(out)


# -- reading, validating and summarising .glb files --------------------- #
def read_glb(data: bytes) -> Tuple[dict, bytes, List[str]]:
    """Parse a .glb byte string. Returns (gltf_json, bin_chunk, errors)."""
    errors: List[str] = []
    if len(data) < 20:
        return {}, b"", ["file is shorter than a GLB header"]
    magic, version, total = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF":
        errors.append(f"bad magic {magic!r}")
    if version != 2:
        errors.append(f"glTF version is {version}, expected 2")
    if total != len(data):
        errors.append(f"header length {total} != file size {len(data)}")
    gltf: Optional[dict] = None
    binary = b""
    offset = 12
    index = 0
    while offset + 8 <= len(data):
        clen, ctype = struct.unpack_from("<I4s", data, offset)
        end = offset + 8 + clen
        if end > len(data):
            errors.append(f"chunk {index} runs past the end of the file")
            break
        if clen % 4:
            errors.append(f"chunk {index} length {clen} is not a multiple of 4")
        chunk = data[offset + 8:end]
        if index == 0:
            if ctype != b"JSON":
                errors.append("first chunk is not JSON")
            try:
                gltf = json.loads(chunk.decode("utf-8"))
            except Exception as exc:  # noqa: BLE001 - report any parse error
                errors.append(f"JSON chunk does not parse: {exc}")
        elif ctype == b"BIN\x00":
            if binary:
                errors.append("more than one BIN chunk")
            binary = chunk
        offset = end
        index += 1
    if index == 0:
        errors.append("no chunks")
    return (gltf if isinstance(gltf, dict) else {}), binary, errors


def _check_gltf(gltf: dict, binary: bytes) -> List[str]:
    errors: List[str] = []
    if str(gltf.get("asset", {}).get("version")) != "2.0":
        errors.append("asset.version is not 2.0")
    buffers = gltf.get("buffers", [])
    buffer_len = 0
    if binary:
        if not buffers:
            errors.append("BIN chunk present but no buffer is declared")
        else:
            buffer_len = int(buffers[0].get("byteLength", 0))
            if buffer_len > len(binary):
                errors.append(f"buffer byteLength {buffer_len} > BIN chunk {len(binary)}")
            if len(binary) - buffer_len > 3:
                errors.append("BIN chunk is longer than declared buffer plus padding")
    views = gltf.get("bufferViews", [])
    for i, view in enumerate(views):
        off, length = int(view.get("byteOffset", 0)), int(view.get("byteLength", 0))
        if off + length > buffer_len:
            errors.append(f"bufferView {i} runs past the buffer")
        if off % 4:
            errors.append(f"bufferView {i} byteOffset {off} is not 4-byte aligned")
    accessors = gltf.get("accessors", [])
    for i, acc in enumerate(accessors):
        comp = _COMPONENT_BYTES.get(acc.get("componentType"))
        count = _TYPE_COUNT.get(acc.get("type"))
        if comp is None or count is None:
            errors.append(f"accessor {i} has unknown componentType/type")
            continue
        bv = acc.get("bufferView")
        if not isinstance(bv, int) or not 0 <= bv < len(views):
            errors.append(f"accessor {i} has a bad bufferView")
            continue
        size = comp * count * int(acc.get("count", 0))
        a_off = int(acc.get("byteOffset", 0))
        if a_off + size > int(views[bv].get("byteLength", 0)):
            errors.append(f"accessor {i} runs past its bufferView")
        if (int(views[bv].get("byteOffset", 0)) + a_off) % comp:
            errors.append(f"accessor {i} is not aligned to its component size")
    materials = gltf.get("materials", [])
    meshes = gltf.get("meshes", [])
    for mi, mesh in enumerate(meshes):
        for pi, prim in enumerate(mesh.get("primitives", [])):
            tag = f"mesh {mi} primitive {pi}"
            attrs = prim.get("attributes", {})
            if "POSITION" not in attrs or "NORMAL" not in attrs:
                errors.append(f"{tag} lacks POSITION/NORMAL")
                continue
            p_idx = attrs["POSITION"]
            if not 0 <= p_idx < len(accessors) or accessors[p_idx].get("type") != "VEC3":
                errors.append(f"{tag} POSITION accessor is invalid")
                continue
            if "min" not in accessors[p_idx] or "max" not in accessors[p_idx]:
                errors.append(f"{tag} POSITION accessor is missing min/max")
            vcount = int(accessors[p_idx].get("count", 0))
            if "material" in prim and not 0 <= int(prim["material"]) < len(materials):
                errors.append(f"{tag} has a bad material index")
            if "indices" in prim:
                i_idx = prim["indices"]
                if not 0 <= i_idx < len(accessors):
                    errors.append(f"{tag} indices accessor is invalid")
                    continue
                i_acc = accessors[i_idx]
                if i_acc.get("componentType") != UNSIGNED_INT:
                    continue
                bv = views[int(i_acc["bufferView"])]
                start = int(bv.get("byteOffset", 0)) + int(i_acc.get("byteOffset", 0))
                values = struct.unpack_from(f"<{int(i_acc['count'])}I", binary, start)
                if values and max(values) >= vcount:
                    errors.append(f"{tag} index {max(values)} >= vertex count {vcount}")
                if int(i_acc.get("count", 0)) % 3:
                    errors.append(f"{tag} index count is not a multiple of 3")
    nodes = gltf.get("nodes", [])
    for ni, nd in enumerate(nodes):
        if "mesh" in nd and not 0 <= int(nd["mesh"]) < len(meshes):
            errors.append(f"node {ni} has a bad mesh index")
    scenes = gltf.get("scenes", [])
    if not scenes:
        errors.append("no scenes")
    else:
        for ni in scenes[int(gltf.get("scene", 0))].get("nodes", []):
            if not isinstance(ni, int) or not 0 <= ni < len(nodes):
                errors.append(f"scene node {ni} is invalid")
    return errors


def validate_glb(data: bytes) -> List[str]:
    """Return a list of problems in a .glb byte string (empty list = valid)."""
    gltf, binary, errors = read_glb(data)
    if not gltf:
        return errors or ["no JSON chunk"]
    try:
        return errors + _check_gltf(gltf, binary)
    except Exception as exc:  # noqa: BLE001 - a crash means the file is not valid
        return errors + [f"validation error: {exc}"]


def glb_summary(data: bytes) -> Dict[str, Any]:
    """Size, hashes and content counts for a .glb byte string."""
    gltf, _binary, errors = read_glb(data)
    summary: Dict[str, Any] = {
        "bytes": len(data),
        "sha256": hashlib.sha256(data).hexdigest(),
        "nodes": 0,
        "node_names": [],
        "meshes": 0,
        "materials": 0,
        "vertices": 0,
        "triangles": 0,
        "errors": errors,
    }
    if not gltf or errors:
        return summary
    accessors = gltf.get("accessors", [])
    vertices = triangles = 0
    for mesh in gltf.get("meshes", []):
        for prim in mesh.get("primitives", []):
            p_idx = prim.get("attributes", {}).get("POSITION")
            if isinstance(p_idx, int) and 0 <= p_idx < len(accessors):
                vertices += int(accessors[p_idx].get("count", 0))
            i_idx = prim.get("indices")
            if isinstance(i_idx, int) and 0 <= i_idx < len(accessors):
                triangles += int(accessors[i_idx].get("count", 0)) // 3
    nodes = gltf.get("nodes", [])
    summary.update({
        "nodes": len(nodes),
        "node_names": [nd.get("name", "") for nd in nodes],
        "meshes": len(gltf.get("meshes", [])),
        "materials": len(gltf.get("materials", [])),
        "vertices": vertices,
        "triangles": triangles,
    })
    return summary

