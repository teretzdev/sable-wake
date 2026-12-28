"""Shared site-building helpers: shells, signs, mechs, bikes, boats, containers."""
import math
import random

from glb_core import MeshBuilder, normalize, cross, sub
from city_context import GROUND, ROAD_Y, WALK_TOP
from build_env import add_sign, add_plaque, add_screen, plane_mat, qrot_local, offset_path, make_spur_path, make_loop_path

DISPLAY = {
    "city-hall": ("SABLEWAKE CITY HALL", "COUNCIL · PERMITS · LICENSES", "MERIDIAN CORE"),
    "hospital": ("SABLEWAKE GENERAL", "24H EMERGENCY · TRAUMA · CYBERWARE", "HOSPITAL"),
    "pd": ("SABLEWAKE PD", "PRECINCT 9 · PROTECT & SERVE", "POLICE"),
    "fire-station": ("FIRE STATION 1", "RESCUE · FOAM · LADDER", "SABLEWAKE FIRE"),
    "central-library": ("CENTRAL LIBRARY", "BOOKS · ARCHIVES · ROOFTOP GARDEN", "CIVIC"),
    "municipal-annex": ("MUNICIPAL RECORDS", "PERMITS · TITLES · LICENSES", "CITY OF SABLEWAKE"),
    "the-ledger": ("THE SABLEWAKE LEDGER", "NEWS · NIGHT DESK · TIPS PAID CASH", "INDEPENDENT PRESS"),
    "meridian-shops": ("MERIDIAN PASSAGE", "TAILOR · PHARMACY · REPAIR · POST", "SHOPS"),
    "the-glitch": ("THE GLITCH", "LIVE · LATE · THREE FLOORS OF NOISE", "NEON ROW · CLUB"),
    "kuro-karaoke": ("KURO KARAOKE", "PRIVATE ROOMS · FARADAY BOOTHS", "NEON ROW"),
    "green-hour": ("GREEN HOUR", "DISPENSARY · CANNABIS · CALM", "NEON ROW · 21+"),
    "noodle-circuit": ("NOODLE CIRCUIT", "MAMA OSEI'S · NEUTRAL GROUND", "OPEN LATE"),
    "static-bloom": ("STATIC BLOOM", "ROOFTOP GARDEN · BASS · DJ STATIC", "NEON ROW · CLUB"),
    "holovio-arcade": ("HOLOVIO ARCADE", "CABINETS · VR · GAMBLING SIMS", "NEON ROW"),
    "synth-sushi": ("SYNTH SUSHI 24", "PRINTED FISH · REAL BROTH", "OPEN 24H"),
    "pawn-kernel": ("PAWN KERNEL", "PAWN · FENCE · CASH ADVANCES", "NEON ROW"),
    "chrome-thread": ("CHROME & THREAD", "CHROME · TAILORING · NO QUESTIONS", "NEON ROW"),
    "kennel": ("THE KENNEL", "CHROME JACKALS MC · NO RIVALS", "NEON ROW · EST. 2081"),
    "voltage-tattoo": ("VOLTAGE TATTOO", "INK · SUBDERMAL LIGHT · GANG COLORS", "NEON ROW"),
    "sulfur-garage": ("SULFUR GARAGE", "JACKAL BIKE SHOP · RACE PIT", "CHROME JACKALS"),
    "cloud-nine": ("CLOUD NINE", "DISPENSARY · THE STACK'S SWITCHBOARD", "21+ · CASH & CREDIT"),
    "stack-one": ("STACK ONE", "240 MICRO-APARTMENTS · LAUNDRY DECK", "THE STACK"),
    "beacon-heights": ("BEACON HEIGHTS", "RESIDENTIAL TOWER · ROOFTOP BEACON", "THE STACK"),
    "monolith": ("THE MONOLITH", "410 UNITS · TWO LIFTS · ONE WORKS", "THE STACK"),
    "stack-market": ("STACK MARKET", "GROCERS · REPAIR · PHONE CARDS", "THE STACK"),
    "st-ives": ("ST. IVES CLINIC", "WALK-IN · PATCH JOBS · VACCINES", "COMMUNITY HEALTH"),
    "mecha-bay": ("RUSTLINE MECHA BAY", "SERVICE · REPAIR · CHARGE · PARKING", "OUTSIDE CITY LIMITS · CLASS-M"),
    "mech-parking": ("RUSTLINE MECH PARKING", "OUTSIDE CITY LIMITS · LICENSE REQUIRED BEYOND CHECKPOINT", "PARK · PLUG IN · RIDE THE METROLINK"),
    "redline-gas": ("REDLINE GAS & CHARGE", "FUEL · FAST CHARGE · MECH COOLANT", "RUSTLINE YARD · 24H"),
    "ninth-leaf": ("NINTH LEAF", "DISPENSARY · SMALL BATCH · GLASS CASES", "GLASSWATER · 21+"),
    "verticorp": ("VERTICORP", "OWN THE TIDE", "GLASSWATER · HQ"),
    "harborview-hotel": ("HARBORVIEW HOTEL", "ROOMS · ROOFTOP BAR · AUDITORS WELCOME", "GLASSWATER"),
    "salt-sin": ("SALT & SIN LIQUOR", "RARE SPIRITS · MEZCAL · GIFT WRAP", "GLASSWATER"),
    "tideglass-hotel": ("TIDEGLASS", "HOTEL · CASINO · ROOFTOP CLUB", "GLASSWATER"),
    "glasswater-goods": ("GLASSWATER FINE GOODS", "TAILORING · COFFEE · OFF-WORLD ANTIQUES", "GLASSWATER"),
    "last-stop": ("LAST STOP FUEL", "FUEL · ICE · HAND CAR WASH", "GLASSWATER · 24H"),
    "marina-office": ("GLASSWATER MARINA", "BERTHS · FUEL DOCK · SECURITY PATROL", "PIERS 1-4"),
    "blackwater": ("BLACKWATER BOTTLE SHOP", "LIQUOR · ICE · LOTTO · COLD BEER", "UNDERTOW"),
    "undertow-kitchen": ("SISTER HALO'S KITCHEN", "FREE SOUP · COMMUNITY CLINIC", "ALL WELCOME"),
    "drain-club": ("THE DRAIN", "CLUB · STORM-DRAIN JUNCTION · CANAL EXIT", "UNDERTOW · LATE"),
    "quaymart": ("QUAYMART LIQUOR", "LIQUOR · ICE · PAYDAY LOANS", "FOUNDRY FLATS · OPEN LATE"),
    "volt-yard": ("VOLT YARD", "SUBSTATION · HIGH VOLTAGE · KEEP OUT", "WEST SIDE POWER"),
    "quay-hardware": ("QUAY HARDWARE", "TOOLS · CABLE · WELDING GAS · LOCKS", "FOUNDRY FLATS"),
    "foundry-depot": ("DOCKSIDE FREIGHT", "RAIL FREIGHT · PARCELS · COLD STORE", "FOUNDRY FLATS"),
    "warehouse-13": ("WAREHOUSE 13", "THE TALLY · CREW HQ · NEUTRAL GROUND", "FOUNDRY FLATS · 13 QUAY ST"),
    "anchor": ("THE ANCHOR", "TIDEBORN · DOCK HQ · BAR", "FOUNDRY FLATS · EST. 2077"),
    "waterworks": ("SABLEWAKE WATERWORKS", "DESALINATION · TREATMENT · PUMPING", "FOUNDRY FLATS"),
}

