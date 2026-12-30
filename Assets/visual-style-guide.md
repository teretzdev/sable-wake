# Sable Wake - Visual Style Guide

*For three-zone co-op game: Modern | Sci-fi | Fantasy*

---

## Color System

### Modern Layer
- **Base**: `#2A2A2A` (soot gray)
- **Rust/Accent**: `#B45F06` (rust orange)
- **Cobblestone**: `#4A3B2D` (wet stone brown)
- **Dock Bell Bronze**: `#CD7F32`
- **Window/Glass**: `#F0E68C` (khaki, for light contrasts)
- **Night Sky**: `#0D1B2A` (deep blue-black)

### Sci-fi Layer
- **Base**: `#0A0A0A` (neon black)
- **Cold Steel**: `#7F7F7F` (metal gray)
- **Acid Green**: `#66FF00` (tech accent)
- **Electric Blue**: `#7FFFD4` (signage, holograms)
- **Signal Orange**: `#FF9900` (warning/pylons)
- **Neon Pink**: `#FF1493` (street signs, ads)

### Fantasy Layer
- **Base**: `#8B7355` (old stone)
- **Copper**: `#B87333` (roofs, copper elements)
- **Rune Gold**: `#FFD700` (magic, important glyphs)
- **Forest Green**: `#228B22` (wards, herbs, nature)
- **Ward Silver**: `#C0C0C0` (rune borders, chain links)
- **Midnight Purple**: `#191970` (night magic, deep wards)

---

## Asset Naming Convention

### Base Format: `<basename>_<zone>_<variant>.<ext>`

| Zone Prefix | Example |
|---|---|
| `modern_` | `modern_town-map-base.png` |
| `sci-fi_` / `grid_` | `sci-fi_town-map-marrow-grid.png` |
| `fantasy_` / `hold_` | `fantasy_town-map-marrowhold.png` |

### Example Conversions

| Original File | New Modern Name | New Sci-fi Name | New Fantasy Name |
|---|---|---|---|
| `01-town-map-base.png` | `modern_town-map-base.png` | `grid_town-map-marrow-grid.png` | `hold_town-map-marrowhold.png` |
| `01-town-map-base.svg` | `modern_town-map-base.svg` | `grid_town-map-marrow-grid.svg` | `hold_town-map-marrowhold.svg` |
| `02-shop-rift-and-co.md` | `modern_shop-rift-and-co.md` | `sci-fi_shop-rift-and-co.md` | `fantasy_shop-rift-and-co.md` |
| `06-dungeon-the-hinge.md` | `modern_dungeon-the-hinge.md` | `sci-fi_dungeon-the-hinge.md` | `fantasy_dungeon-the-hinge.md` |

---

## UI Element Specifications

### Breach Gate Icons (32x32 px)

| Type | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Timed** | ⏳ white on dark gray | ⏳ glowing neon green | ⏳ rune-etched on stone |
| **Keyed** | 🔑 keyhole silhouette | 🔑 data pad icon | 🔑 rune pedestal |
| **Unstable** | ⚡ cracking effect | ⚡ glitch/tear effect | ⚡ shattering stone |
| **Crew** | 👥 three handprints | 👥 three node dots | 👥 three rune circles |

### Zone Anchor Icons (16x16 px)

- **Modern**: Stylized phone silhouette
- **Sci-fi**: Scanner grid node
- **Fantasy**: Spellbook open page

### Stabilizer Suit Icons

- **Modern**: Jumpsuit with utility belt
- **Sci-fi**: Exo-frame with cold-core unit
- **Fantasy**: Robes with woven wards

### Currency Icons (for UI hud)

- **Modern**: `$` dollar sign, green/black
- **Sci-fi**: Chip/coin with circuit pattern
- **Fantasy**: Crown with rune engraving

---

## Map Consistency Rules

### Fixed Landmark Positions

All three zones share EXACT same landmark coordinates:

| Landmark | X | Y | Modern Look | Sci-fi Look | Fantasy Look |
|---|---|---|---|---|---|
| **Old Bridge** | 500, 300 | stone arch | black alloy span | rune-carved arch |
| **Grand Central Tower** | 1200, 200 | office tower | corporate nexus | city keep tower |
| **The Docks** | 800, 100 | cargo docks | freight terminal | guild quay |
| **The Vault** | 300, 400 | old vault | data crypt | treasury hall |
| **Market Row** | 600, 500 | night market | cyberbazaar | guild market |
| **The Undercroft** | 100, 350 | subway tunnels | static conduits | catacombs |
| **Glasshouse** | 700, 600 | greenhouse | biolight conservatory | herbward garden |
| **Harbor Light** | 0, 700 | lighthouse | signal array | ward-tower |

### Breach Entry Points

- Breaches always open at predetermined map locations
- Same locations in all three zones, different visuals
- Players see "their zone's" version when entering

---

## Mirrored Slot Visual Assets

### Ride Types (same slot, different skin)

| Asset | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Car** | `car_sprite.png` | `hoverbike_sprite.png` | `mount_sprite.png` |
| **Grille/Detailed** | Grille texture, headlights | N/A | N/A |
| **Glow Effects** | N/A | Neon underglow, exhaust trail | N/A |
| **Barding/Armor** | N/A | N/A | Horse barding, rider armor |

