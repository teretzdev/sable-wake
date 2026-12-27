# SABLE-WAKE GAME DESIGN DOCUMENT

## Version 0.1 - Draft

### 1. Core Gameplay Loops

#### 1.1 The Junkyard Loop (Gather)
- **Goal:** Collect parts, fuel, and scrap to build your mech and prepare for the Arena.
- **Safe Zone:** Always open, no locked doors, no vaults.
- **Run Time:** 10 minutes.
- **Layout:** 6 sections with 8 junk nodes each. Section 6 contains the wreck node (best scrap).
- **Scavengers:** 8 rival scavengers (goblins and raiders) spawn in sections 3-6, contesting best nodes.
- **Crusher:** Orange crusher sweeps sections 1-6 in order, every 90 seconds (10s warning, 3s slam).
- **Exit:** Truck at gate. Hold 5 seconds to leave. Gate closes at 10:00, losing your haul.
- **Payout:** Junk breaks into scrap automatically. Parts, fuel, and repair kits go to your stash.

#### 1.2 The Raid Loop (Contest)
- **Goal:** Find parts, cards, blueprints, and fight other players for mech parts and blueprints.
- **Entry Cost:** 1 fuel cell.
- **Duration:** 18 minutes.
- **Risk:** Everything you carry is lost on death or at 18:00.
- **Exfil Types:**
  - **Standard:** 03:00-15:00 (10s channel)
  - **Quiet:** All raid (15s channel, far from vaults)
  - **Hot:** Opens at 12:00 or when primary vault opens (10s channel, near vault)
- **Room Types:**
  - **Primary Vault:** 20s hold, global alarm, best loot (blueprints, epic parts, epic weapons)
  - **Secondary Vault:** 5s hold, medium loot (rare parts, fuel, gear)
  - **Armory:** 8s hold, personal weapons, armor, attachments
  - **Motor Pool:** 15s hold, heavy mech parts
  - **Side Rooms:** Open or break-in (3-5s), low loot
- **Key Cards:** 4 types (Primary, Secondary, Armory, Motor Pool). Carry up to 2 cards. Cards ping their doors on pickup and map.
- **Loot Tables:** Each room type has specific loot tables with scrap, parts, and cards.

#### 1.3 The Arena Loop (Prove)
- **Goal:** Fight your built mech against a rival in a 1v1 match.
- **Entry:** 1 fuel cell (2 with overdrive), mech rating ≥ league minimum, all 6 slots filled.
- **Match:** 1v1, 3:00 clock. First mech down loses. Equal health = draw.
- **Win:** Take prize (scrap, part, blueprint) based on league.
- **Lose:** No prize. Mech wrecked, pay repair cost (scrap or repair kit).
- **Wager:** Stake scrap (50-500) at fight load. Win: 2× stake + prize. Lose: stake gone + repair cost.
- **Overdrive:** Optional 4s boost (+40% fire rate, +25% speed, no heat) using extra fuel cell.

### 2. Mech System

#### 2.1 Mech Structure
- **6 Part Slots:** Chassis, Core, Legs, Arms, Weapon L, Weapon R
- **Part Tiers:** Common (2), Uncommon (3), Rare (5), Epic (8)
- **Mech Rating:** Sum of all 6 part ratings
- **Starter Mech:** All Common parts, rating 12

| Part | Common | Uncommon | Rare | Epic |
|------|--------|----------|------|------|
| Chassis | 1,000 HP | 1,250 HP | 1,600 HP | 2,000 HP |
| Core | 60 Energy | 80 Energy | 110 Energy | 150 Energy |
| Legs | 5 m/s | 6 m/s | 7 m/s | 8 m/s |
| Arms | 40 damage | 60 damage | 90 damage | 130 damage |
| Weapons | ×1.0 | ×1.2 | ×1.45 | ×1.8 |

#### 2.2 Part Tiers & Ratings
| Tier | Rating | Health | Energy | Speed | Punch | Weapon Damage |
|------|--------|--------|--------|-------|-------|---------------|
| Common | 2 | 1,000 | 60 | 5 m/s | 40 | ×1.0 |
| Uncommon | 3 | 1,250 | 80 | 6 m/s | 60 | ×1.2 |
| Rare | 5 | 1,600 | 110 | 7 m/s | 90 | ×1.45 |
| Epic | 8 | 2,000 | 150 | 8 m/s | 130 | ×1.8 |

### 3. Progression System

#### 3.1 Leagues & Prizes
| League | Min Rating | Scrap | Part | Blueprint | Wager | Repair |
|--------|------------|-------|------|-----------|-------|--------|
| Junkyard Bouts | 0 | 150-300 | 1 Common/Uncommon | 5% | 50 | 60 |
| Circuit | 18 | 400-700 | 1 Rare | 15% | 100 | 120 |
| Prime Circuit | 28 | 900-1,500 | 1 Epic | 35% | 200 | 220 |
| Championship | 40 | 2,000-3,000 | 1 Epic + Champion's Chassis | 60% | 500 | 350 |

- **Part Kind:** Chassis, Core, Legs, Arms, or Mech weapon (20% each)
- **Blueprint Tier:** Rare in Junkyard Bouts/Circuit; Epic in Prime/Championship
- **Champion's Chassis:** Epic, rating 8, health 2,200. First Championship win only.

### 4. Game Phases

#### Phase A: The Spine (Junkyard → Garage → Arena)
**Goal:** Prove the game loop: get parts, build mech, win arena.

**Step 1 - Parts and Garage**
- Build 6 slot list and tier list
- Create 24 PartDefinition assets (4 tiers × 6 parts)
- Implement stat rules and rating calculation
- Build box mech with 6 slots showing rating changes
- Save/load system with JSON file
- Starter save: 6 Common parts, rating 12, 2 fuel cells