KIND_KICKER = {
    "retail": "SABLEWAKE RETAIL", "shop": "SHOP", "nightlife": "NIGHTLIFE",
    "service": "CITY SERVICE", "landmark": "LANDMARK", "civic": "CIVIC",
    "gang": "GANG TERRITORY", "player": "PLAYER CREW", "mecha": "MECHA FACILITY",
    "industrial": "INDUSTRY",
}


def yaw_for_facing(facing):
    return {"S": 0.0, "N": math.pi, "E": math.pi / 2.0, "W": -math.pi / 2.0}[facing]


def local_frame(x, z, facing):
    yaw = yaw_for_facing(facing)

    def W(lx, lz):
        return qrot_local(x, z, lx, lz, yaw)

    return yaw, W


def front_edge(site, offset=0.16, facing=None):
    f = facing or site["facing"]
    x, z, w, d = site["x"], site["z"], site["w"], site["d"]
    if f == "S":
        return x, z + d / 2 + offset, f, w
    if f == "N":
        return x, z - d / 2 - offset, f, w
    if f == "E":
        return x + w / 2 + offset, z, f, d
    return x - w / 2 - offset, z, f, d


def sign_meta(site):
    if site["id"] in DISPLAY:
        return DISPLAY[site["id"]]
    if site.get("special") == "parking" and site["id"] in DISPLAY:
        return DISPLAY[site["id"]]
    name = site["name"].split(" — ")[0]
    return name, None, KIND_KICKER.get(site.get("kind", "shop"), "SABLEWAKE")


