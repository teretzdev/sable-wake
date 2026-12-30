# Sable Wake - Master Asset Index

*Generated from raw/output/ and planning docs. For three-zone co-op game: Modern/Sci-fi/Fantasy.*

---

## 1. Map Assets

| File | Zone | Description | Key Landmarks |
|---|---|---|---|
| `raw/output/01-town-map-base.png` | All zones (base) | Marrow Bay compact port city, River Marrow, Old Bridge, Lantern Ring | Old Bridge, Grand Central Tower, The Docks, The Vault, Market Row, The Undercroft, Glasshouse, Harbor Light |
| `raw/output/01-town-map-base.svg` | All zones (base) | SVG version of above | - |
| `raw/output/01-town-map-marrowhold.png` | Fantasy | Rune-warded fantasy Marrowhold | Same landmarks, rune-inscribed versions |
| `raw/output/01-town-map-marrowhold.svg` | Fantasy (SVG) | - | - |
| `raw/output/01-town-map-marrow-grid.png` | Sci-fi | Neon cyberpunk Marrow Grid | Same landmarks, neon/spire versions |
| `raw/output/01-town-map-marrow-grid.svg` | Sci-fi (SVG) | - | - |

### Zone-mirrored maps

Named `<basename>_<zone>_<variant>` per the visual style guide naming convention; rounded/organic per zone style.

| File | Zone | Description |
|---|---|---|
| `raw/output/modern/modern_town-map-base.png` | Modern | Zone-mirrored Marrow Bay, rounded/organic |
| `raw/output/modern/modern_town-map-base.svg` | Modern (SVG) | - |
| `raw/output/sci-fi/grid_town-map-marrow-grid.png` | Sci-fi | Zone-mirrored Marrow Grid, rounded/organic |
| `raw/output/sci-fi/grid_town-map-marrow-grid.svg` | Sci-fi (SVG) | - |
| `raw/output/fantasy/hold_town-map-marrowhold.png` | Fantasy | Zone-mirrored Marrowhold, rounded/organic |
| `raw/output/fantasy/hold_town-map-marrowhold.svg` | Fantasy (SVG) | - |

The folders `raw/output/modern/`, `raw/output/sci-fi/`, and `raw/output/fantasy/` hold renamed copies of the root design docs and data files, named with a zone prefix.

---

## 2. Shop Designs

| File | Zone | Breach Types | Description |
|---|---|---|---|
| `raw/output/02-shop-rift-and-co.md` | All | Timed gates, Keyed gates | "Rift and Co" - sells phase watches, stabilizer suits, charms |
| `raw/output/03-shop-the-gateworks.md` | All | Keyed gates, Unstable gates | "The Gateworks" - key items, zone anchors, hints |
| `raw/output/04-shop-the-threshold.md` | All | Crew gates, Timed gates | "The Threshold" - anchors, hazard tools, repeat-run stabilizers |

**Mirrored Slot Variants:**
- Modern: Phone interface, Dollar currency, Gun weapons
- Sci-fi: Scanner interface, Chip currency, Energy weapon UI  
- Fantasy: Spellbook interface, Crown currency, Spell UI

---

## 3. Dungeon/Quest Assets

| File | Type | Zone Variants | Mission Ties |
|---|---|---|---|
| `raw/output/06-dungeon-the-hinge.md` | Dungeon layout | All three | Mission: "The Vault" split-party heist |
| `raw/output/07-story-three-faced-saint.json` | Story fragment | All three | Lore: three aspects of the saint |
| `raw/output/08-quest-the-three-faced-trial.md` | Quest outline | All three | Mission corporate espionage "Three records" |
| `raw/output/10-monster-stitched-colossus.json` | Monster | All three | Combat encounter |
| `raw/output/11-magic-item-hinge-key.json` | Magic item | All three | Keyed gate progression |
| `raw/output/12-puzzle-room-dial-lock.md` | Puzzle | All three | Breach-type puzzles |
| `raw/output/13-trap-the-encore.md` | Trap | All three | Hazard tools needed |
| `raw/output/14-encounter-raid-on-marrow-house.md` | Raid encounter | All three | Large-scale breach event |

---

## 4. NPCs & Characters

