"""Shared scene context, constants and materials for the Sablewake builder."""
import json
import math
import os

from glb_core import GLB, MaterialLib, MeshBuilder
from textures import TextureFactory, noise_png, plaza_png, helipad_png

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

# Vertical levels (metres, Y up)
ISLAND_TOP = 4.6
ROAD_Y = 4.68
WALK_TOP = 4.95
GROUND = 4.68
SEA_Y = 0.12
TRACK_DECK_Y = 11.0
TRACK_TOP_Y = 11.34
LOOP_X0, LOOP_X1 = -140.0, 160.0
LOOP_Z0, LOOP_Z1 = -110.0, 140.0
LOOP_R = 20.0
SPUR_X1 = 300.0
ISLAND_RX, ISLAND_RZ, ISLAND_EXP = 470.0, 325.0, 2.8
RING_RX, RING_RZ = 432.0, 300.0

DISTRICT_COLORS = {
    "meridian-core": "#13e0ff",
    "neon-row": "#ff2e88",
    "the-stack": "#ffb020",
    "foundry-flats": "#ff6a3d",
    "glasswater": "#7a5cff",
    "undertow": "#9dff5a",
    "rustline-yard": "#f5d90a",
}


def load_json(rel):
    with open(os.path.join(ROOT, rel), "r", encoding="utf-8") as f:
        return json.load(f)


def island_radius(theta):
    c, s = abs(math.cos(theta)), abs(math.sin(theta))
    return (c / ISLAND_RX) ** ISLAND_EXP + (s / ISLAND_RZ) ** ISLAND_EXP