def front_sign(ctx, mb, site, text=None, sub=None, kicker=None, color=None, y=None, facing=None,
               max_w=None, h=None, offset=0.16, dist_frac=0.72):
    disp, dsub, dkick = sign_meta(site)
    text = text or disp
    sub = sub if sub is not None else dsub
    kicker = kicker if kicker is not None else dkick
    color = color or site.get("color", "#13e0ff")
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    f = facing or site["facing"]
    if facing is not None and facing != site["facing"]:
        # position on the requested wall of the footprint
        side_len = w if f in ("S", "N") else d
        if f == "S":
            px, pz = x, z + d / 2 + offset
        elif f == "N":
            px, pz = x, z - d / 2 - offset
        elif f == "E":
            px, pz = x + w / 2 + offset, z
        else:
            px, pz = x - w / 2 - offset, z
    else:
        px, pz, _, side_len = front_edge(site, offset, f)
        if abs(px - x) > 0.001:
            pz = z
        else:
            px = x
    cap = 19.0 if f in ("S", "N") else 17.0
    if h is not None:
        ww = min(h * 4.0, side_len * 0.9, cap if max_w is None else max_w)
    else:
        ww = min(max_w or (side_len * 0.82), side_len * 0.9, cap)
    hh = ww / 4.0
    if y is None:
        if H <= 10:
            y = GROUND + 6.5
        else:
            y = GROUND + H * dist_frac
    add_sign(ctx, mb, text, px, y, pz, hh, facing=f, color=color, sub=sub, w=ww, kicker=kicker)
    return px, y, pz, ww, hh


def disc(mb, mat, x, y, z, r, segments=28):
    """Horizontal textured disc (UV 0..1 across diameter), facing +Y."""
    pr = mb._prim(mat)
    c = mb.vertex(mat, (x, y, z), (0, 1, 0), (0.5, 0.5))
    idxs = []
    for i in range(segments):
        a = 2 * math.pi * i / segments
        px, pz = x + r * math.cos(a), z + r * math.sin(a)
        idxs.append(mb.vertex(mat, (px, y, pz), (0, 1, 0), (0.5 + 0.5 * math.cos(a), 0.5 + 0.5 * math.sin(a))))
    # winding for +Y: center, next, current
    base = pr["i"]
    for i in range(segments):
        cur, nxt = idxs[i], idxs[(i + 1) % segments]
        base.extend([c, nxt, cur])