### Weapon Types

| Asset | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Gun** | `pistol_sprite.png` | `energy_rifle_sprite.png` | `wand_sprite.png` |
| **Muzzle Flash** | Yellow/white sprite | Blue/green particle | Gold rune flare |
| **Ammo Counter** | Bullets count | Energy bar | Rune charges |

### Law Enforcement

| Asset | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Car** | Police cruiser, light bar | Security bot, red scan | Guard patrol wagon |
| **Uniform Color** | Navy blue | Dark gray/blue | Dark green/brown |
| **Identification** | Badge number | ID chip, barcode | Insignia, crest |

### Info Tools

| Asset | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Phone** | Smartphone, screen on | Handheld scanner | Spellbook, riftglass |
| **Display** | Maps, contacts | HUD overlay, data stream | Text, moving diagrams |
| **Interaction** | Touch screen, buttons | Voice command, gestural | Spell recitation, rune touching |

### Currency Symbols (HUD)

| Asset | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Icon** | `$` green/black | `⚡` chip, circuit lines | `✦` crown, rune circle |
| **Animation** | None | Pulse glow | Sparkle fade |

---

## Texture & Material Guidelines

### Modern Layer Textures
- **Concrete**: Slightly wet, smudge marks, oil stains
- **Metal**: Rust, peeling paint, weathering
- **Glass**: Fogged, cracked, streetlight reflections
- **Fabric**: worn, patched, utility-style

### Sci-fi Layer Textures
- **Neon**: Glow emission, phosphor burn patterns
- **Circuit boards**: Etched lines, component labels
- **Metal**: Polished with wear marks, glowing edges
- **Plastic/Resin**: Translucent, color-tinted, scratches

### Fantasy Layer Textures
- **Stone**: Rough-hewn, moss patches, weathering
- **Wood**: Carved grain, candle wax drips, wear
- **Runes**: Gold/ silver leaf, glowing when active
- **Fabric**: Velvet, silk, rope, tassels

---

## Lighting & Shadows

### Modern
- **Street lights**: Yellow-orange, pooled pools of light
- **Shadows**: Long, crisp, evening late-day sun
- **Neon**: Glow bleeding into surroundings
- **Reflections**: Wet pavement after rain

### Sci-fi
- **Neon signs**: Pink/blue/cyan emission
- **Holographic**: Semi-transparent, animated
- **Blacklight**: Minimal, selective glowing elements
- **Shadows**: Soft, ambient, multiple light sources

### Fantasy
- **Candle/ fireplace**: Warm orange/ yellow, dancing flames
- **Rune glow**: Soft ambient pulse when active
- **Moonlight**: Cool blue, filtered through leaves
- **Shadows**: Soft, magical, sometimes absent (glowing objects)

---

## Transition Effects (Zone Changes)

### Breach Activation
1. **Screen fade** to zone-appropriate color
2. **Particle effect** (dust/ sparks/ glitch)
3. **Sound cue** (different per zone)
4. **Player reappearance** in corresponding map spot

### Cross-Zone Communication
- **Voice modulation** based on current zone
- **Visual cue** showing which zone each player is in
- **Mini-map** with all three zone layers toggleable

---

## Asset Organization in Game Engine

```
Assets/
├── Maps/
│   ├── modern_town-map-base.png
│   ├── grid_town-map-marrow-grid.png
│   └── hold_town-map-marrowhold.png
│   └── ... SVGs
├── UI/
│   ├── breach-gates/
│   │   ├── timed_modern.png
│   │   ├── timed_sci-fi.png
│   │   └── timed_fantasy.png
│   ├── zone-anchors/
│   │   ├── modern.png
│   │   ├── sci-fi.png
│   │   └── fantasy.png
│   ├── currency/
│   │   ├── dollar.png
│   │   ├── chip.png
│   │   └── crown.png
│   └── ... other UI elements
├── Characters/
│   ├── modern_player.png
│   ├── sci-fi_player.png
│   └── fantasy_player.png
├── Items/
│   ├── weapons/
│   │   ├── modern_gun.png
│   │   ├── sci-fi_rifle.png
│   │   └── fantasy_wand.png
│   ├── rides/
│   │   ├── modern_car.png
│   │   ├── sci-fi_bike.png
│   │   └── fantasy_mount.png
│   └── tools/
│       ├── modern_stabilizer.png
│       ├── sci-fi_suit.png
│       └── fantasy_robes.png
�── Docs/
    ├── visual-style-guide.md
    └── asset-index.md
```

---

## Quick Conversion Checklist

When adding new assets, verify:

- [ ] File follows `<name>_<zone>_<description>.<ext>` naming
- [ ] Color palette matches zone system
- [ ] Line weights appropriate for zoom level
- [ ] Key landmarks at correct positions (if map)
- [ ] UI elements readable at 16px minimum
- [ ] Mirrored slots have consistent positioning across zones
- [ ] Breach types have zone-appropriate visuals
- [ ] Currency symbols distinct but thematically linked

*Guide version: 1.0 - Generated from project planning docs*