**Step 2 - Arena Fight**
- Build 80×80 arena with pillars and catwalks
- Implement player controls and movement
- Implement weapons with heat system
- Build Rustfang rival (all Common, Brawler)
- Implement match rules (3:00 clock, health loss, draw)
- Add HUD elements (HP, clock, heat, win/loss states)

**Step 2 - Junkyard Run**
- Build 6 sections with colored pads
- Implement junk nodes (2.5s hold for 2 slots, wreck node 4 slots)
- Implement crusher (90s cycle)
- Implement scavengers (60 HP, 3 m/s, 10 damage/s at 2m)
- Implement truck exit (5s hold)
- Implement payout system

**Step 3 - Loop Closure**
- Add fuel entry (1 cell per arena)
- Add repair system (60 scrap or 1 kit)
- Add part bench (200 scrap for Uncommon)
- Add league gate (rating thresholds)
- Save/load persistence

#### Phase B: The Raid Layer
**Goal:** Add raid loop with full maps, enemies, and loot.

**Setup Common to Phase B**
- New scene: Raid_MechaDepot (90×90 m)
- Reuse Phase A systems: save, stash, controller, HUD
- Add key cards (4 types, 1 slot each)
- Add garage card picker (up to 2 cards)

**Step 5 - Map & Room Roll**
- Build map definition asset with 12+ spots
- Implement mission manager roll (1 primary, 1 secondary vault, 1-2 armories, 1-2 motor pools, 2-4 side rooms)
- Implement briefing panel (room types, not spots)

**Step 6 - Locked Doors & Cards**
- Implement 4 door types with hold times
- Implement card items and stash storage
- Add map overlay with pings
- Add card pickup from loot

**Step 7 - Primary Vault Alarm**
- Add alarm banner (4s) when door opens
- Add 30s map marker
- Add zone names (12 spots)
- Add vault container timing

**Step 8 - Raid Loot**
- Implement full loot tables for all room types
- Add 8-slot bag with slot sizes
- Implement heavy part slow (8% per part)
- Implement card ping system

**Step 9 - Exfil & Loss**
- Implement 3 exfil types with clock rules
- Add payout summary (stash update)
- Implement loss conditions (death, timer)
- Remove debug tools (F7-F11, debug Leave)

#### Phase C: Content and Depth
**Goal:** Complete the game with full content, traders, blueprints, and all 7 maps.

**Step 10 - Full Rooms & Tables**
- Replace Phase B placeholders with full tables
- Add 8 personal weapons and 21 gear items
- Implement side room types (Tool shed, Fuel store, etc.)
- Implement armory and motor pool tables
- Add loose crates (10 per map)
- Complete vault tables with blueprint rolls

**Step 11 - Leagues & Rivals**
- Add 4 leagues with prize tables
- Add 13 rival pilots with styles, builds, and skill levels
- Implement rival brain (5 checks/second + style rules)
- Add wagers, overdrive, and repair costs

**Step 12 - Remaining Maps**
- Build 6 additional maps (Raiders Base, Cyberpunk City, etc.)
- Implement map traits and enemy types
- Add exfil types per map
- Build Garage raid screen

**Step 13 - Blueprints, Crafting & Traders**
- Add blueprint items (Rare/Epic + part)
- Implement crafting bench (200/250/500 scrap)
- Add trader stalls (cards, fuel, gear for scrap)
- Add Goblin Town with trader stalls

**Step 14 - Loadout & Personal Gear**
- Add loadout screen (Weapon, Attachment, Armor, Rig)
- Add personal weapons with fixed tiers
- Add attachments (Scope, Grip, Suppressor)
- Implement gear effects (Armor, Rig, Medkit, Grenade, Shield Belt)
- Implement loadout save and loadout loss on death

### 5. Technical Implementation Plan

#### 5.1 Phase A (Spine)
- Unity 6 or 2022 LTS, 3D template
- Three scenes: Garage, Arena, Junkyard
- Save file: JSON at Application.persistentDataPath/save.json
- PartDefinition ScriptableObject with stats and tier multipliers
- UI: TextMeshPro, Input System package
- Test keys (F1-F6) for development only

#### 5.2 Phase B (Raid)
- New scene: Raid_MechaDepot (90×90 m)
- Reuse Phase A systems with raid-specific logic
- Add 6 raider types (60 HP, 3 m/s, 10 dps at 2m)
- Implement 3 exfil types with clock rules
- Add 10 loose crates per map

#### 5.3 Phase C (Content)
- Add 7 raid maps with traits and enemy types
- Add 13 rival pilots with styles and builds
- Implement blueprints, crafting, and traders
- Implement full loadout system

### 6. Development Milestones

| Phase | Goal | Deliverable |
|-------|------|-------------|
| Phase A | Core gameplay loop | Playable junkyard → garage → arena loop |
| Phase B | Raid layer | Full raid map with loot and exfil |
| Phase C | Content completion | 7 maps, 13 rivals, blueprints, traders |

### 7. Development Notes

- **Build Order:** Follow the phased approach strictly. Do not start the next phase until the current phase tests pass.
- **Testing:** Each step has specific test criteria. Verify all tests pass before proceeding.
- **Keys:** Use only F1-F6 for development. Remove all debug keys before Phase C.
- **Save System:** Persist all state changes. Load on boot. New Game resets everything.
- **Performance:** Keep initial build simple (boxes, placeholders). Add art and polish later.

### 8. Next Steps

1. Begin Phase A: Build the garage with part slots and mech build system
2. Implement Step 1 tests to validate parts, ratings, and save system
3. Proceed to Step 2 once Step 1 tests pass
4. Continue through all 4 steps of Phase A before starting Phase B

The game design is now fully documented. Development can begin with Phase A, starting with the garage and part system.