def roof_gear(ctx, mb, site, yaw=0.0, rng=None):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    rng = rng or random.Random(sum(ord(c) for c in site["id"]))
    top = GROUND + H + 0.44
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal"]
    red = ctx.std["neon_red"]
    n = 2 if H < 22 else 4
    for i in range(n):
        lx = rng.uniform(-w * 0.3, w * 0.3)
        lz = rng.uniform(-d * 0.3, d * 0.3)
        sx, sz, sy = rng.uniform(2.2, 4.8), rng.uniform(2.2, 4.4), rng.uniform(1.0, 2.4)
        wx, wz = qrot_local(x, z, lx, lz, yaw)
        mb.box(dark, wx, top + sy / 2, wz, sx, sy, sz, yaw=yaw, top_mat=metal)
    if H > 34:
        lx, lz = w * 0.22, -d * 0.22
        wx, wz = qrot_local(x, z, lx, lz, yaw)
        hh = min(14.0, 5.0 + H * 0.08)
        mb.cylinder(metal, (wx, top, wz), (wx, top + hh, wz), 0.22, 0.07, segments=6, caps=False)
        mb.sphere(red, (wx, top + hh + 0.2, wz), (0.34, 0.34, 0.34), lat=4, lon=6)
        # cross arms
        mb.box(ctx.accent(site.get("color", "#13e0ff")), wx, top + hh * 0.82, wz, 2.4, 0.12, 0.12, yaw=yaw)


def building_shell(ctx, mb, site, ground_h=5.0, facade=None, tile_w=16.0, tile_h=16.0, accent_strips=True,
                   pad_margin=8.0, pad_mat="pad", gear=True, roof_cap=True):
    x, z, w, d, H = site["x"], site["z"], site["w"], site["d"], site["h"]
    if pad_margin:
        mb.box(ctx.std[pad_mat], x, GROUND + 0.06, z, w + pad_margin, 0.13, d + pad_margin, top_mat=ctx.std[pad_mat])
    fk = facade or site.get("facade", "office")
    roof = ctx.std["roof"]
    if H > ground_h + 1.0:
        mb.facade_box(ctx.fmat("shop"), x, GROUND, z, w, ground_h, d, tile_w=13.0, tile_h=ground_h, roof_mat=roof)
        mb.facade_box(ctx.fmat(fk), x, GROUND + ground_h, z, w, H - ground_h, d, tile_w=tile_w, tile_h=tile_h, roof_mat=roof)
    else:
        mb.facade_box(ctx.fmat(fk), x, GROUND, z, w, H, d, tile_w=tile_w, tile_h=tile_h, roof_mat=roof)
    if roof_cap:
        mb.box(roof, x, GROUND + H + 0.22, z, w * 0.965, 0.44, d * 0.965, top_mat=roof)
    acc = ctx.accent(site.get("color", "#13e0ff"))
    f = site.get("facing", "S")
    if H > ground_h + 1.0:
        yline = GROUND + ground_h + 0.05
        if f in ("S", "N"):
            mb.box(acc, x, yline, z + (d / 2 + 0.06 if f == "S" else -d / 2 - 0.06), w * 0.965, 0.16, 0.12)
        else:
            mb.box(acc, x + (w / 2 + 0.06 if f == "E" else -w / 2 - 0.06), yline, z, 0.12, 0.16, d * 0.965)
        if accent_strips and H > 20:
            strip_h = H - ground_h - 2.2
            ymid = GROUND + ground_h + strip_h / 2 + 0.7
            for sgn in (-1, 1):
                if f in ("S", "N"):
                    mb.box(acc, x + sgn * (w / 2 - 0.18), ymid, z + (d / 2 + 0.05 if f == "S" else -d / 2 - 0.05), 0.18, strip_h, 0.1)
                else:
                    mb.box(acc, x + (w / 2 + 0.05 if f == "E" else -w / 2 - 0.05), ymid, z + sgn * (d / 2 - 0.18), 0.1, strip_h, 0.18)
    if gear:
        roof_gear(ctx, mb, site, yaw=0.0)


