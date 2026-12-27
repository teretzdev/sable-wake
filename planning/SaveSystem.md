# SABLE-WAKE — Save System

## 1. Save File
- **Path:** `Application.persistentDataPath/save.json`
- **Format:** JSON, `saveVersion: 1`
- Write on every change
- Load on boot
- If file is bad, start a new save

## 2. Core Save State

```json
{
  "version": 1,
  "scrap": 0,
  "fuelCells": 2,
  "repairKits": 0,
  "wrecked": false,
  "equipped": ["chassis", "core", "legs", "arms", "weaponL", "weaponR"],
  "stash": {
    "parts": ["chassis:common", "core:common", "legs:common", "arms:common", "weaponL:machine-gun", "weaponR:scatter-cannon", "chassis:uncommon", ...],
    "cards": ["primary-vault-card"],
    "blueprints": ["rare-legs-blueprint"],
    "gear": [],
    "loadout": null
  }
}
```

## 3. State That Persists Between Phases

| Phase | Added State |
|-------|-------------|
| Phase A | Equipped parts, stash parts, scrap, fuel cells, repair kits, wrecked flag |
| Phase B | Stash: key cards, carried loot |
| Phase C | Stash: gear (armor, rig, attachments, ammo, medkits, grenades, shield belt), loadout, unlocked blueprints, league that wrecked the mech, Championship win flag |

## 4. Phase A Starter Save

- All 6 Common parts equipped
- Rating: 12
- 2 fuel cells
- 0 scrap
- 0 repair kits
- Not wrecked

## 5. Load Rules

1. Load on boot
2. If file is bad → start new save
3. Missing fields (old save) → fill with defaults
4. New Game → reset everything

## 6. State Transitions

| Event | Result |
|------|--------|
| Junkyard exit | Junk breaks into scrap. Parts, fuel, repair kits go to stash. Bag cleared. |
| Raid exfil | Carried items, unused cards, scrap go to stash. Blueprints unlock. Fuel not refunded. |
| Raid death or 18:00 | Carried items and cards lost. Stash not touched. |
| Arena loss | No prize. Wrecked flag set. Repair needed. |
| Arena draw | No prize, no repair. Wager stake returns. |
| Junkyard death or gate close | Haul lost. No stash items lost. |
| Mech repair | Wrecked flag clears (scrap −60, or 1 kit used). |

---

## Test Checklist

1. Exit Play and re-enter → all state matches ✓
2. Break the save file with wrong text → new save, no crash ✓
3. New Game → back to starter save ✓
4. Phase transitions → new fields added with defaults ✓
5. After raid exfil → carried items and unused cards return to stash ✓
6. After raid death → carried items lost, stash unchanged ✓
7. Arena loss → wrecked, repair button shows league cost ✓
8. Repair with kit → kit used, wrecked cleared ✓
9. Repair without kit → scrap cost, wrecked cleared ✓
10. Championship win flag saved ✓