| File | Zone | Role |
|---|---|---|
| `raw/output/09-npc-doctor-lazarus-marrow.md` | All | NPC with zone-specific role |
| (Additional NPCs to be documented from src/scripts/) |

---

## 5. Visual Language & Style Guide

### Color Palettes

| Zone | Primary | Secondary | Accent |
|---|---|---|---|
| **Modern** | Soot gray (#2A2A2A), rust orange (#B45F06) | Wet cobblestone brown (#4A3B2D) | Dock bell bronze (#CD7F32) |
| **Sci-fi** | Neon black (#0A0A0A), cold steel (#7F7F7F) | Acid green (#66FF00), electric blue (#7FFFD4) | Signal pylons orange (#FF9900) |
| **Fantasy** | Old stone (#8B7355), copper (#B87333) | Rune gold (#FFD700), forest green (#228B22) | Ward silver (#C0C0C0) |

### Line Weights & Detail Levels

- **Base maps**: 1-2px strokes, moderate detail
- **Shop layouts**: 2-3px, clearer labels
- **UI elements**: 1px minimum, high contrast
- **Breach indicators**: 3px dashed, animated glow (sci-fi) or rune pulse (fantasy)

### Mirrored Slot Visuals

| Slot | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Ride** | Car sprite, grille detail | Hover bike, glow trails | Mount, barding/armor |
| **Weapon** | Gun muzzle flash, recoil | Energy weapon, particle trail | Spell, rune circle |
| **Law** | Police car light bar | Security bot, red scan | Guard patrol paths |
| **Info tool** | Phone screen, maps | Scanner HUD | Spellbook pages, riftglass |
| **Currency** | Dollar bills, $ symbols | Data chips, credit icons | Crowns, seal impressions |

---

## 6. Breach Gate Types

| Type | Modern Visual | Sci-fi Visual | Fantasy Visual |
|---|---|---|---|
| **Timed Gate** | Circular portal with countdown digits | Holographic ring, pulse animation | Rune circle, glow fading |
| **Keyed Gate** | Keycard slot, modern lock | Data core interface, cipher panel | Rune pedestal, glyph activation |
| **Unstable Gate** | Cracking reality effect | Glitching pixel grid | Shattering stone, spark effect |
| **Crew Gate** | Three anchor points, hand positions | Three nodes, energy convergence | Three rune spots, circle complete |

---

## 7. Zone-Specific Hazard Tools

| Hazard | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| **Thermal** | Filter mask (smog/chemical) | Thermal coat (heat/exposure) | Ward charm (magic saturation) |
| **Gravity** | None (standard) | Filter mask (zero-G debris) | Ward charm (portal sink) |
| **Magic-null** | None | Filter mask (energy storm) | Ward charm (anti-magic zone) |

---

## 8. Cross-Zone Mission Types & Visual Cues

| Mission | Player Split | Key Visual Elements |
|---|---|---|
| **The Vault** | One player per zone | Same map spot, three different locks/terminals |
| **Flush the target** | Two zones push, one waits | Target moving between zones, gate transition |
| **Three records** | Each zone steals one part | Modern file / Sci-fi data core / Fantasy ledger |
| **Noise and grab** | A makes noise, B steals, C escapes | Distraction effects in one zone, theft in another |
| **Crossing** | Two teams repair breach from inside | Breach repair mini-game, both sides working |

---

## 9. Planned but Not Yet in raw/output/

- Zone-specific shop exterior designs (modern storefront / sci-fi neon facade / fantasy guildhall)
- Breach gate animated sprites (timed/keyed/unstable/crew)
- Zone anchor icons (small symbols for UI minimaps)
- Stabilizer suit visuals (modern jumpsuit / sci-fi exo-armor / fantasy robes)
- Player avatar silhouettes (modern / sci-fi / fantasy styles)

---

## 10. Usage Notes

- **All maps share identical geometry** - only aesthetics differ (stone/neon/runes)
- **Landmark positions are fixed** - Old Bridge always at same coords, etc.
- **Breach types use same rules** across all zones - only visuals change
- **UI elements should use zone-appropriate icons** (phone vs scanner vs spellbook)
- **Color coding helps players identify zone** at a glance in co-op play

---

*Last updated: December 2025*
*Source: raw/output/ files + planning/docs/ folder*