#!/usr/bin/env python3
"""Build the Sablewake island city GLB, scene data and supporting JSON for the viewer."""
import json
import math
import os
import shutil
import sys
import time

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from glb_core import GLB, MaterialLib, MeshBuilder, yaw_quat
from textures import TextureFactory, noise_png, plaza_png, helipad_png
from city_context import (ROOT, load_json, GROUND, ROAD_Y, WALK_TOP, SEA_Y, TRACK_TOP_Y,
                          ISLAND_RX, ISLAND_RZ, ISLAND_EXP, RING_RX, RING_RZ, DISTRICT_COLORS)
from build_env import (build_terrain, build_water, build_mainland, build_roads, build_bridges, build_metro,
                       build_train_mb, make_loop_path, make_spur_path, path_point, build_streetlights, build_trees,
                       build_cars)
from build_sites import build_site, build_fillers, build_checkpoint
from sites_foundry import build_docks


class Ctx:
    def __init__(self):
        self.glb = GLB()
        self.mats = MaterialLib(self.glb)
        self.tex = TextureFactory(self.glb, self.mats)
        self.C = load_json("data/city.json")
        self.S = load_json("data/sites.json")["sites"]
        self.L = load_json("data/lore.json")
        self.std = {}
        self._base_materials()

    def _base_materials(self):
        p = self.mats.pbr
        std = self.std
        std["asphalt"] = p("asphalt", "#121821", rough=0.93)
        std["parking"] = p("parking", "#0f141d", rough=0.95)
        std["pad"] = p("pad", "#232b38", rough=0.9)
        std["sidewalk"] = p("sidewalk", "#394457", rough=0.9)
        std["curb"] = p("curb", "#5f6e86", rough=0.82)
        std["concrete"] = p("concrete", "#2d3847", rough=0.86)
        std["concrete_light"] = p("concrete_light", "#7f8c9e", rough=0.82)
        std["metal"] = p("metal", "#4a5869", rough=0.36, metal=0.7)
        std["metal_dark"] = p("metal_dark", "#1c2633", rough=0.42, metal=0.65)
        std["metal_light"] = p("metal_light", "#9db0c4", rough=0.28, metal=0.75)
        std["roof"] = p("roof", "#17202c", rough=0.9, metal=0.15)
        std["glass"] = p("glass", "#0a2333", rough=0.14, metal=0.55)
        std["glass_cyan"] = p("glass_cyan", "#1c7c96", rough=0.12, metal=0.5, emissive="#0c4e66", emissive_strength=0.9)
        std["garage"] = p("garage", "#17222e", rough=0.5, metal=0.5)
        std["wood"] = p("wood", "#513a2b", rough=0.9)
        std["tree"] = p("tree", "#1e6b4f", rough=0.95)
        std["trunk"] = p("trunk", "#3a2a21", rough=0.95)
        std["train_body"] = p("train_body", "#dfe9f2", rough=0.3, metal=0.35)
        std["train_window"] = p("train_window", "#0a2636", rough=0.16, metal=0.4, emissive="#6fe4ff", emissive_strength=0.9)
        std["track_concrete"] = p("track_concrete", "#2b3442", rough=0.85)
        std["line_white"] = p("line_white", "#d8e6f2", rough=0.6, emissive="#9fc9e8", emissive_strength=0.5)
        std["line_amber"] = self.mats.neon("line_amber", "#ffb020", 1.7)
        std["line_cyan"] = self.mats.neon("line_cyan", "#13e0ff", 1.9)
        std["neon_white"] = self.mats.neon("neon_white", "#e8f6ff", 2.6)
        std["neon_red"] = self.mats.neon("neon_red", "#ff3048", 2.6)
        std["neon_green"] = self.mats.neon("neon_green", "#7dff7a", 2.4)
        std["neon_amber"] = self.mats.neon("neon_amber", "#ffb020", 2.2)
        std["neon_cyan"] = self.mats.neon("neon_cyan", "#13e0ff", 2.4)
        std["water_flat"] = p("water_flat", "#0c5c76", rough=0.1, metal=0.4, emissive="#063747", emissive_strength=0.5)
        std["terrain_top"] = self.tex.simple_image_mat("terrain_top", noise_png("top"), wrap="repeat", rough=0.96)
        std["terrain_rock"] = self.tex.simple_image_mat("terrain_rock", noise_png("rock"), wrap="repeat", rough=0.94)
        std["water"] = self.tex.simple_image_mat("water", noise_png("water"), wrap="repeat", alpha=0.9, rough=0.14, metal=0.3)
        std["plaza"] = self.tex.simple_image_mat("plaza", plaza_png(), wrap="repeat", rough=0.88)
        std["helipad"] = self.tex.simple_image_mat("helipad", helipad_png(), wrap="clamp", rough=0.7)

    def accent(self, color):
        key = "accent_" + color.lstrip("#").lower()
        if key not in self.std:
            self.std[key] = self.mats.neon(key, color, 2.35)
        return self.std[key]

    def neon_lamp(self, color):
        key = "lamp_" + color.lstrip("#").lower()
        if key not in self.std:
            self.std[key] = self.mats.neon(key, color, 2.0)
        return self.std[key]

    def car_color(self, color):
        key = "car_" + color.lstrip("#").lower()
        if key not in self.std:
            self.std[key] = self.mats.pbr(key, color, rough=0.42, metal=0.55)
        return self.std[key]

    def container_color(self, color):
        key = "cont_" + color.lstrip("#").lower()
        if key not in self.std:
            self.std[key] = self.mats.pbr(key, color, rough=0.65, metal=0.35)
        return self.std[key]

    def fmat(self, kind):
        return self.tex.facade(kind)

    def facade_box(self, mb, kind, cx, y0, cz, sx, sy, sz, yaw=0.0, tile_w=16.0, tile_h=16.0, roof_mat=None):
        mb.facade_box(self.fmat(kind), cx, y0, cz, sx, sy, sz, yaw=yaw, tile_w=tile_w, tile_h=tile_h,
                      roof_mat=roof_mat or self.std["roof"])