# ---------------------------------------------------------------- props
def add_mech(ctx, mb, x, y, z, yaw=0.0, height=12.0, color="#ffb020", accent_color="#13e0ff", style=0, label=None):
    """Stylized bipedal mech facing local +Z. (x,y,z) is the ground point under its centre."""
    s = height / 11.0
    body = ctx.car_color(color)
    dark = ctx.std["metal_dark"]
    metal = ctx.std["metal"]
    acc = ctx.accent(accent_color)
    glass = ctx.std["glass"]
    white = ctx.std["neon_white"]

    def P(lx, lz):
        return qrot_local(x, z, lx * s, lz * s, yaw)

    def B(mat, lx, ly, lz, sx, sy, sz, top=None):
        wx, wz = P(lx, lz)
        mb.box(mat, wx, y + ly * s, wz, sx * s, sy * s, sz * s, yaw=yaw, top_mat=top)

    # feet and legs (slightly wider stance for heavy style)
    stance = 1.32 if style == 0 else 1.55
    for sgn in (-1, 1):
        B(dark, sgn * stance, 0.3, 0.25, 1.15, 0.6, 2.15)
        B(metal, sgn * stance, 1.75, 0.05, 0.85, 2.4, 0.9)
        B(body, sgn * stance, 2.55, 0.28, 1.0, 0.85, 1.15)  # knee guard
        B(metal, sgn * stance, 3.85, -0.05, 0.8, 1.75, 0.85)
        B(acc, sgn * stance, 2.0, 0.52, 0.28, 0.5, 0.12)
        B(dark, sgn * stance, 0.65, 1.45, 1.2, 0.1, 0.2)
        B(dark, sgn * stance, 0.65, -0.85, 1.2, 0.1, 0.2)
    # hips & waist
    B(dark, 0, 4.95, 0, 3.0, 0.7, 1.55)
    B(metal, 0, 5.45, 0, 1.7, 0.6, 1.25)
    # torso
    B(body, 0, 6.95, 0.08, 3.7, 2.55, 2.15, top=dark)
    B(acc, 0, 7.15, 1.14, 2.3, 0.42, 0.12)
    B(glass, 0, 7.85, 0.98, 1.55, 0.72, 0.5)  # cockpit canopy
    # shoulders
    B(body, -2.55, 7.75, 0.0, 1.55, 1.25, 1.75, top=dark)
    B(body, 2.55, 7.75, 0.0, 1.55, 1.25, 1.75, top=dark)
    B(acc, -2.55, 8.42, 0.0, 1.2, 0.14, 1.3)
    B(acc, 2.55, 8.42, 0.0, 1.2, 0.14, 1.3)
    # arms
    B(metal, -3.1, 6.25, 0.05, 0.85, 2.15, 0.95)
    B(body, -3.1, 5.8, 0.4, 1.0, 0.8, 1.15)
    B(metal, -3.1, 4.75, 0.1, 0.7, 1.65, 0.8)
    B(dark, -3.1, 3.95, 0.25, 0.85, 0.85, 1.0)
    B(metal, 3.1, 6.25, 0.05, 0.85, 2.15, 0.95)
    B(body, 3.1, 5.85, 0.42, 1.05, 0.8, 1.2)
    if style == 1:
        # cannon arm
        B(dark, 3.1, 4.75, 0.9, 0.72, 0.72, 2.8)
        B(acc, 3.1, 4.75, 2.32, 0.5, 0.5, 0.22)
        B(metal, 3.1, 4.75, 0.3, 0.82, 1.5, 0.82)
    else:
        B(metal, 3.1, 4.75, 0.1, 0.7, 1.65, 0.8)
        B(dark, 3.1, 3.95, 0.25, 0.85, 0.9, 1.05)
    # head
    B(body, 0, 8.95, 0.25, 1.35, 1.05, 1.3, top=dark)
    B(glass, 0, 9.0, 0.92, 1.05, 0.42, 0.1)
    B(white, 0, 9.0, 0.98, 0.72, 0.14, 0.05)
    # backpack / reactor
    B(dark, 0, 7.2, -1.25, 2.1, 2.0, 0.85)
    B(acc, 0, 7.5, -1.72, 1.4, 0.5, 0.1)
    B(acc, 0, 6.9, -1.72, 0.8, 0.16, 0.1)
    # antenna
    wx, wz = P(0.45, -1.2)
    mb.cylinder(dark, (wx, y + 8.2 * s, wz), (wx, y + 10.6 * s, wz), 0.09 * s, 0.05 * s, segments=5, caps=False)


