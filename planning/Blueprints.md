# SABLE-WAKE — Blueprints and Crafting

## 1. Blueprint Items

### 1.1 Structure
- **Tier**: Rare or Epic
- **Part**: Chassis, Core, Legs, Arms, or a mech weapon family
- **Example names**: «Rare Legs blueprint», «Epic Rocket Pod blueprint»

### 1.2 Carry and Exfil Rules
- **Carry**: 1 slot
- **On exfil**: Blueprint adds its part to «Unlocked blueprints» in the save file
- **On death**: Blueprint is lost (cannot be recovered)
- **Duplicate copies**: No effect — one unlock still allows crafting
- **During a raid**: Blueprint picked up cannot be crafted until the raid ends

### 1.3 Blueprint Sources
| Source | Blueprint Chance |
|--------|-----------------|
| Primary vault top item | 30% (Rare 50%, Epic 50%) |
| Office safe | 5% (Rare 75%, Epic 25%) |
| Arena prizes: Junkyard Bouts | 5% |
| Arena prizes: Circuit | 15% |
| Arena prizes: Prime Circuit | 35% |
| Arena prizes: Championship | 60% |

### 1.4 Crafting Bench (Phase 13)
| Part Tier | Scrap Cost | Blueprint Required |
|-----------|-----------|-------------------|
| Uncommon | 200 scrap | None |
| Rare | 250 scrap | Must have blueprint |
| Epic | 500 scrap | Must have blueprint |

- Crafting adds part to stash
- Blueprint is not consumed (can craft same part again)
- Disabled button shows reason: «Need blueprint» or «Need 250/500 scrap»

### 1.5 Blueprint Logic
1. Find blueprint in vault or safe → exfil → Garage → check list → craft
2. Carry a blueprint into raid → lose on death → stash not unlocked
3. Exfil with duplicate copy → no extra effect
4. Craft same part twice → two parts in stash

## 2. Blueprint Test Checklist

1. Find a Rare blueprint in primary vault → exfil → open Garage → craft 250 scrap → check part in stash ✓
2. Carry a blueprint into raid → die → check blueprint lost, stash unchanged ✓
3. Find a duplicate blueprint copy → check crafting unaffected ✓
4. Try crafting without blueprint → button disabled, shows «Need blueprint» ✓
5. Epic craft with 500 scrap → part tier and weapon family match blueprint name ✓
6. Press F10 → 100 vault top rolls check blueprint in ~30 rolls, office safes ~5 rolls ✓