def main():
    t0 = time.time()
    ctx = Ctx()
    glb = ctx.glb
    loop_path = make_loop_path()
    spur_path = make_spur_path()

    # ---------------- environment meshes
    mb_terrain = MeshBuilder("Island_Terrain")
    build_terrain(ctx, mb_terrain)
    mb_water = MeshBuilder("Water")
    build_water(ctx, mb_water)
    mb_mainland = MeshBuilder("Mainland")
    build_mainland(ctx, mb_mainland)

    mb_roads = MeshBuilder("Roads")
    build_roads(ctx, mb_roads)
    mb_bridges = MeshBuilder("Bridges")
    build_bridges(ctx, mb_bridges)
    build_checkpoint(ctx, mb_bridges)

    mb_lights = MeshBuilder("Streetlights")
    build_streetlights(ctx, mb_lights)
    mb_trees = MeshBuilder("Trees")
    build_trees(ctx, mb_trees)
    mb_cars = MeshBuilder("Vehicles")
    build_cars(ctx, mb_cars)

    mb_track = MeshBuilder("Metrolink_Track")
    mb_stations = MeshBuilder("Metrolink_Stations")
    build_metro(ctx, mb_track, mb_stations, loop_path, spur_path)

    # ---------------- sites
    dock_site = {
        "id": "foundry-docks", "name": "Foundry Docks", "kind": "service", "special": "docks",
        "district": "foundry-flats", "x": -212, "z": 300, "w": 110, "d": 90, "h": 0, "facing": "S",
        "color": "#ff6a3d", "desc": "Four cargo piers, two gantry cranes, container yard, Tideborn smuggling berths and the sunken skiff."
    }
    all_sites = list(ctx.S) + [dock_site]
    site_mbs = {}
    for site in all_sites:
        mb = MeshBuilder(site["id"])
        build_site(ctx, mb, site)
        site_mbs[site["id"]] = mb

    mb_filler = MeshBuilder("Filler_Buildings")
    filler_count = build_fillers(ctx, mb_filler, ctx.S, ctx.C["metro"]["stations"])
    print(f"Filler buildings placed: {filler_count}")

    # ---------------- trains
    train_mb_loop = build_train_mb(ctx, "Metrolink_Train_CyanLoop", "#13e0ff")
    train_mb_spur = build_train_mb(ctx, "Metrolink_Train_CausewaySpur", "#ffb020")
    train_specs = [
        {"name": "Metrolink_Train_CyanLoop_1", "line": "cyan-loop", "path": "loop", "offset": 0.10, "speed": 15.5, "mb": train_mb_loop, "accent": "#13e0ff"},
        {"name": "Metrolink_Train_CyanLoop_2", "line": "cyan-loop", "path": "loop", "offset": 0.60, "speed": 15.5, "mb": train_mb_loop, "accent": "#13e0ff"},
        {"name": "Metrolink_Train_CausewaySpur_1", "line": "causeway-spur", "path": "spur", "offset": 0.78, "speed": 11.0, "mb": train_mb_spur, "accent": "#ffb020"},
    ]

    # ---------------- nodes and hierarchy
    root = glb.new_node("Sablewake_City", extras={
        "type": "city", "name": ctx.C["name"], "year": ctx.C["year"], "tagline": ctx.C["tagline"],
        "districts": len(ctx.C["districts"]), "retailNine": 9,
    })
    glb.nodes[root]["_root"] = True

    g_env = glb.new_node("Island_Environment", extras={"type": "group"})
    g_roads = glb.new_node("Roads_and_Bridges", extras={"type": "group"})
    g_metro = glb.new_node("Metrolink", extras={"type": "group"})
    g_street = glb.new_node("Street_Level", extras={"type": "group"})
    g_filler = glb.new_node("City_Blocks", extras={"type": "group"})
    g_districts = {}
    d_children = {}
    for d in ctx.C["districts"]:
        gi = glb.new_node(d["name"], extras={"type": "district", "id": d["id"], "role": d["role"], "vibe": d["vibe"], "color": DISTRICT_COLORS[d["id"]]})
        g_districts[d["id"]] = gi
        d_children[d["id"]] = []

    def attach(parent_children, name, mb=None, extras=None, translation=None, rotation=None, mesh=None):
        if mesh is None:
            mesh = glb.make_mesh(mb)
        idx = glb.new_node(name, translation=translation, rotation=rotation, extras=extras, mesh=mesh)
        parent_children.append(idx)
        return idx

    env_children, road_children, metro_children, street_children, filler_children = [], [], [], [], []
    attach(env_children, "Island_Terrain", mb_terrain, {"type": "environment", "part": "island", "rx": ISLAND_RX, "rz": ISLAND_RZ, "exponent": ISLAND_EXP})
    attach(env_children, "Water", mb_water, {"type": "environment", "part": "water"})
    attach(env_children, "Mainland_East_West", mb_mainland, {"type": "environment", "part": "mainland"})
    attach(road_children, "Roads_and_Crosswalks", mb_roads, {"type": "infrastructure", "part": "roads"})
    attach(road_children, "Bridges_and_Checkpoint", mb_bridges, {"type": "infrastructure", "part": "bridges", "bridges": ctx.C["bridges"]})
    attach(road_children, "Streetlights", mb_lights, {"type": "street", "part": "lights"})
    attach(road_children, "Trees", mb_trees, {"type": "street", "part": "trees"})
    attach(street_children, "Traffic", mb_cars, {"type": "street", "part": "cars"})
    attach(metro_children, "Metrolink_Track", mb_track, {"type": "metro", "part": "track"})
    attach(metro_children, "Metrolink_Stations", mb_stations, {"type": "metro", "part": "stations", "count": len(ctx.C["metro"]["stations"])})
    attach(filler_children, "Procedural_City_Blocks", mb_filler, {"type": "blocks", "count": filler_count})

    # trains (shared mesh, individual nodes)
    train_scene = []
    for ts in train_specs:
        mesh = glb.make_mesh(ts["mb"])
        path = loop_path if ts["path"] == "loop" else spur_path
        x, z, yaw = path_point(path, ts["offset"], closed=(ts["path"] == "loop"))
        ex = {"type": "train", "line": ts["line"], "path": ts["path"], "offset": ts["offset"], "speed": ts["speed"], "color": ts["accent"]}
        idx = attach(metro_children, ts["name"], mesh=mesh, extras=ex, translation=[x, TRACK_TOP_Y - 0.18, z], rotation=yaw_quat(yaw))
        train_scene.append({"node": ts["name"], "line": ts["line"], "path": ts["path"], "offset": ts["offset"], "speed": ts["speed"], "color": ts["accent"]})

    for site in all_sites:
        mb = site_mbs[site["id"]]
        if not mb.prims:
            continue
        ex = {"type": "site", "id": site["id"], "name": site["name"], "kind": site.get("kind"), "special": site.get("special"),
              "district": site["district"], "x": site["x"], "z": site["z"], "h": site["h"], "color": site.get("color"),
              "desc": site.get("desc", ""), "retailType": site.get("retailType")}
        attach(d_children[site["district"]], site["name"], mb, ex)

    # link hierarchy
    root_children = []
    for gi, ch in ((g_env, env_children), (g_roads, road_children), (g_metro, metro_children), (g_street, street_children), (g_filler, filler_children)):
        glb.nodes[gi]["children"] = ch
        root_children.append(gi)
    for d in ctx.C["districts"]:
        gi = g_districts[d["id"]]
        glb.nodes[gi]["children"] = d_children[d["id"]]
        root_children.append(gi)
    glb.nodes[root]["children"] = root_children

    # ---------------- save GLB
    os.makedirs(os.path.join(ROOT, "output"), exist_ok=True)
    os.makedirs(os.path.join(ROOT, "public", "models"), exist_ok=True)
    os.makedirs(os.path.join(ROOT, "public", "data"), exist_ok=True)
    out_glb = os.path.join(ROOT, "output", "Sablewake.glb")
    size = glb.save(out_glb, scene_name="Sablewake — Cyberpunk Island City")
    shutil.copyfile(out_glb, os.path.join(ROOT, "public", "models", "Sablewake.glb"))

    # ---------------- scene data for the viewer
    scene = {
        "name": "Sablewake", "year": ctx.C["year"],
        "loopPath": loop_path, "spurPath": spur_path, "trains": train_scene,
        "stations": ctx.C["metro"]["stations"],
        "levels": {"islandTop": 4.6, "road": ROAD_Y, "trackTop": TRACK_TOP_Y, "sea": SEA_Y},
        "districts": [{"id": d["id"], "name": d["name"], "color": DISTRICT_COLORS[d["id"]], "bounds": d["bounds"], "role": d["role"]} for d in ctx.C["districts"]],
        "sites": [{"id": s["id"], "name": s["name"], "kind": s["kind"], "district": s["district"], "x": s["x"], "z": s["z"], "h": s["h"], "color": s.get("color")} for s in all_sites if s["id"] in site_mbs and site_mbs[s["id"]].prims],
        "fillerCount": filler_count,
    }
    with open(os.path.join(ROOT, "public", "scene.json"), "w", encoding="utf-8") as f:
        json.dump(scene, f, separators=(",", ":"))
    for name in ("city.json", "sites.json", "lore.json"):
        shutil.copyfile(os.path.join(ROOT, "data", name), os.path.join(ROOT, "public", "data", name))

    tris = 0
    verts = 0
    for m in glb.meshes:
        for pr in m["primitives"]:
            tris += glb.accessors[pr["indices"]]["count"] // 3
            verts += glb.accessors[pr["attributes"]["POSITION"]]["count"]
    print(f"Saved {out_glb} ({size / 1_000_000:.2f} MB)")
    print(f"Nodes: {len(glb.nodes)}  Meshes: {len(glb.meshes)}  Materials: {len(glb.materials)}  Textures: {len(glb.textures)}")
    print(f"Triangles: {tris:,}  Vertices: {verts:,}  Sites: {len(all_sites)}  Filler: {filler_count}")
    print(f"Elapsed: {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