def add_bike(ctx, mb, x, z, yaw=0.0, color="#f5d90a", y=ROAD_Y):
    body = ctx.car_color(color)
    dark = ctx.std["metal_dark"]
    light = ctx.std["neon_white"]
    red = ctx.std["neon_red"]
    for lx in (-0.72, 0.72):
        wx, wz = qrot_local(x, z, lx, 0.0, yaw)
        a = qrot_local(x, z, lx, -0.1, yaw)
        b = qrot_local(x, z, lx, 0.1, yaw)
        mb.cylinder(dark, (a[0], y + 0.42, a[1]), (b[0], y + 0.42, b[1]), 0.42, segments=10)
    wx, wz = qrot_local(x, z, 0.0, 0.0, yaw)
    mb.box(body, wx, y + 0.85, wz, 1.45, 0.42, 0.34, yaw=yaw, top_mat=body)
    wx, wz = qrot_local(x, z, -0.25, 0.0, yaw)
    mb.box(dark, wx, y + 1.14, wz, 0.7, 0.14, 0.36, yaw=yaw)
    wx, wz = qrot_local(x, z, 0.55, 0.0, yaw)
    mb.box(body, wx, y + 1.15, wz, 0.42, 0.36, 0.42, yaw=yaw)
    wx, wz = qrot_local(x, z, 0.62, 0.0, yaw)
    mb.box(light, wx, y + 1.0, wz, 0.12, 0.2, 0.3, yaw=yaw)
    wx, wz = qrot_local(x, z, -0.72, 0.0, yaw)
    mb.box(red, wx, y + 0.86, wz, 0.1, 0.16, 0.24, yaw=yaw)


def add_boat(ctx, mb, x, z, yaw=0.0, length=8.0, color="#e8eef5", accent_color="#13e0ff", waterline=SEA_Y if False else 0.12, cabin=True):
    """Small boat or yacht. Local +X is the bow. Sits in water at y=0.12."""
    s = length / 8.0
    hull = ctx.car_color(color)
    trim = ctx.accent(accent_color)
    dark = ctx.std["metal_dark"]
    glass = ctx.std["glass"]

    def P(lx, lz):
        return qrot_local(x, z, lx * s, lz * s, yaw)

    def B(mat, lx, ly, lz, sx, sy, sz):
        wx, wz = P(lx, lz)
        mb.box(mat, wx, waterline + ly * s, wz, sx * s, sy * s, sz * s, yaw=yaw)

    B(hull, 0.0, 0.55, 0.0, 8.0, 0.95, 2.5)
    # pointed bow
    wx, wz = P(4.5, 0.0)
    mb.sphere(hull, (wx, waterline + 0.55 * s, wz), (0.9 * s, 0.48 * s, 1.25 * s), lat=4, lon=8)
    B(trim, 0.0, 1.08, 0.0, 7.4, 0.12, 2.56)
    B(dark, -0.3, 1.34, 0.0, 6.0, 0.25, 2.3)
    if cabin:
        B(hull, -0.7, 1.95, 0.0, 3.6, 1.15, 1.95)
        B(trim, -0.7, 2.58, 0.0, 3.9, 0.14, 2.05)
        for zs in (-1.0, 1.0):
            B(glass, -0.5, 2.08, zs, 2.4, 0.5, 0.08)
        B(glass, 1.12, 2.05, 0.0, 0.08, 0.55, 1.5)
        B(dark, -2.8, 1.8, 0.0, 0.75, 1.0, 0.75)
        B(trim, -2.8, 2.38, 0.0, 0.5, 0.2, 0.5)
    B(ctx.std["neon_white"], 4.0, 0.92, 0.6, 0.14, 0.16, 0.24)
    B(ctx.std["neon_red"], -4.0, 0.92, 0.6, 0.1, 0.16, 0.24)


def add_container(ctx, mb, x, y, z, yaw=0.0, color="#ff6a3d", length=6.4, label=None):
    mat = ctx.container_color(color)
    dark = ctx.std["metal_dark"]
    wx, wz = x, z
    mb.box(mat, wx, y + 1.32, wz, length, 2.64, 2.6, yaw=yaw, top_mat=mat)
    # corrugation ribs and door bars at the two ends
    for sgn in (-1, 1):
        lx = sgn * (length / 2 + 0.03)
        px, pz = qrot_local(wx, wz, lx, 0, yaw)
        mb.box(dark, px, y + 1.32, pz, 0.06, 2.3, 2.2, yaw=yaw)
        for zz in (-0.5, 0.0, 0.5):
            px, pz = qrot_local(wx, wz, lx + sgn * 0.03, zz, yaw)
            mb.box(ctx.std["metal_light"], px, y + 1.32, pz, 0.06, 2.2, 0.09, yaw=yaw)
    for lx in (-length * 0.28, 0.0, length * 0.28):
        for zs in (-1.31, 1.31):
            px, pz = qrot_local(wx, wz, lx, zs, yaw)
            mb.box(ctx.car_color(color) if False else mat, px, y + 1.32, pz, 0.22, 2.45, 0.08, yaw=yaw)


def add_truck(ctx, mb, x, z, yaw=0.0, color="#ff9d2e", y=GROUND + 0.14, trailer=True):
    body = ctx.car_color(color)
    dark = ctx.std["metal_dark"]
    glass = ctx.std["glass"]
    white = ctx.std["neon_white"]
    red = ctx.std["neon_red"]

    def P(lx, lz):
        return qrot_local(x, z, lx, lz, yaw)

    def B(mat, lx, ly, lz, sx, sy, sz, top=None):
        wx, wz = P(lx, lz)
        mb.box(mat, wx, y + ly, wz, sx, sy, sz, yaw=yaw, top_mat=top)

    # chassis
    B(dark, 0.0, 0.75, 0.0, 10.5, 0.4, 2.2)
    if trailer:
        B(body, -1.6, 2.2, 0.0, 7.0, 2.7, 2.45, top=dark)
        B(ctx.std["neon_amber"], -1.6, 2.2, 1.24, 5.8, 0.12, 0.04)
    else:
        B(body, -1.6, 1.9, 0.0, 6.6, 2.0, 2.3, top=dark)
    # cab
    B(ctx.car_color("#e8eef5"), 3.6, 1.85, 0.0, 2.6, 2.3, 2.35, top=body)
    B(glass, 4.55, 2.3, 0.0, 0.72, 0.75, 2.1)
    B(body, 3.2, 2.85, 0.0, 0.4, 0.5, 1.6)
    for lx in (-3.6, -2.2, 2.8, 4.2):
        for lz in (-1.05, 1.05):
            B(dark, lx, 0.42, lz, 1.0, 0.82, 0.34)
    for lz in (-0.72, 0.72):
        B(white, 4.93, 1.1, lz, 0.08, 0.25, 0.36)
        B(red, -5.12, 1.1, lz, 0.08, 0.22, 0.34)


def add_fence(mb, ctx, pts, y=GROUND, height=1.3, mat=None, accent=None, post_every=6.0):
    mat = mat if mat is not None else ctx.std["metal_dark"]
    for (a, b) in zip(pts, pts[1:]):
        l = math.hypot(b[0] - a[0], b[1] - a[1])
        if l < 0.1:
            continue
        yaw = math.atan2(-(b[1] - a[1]), b[0] - a[0])
        cx, cz = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        mb.box(mat, cx, y + height * 0.55, cz, l, 0.1, 0.1, yaw=yaw)
        mb.box(mat, cx, y + height * 0.98, cz, l, 0.1, 0.12, yaw=yaw)
        n = max(2, int(l / post_every) + 1)
        for i in range(n):
            t = i / (n - 1)
            px, pz = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
            mb.box(mat, px, y + height / 2, pz, 0.18, height, 0.18)
        if accent is not None:
            mb.box(accent, cx, y + height + 0.06, cz, l, 0.07, 0.08, yaw=yaw)
