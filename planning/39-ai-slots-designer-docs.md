# AI Slots — Designer Documentation

**Save version**: v2 (additive migration from v1 — no data loss)
**File**: `Assets/Scripts/Rules/Parts.cs` (runtime model), `Assets/Scripts/Rules/SaveRules.cs` (save/inventory), `Assets/Scripts/Rules/GarageRules.cs` (inventory ops), `Assets/Scripts/UI/GarageUI.cs` (blueprint editor UI)

---

## 1. Overview

AI slots are a parallel attachable system alongside the existing 6 part slots on each mecha. Each chassis tier has a fixed number of AI slots of specific sizes, and each slot can hold one AI module. Modules draw power from a per-mech AI power budget. Modules can be equipped, unequipped, and toggled active/inactive from the garage (blueprint editor).

AI modules think autonomously: Combat modules handle targeting, Nav modules handle pilot-assist/navigation, Support modules handle recon and autonomous actions.

---

## 2. AI Slot Standards

### 2.1 Slot sizes

| Size | Value | Typical power draw range |
|------|-------|--------------------------|
| Small | 0 | 25–40 W |
| Medium | 1 | 40–50 W |
| Large | 2 | 50–60 W |

A module can only be equipped into a slot of matching size (Small→Small, Medium→Medium, Large→Large).

### 2.2 Chassis tier → AI slot configuration

| Tier | Slots | Size config | Power budget |
|------|-------|-------------|--------------|
| Common | 2 | Small, Small | 50 W |
| Uncommon | 3 | Small, Small, Small | 75 W |
| Rare | 2 | Medium, Medium | 100 W |
| Epic | 2 | Large, Medium | 150 W |

### 2.3 Module types

| Type | Purpose | Example behavior |
|------|---------|------------------|
| Combat | Targeting and weapon priority | `target_priority_high_value`, `target_priority_nearest` |
| Nav | Pilot-assist and navigation | `obstacle_avoidance` |
| Support | Recon and autonomous actions | `recon_sweep` |

---

## 3. Module Creation (AIModuleDef)

### 3.1 Definition fields

| Field | Type | Description |
|-------|------|-------------|
| `moduleId` | string | Unique identifier (e.g. `"ai_combat_02"`) |
| `name` | string | Display name (e.g. `"Brawler Combat AI"`) |
| `type` | `AIModuleType` | Combat / Nav / Support |
| `size` | `AISlotSize` | Small / Medium / Large — must match slot size |
| `powerDrawWatts` | float | Continuous power draw when active |
| `personality` | string | Flavor tag (e.g. `"Aggressive"`, `"Cautious"`) |
| `behaviorProfile` | string | Behavior key (e.g. `"target_priority_high_value"`) |
| `compatibleChassis` | string[] | Chassis keys this module works on; `null` or empty = all; `"all"` wildcard |

### 3.2 Registering a module

Add to `AIRegistry.All` in `Parts.cs`:

```csharp
new AIModuleDef(
    "ai_combat_03",           // moduleId
    "Sniper Combat AI",       // name
    AIModuleType.Combat,      // type
    AISlotSize.Medium,        // size
    48f,                      // powerDrawWatts
    "Calm",                   // personality
    "target_priority_weakest", // behaviorProfile
    new[] { "chassis:rare", "chassis:epic" } // compatibleChassis
);
```

### 3.3 Compatibility rules

- `IsCompatibleWithChassis(chassisKey)` returns `true` if `compatibleChassis` is null/empty, contains `"all"`, or contains an exact match.
- Size must match the slot size exactly.
- Total active module power draw must not exceed `aiPowerBudgetWatts`.

---

## 4. Inventory System

### 4.1 Stash inventory

AI modules owned but not yet equipped live in `SaveData.stash.aiModules` (a `List<string>` of module IDs). This is separate from the equipped `aiModuleIds[]` array on the save.

### 4.2 Equip / unequip flow

1. **Acquire** → `GarageRules.AddAiModule(save, moduleId)` adds to stash inventory.
2. **Equip** → `GarageRules.TryAssignAiModule(save, slotIndex, moduleId)`:
   - Validates size match, empty slot, ownership, power budget.
   - Removes module from stash, sets `aiModuleIds[slotIndex]` and `aiModuleActive[slotIndex] = true`.
3. **Unequip** → `GarageRules.TryUnassignAiModule(save, slotIndex)`:
   - Clears the slot, returns module to stash inventory.

### 4.3 Pre-check validation

Use `GarageRules.CanAssignAiModule(save, slotIndex, moduleId)` before attempting assignment. Returns `CraftBlock.None` if OK, or `CraftBlock.NeedScrap` if over power budget.

---

## 5. Runtime Integration (BuildMech)

When loading a save, `SaveRules.BuildMech(save)` restores AI slot state to the `Mech` runtime object:

- `mech.aiSlotCount`, `mech.aiSlotTypes[]` — from save
- `mech.aiPowerBudgetWatts` — from save
- `mech.aiModules[]` — instantiated from `aiModuleIds[]` / `aiModuleActive[]` pairs

The `Mech` provides:

| Property / Method | Description |
|-------------------|-------------|
| `AISlotCount` | Number of AI slots |
| `TotalAIPowerDraw` | Sum of power draw of active, occupied modules |
| `AIOverBudget` | `true` if total draw exceeds budget |
| `EquipAIModule(def, slotIndex)` | Equip a module into a slot |
| `UnequipAIModule(slotIndex)` | Remove module from slot |
| `SetAIModuleActive(slotIndex, active)` | Toggle module active/inactive |

Inactive modules still occupy their slot but draw 0 W.

---

## 6. Blueprint Editor UI (Garage)

The garage right column has an **AI SLOTS** panel below the stash:

- **Title**: `AI SLOTS`
- **Power line**: `POWER: 30W / 50W` (red if over budget)
- **Inventory line**: `Inventory: N module(s)` — owned but unequipped modules
- **Slot rows** (one per AI slot):
  - `Slot 1 (Small): Brawler Combat AI` — label with size and module name
  - `Slot 2 (Small) — Empty` — empty slot
  - `[OFF]` suffix if module is deactivated
  - **Equip / Unequip** button — equips first compatible module from inventory, or unequips to stash

Keyboard navigation includes AI slot equip/unequip buttons.

---

## 7. Save Format (v2)

New fields on `SaveData`:

| Field | Type | Default |
|-------|------|---------|
| `aiSlotCount` | int | 0 (v1) / starter count (v2) |
| `aiSlotTypes[]` | string[] | `["Small","Small"]` for starter |
| `aiModuleIds[]` | string[] | null → empty array |
| `aiModuleActive[]` | bool[] | null → empty array |
| `aiPowerBudgetWatts` | float | 50f |

New field on `StashData`:

| Field | Type | Default |
|-------|------|---------|
| `aiModules` | List<string> | empty list |

### v1 → v2 migration

`SaveRules.Parse()` detects `saveVersion == 1` and:
- Sets `aiSlotCount = 0`, empty `aiSlotTypes` / `aiModuleIds` / `aiModuleActive` arrays
- Sets `aiPowerBudgetWatts = 50f`
- Bumps `saveVersion` to 2

This is additive — no v1 data is lost.

---

## 8. Quick Reference for Designers

**Adding a new AI module**: Add an `AIModuleDef` to `AIRegistry.All` in `Parts.cs` with a unique `moduleId`, matching size, and reasonable `powerDrawWatts`.

**Changing chassis tier AI config**: Edit the `switch(tier)` block in `Mech.AllTier()` in `Parts.cs`.

**Changing starter AI config**: Edit `StarterAiSlotTypes` and `StarterAiPowerBudgetWatts` in `SaveRules.cs`.

**Testing AI equip/unequip**: Use the garage AI panel — equip from inventory, unequip returns to stash. Over-budget modules are rejected with a message.

**Power budget exceeded**: `AIOverBudget` becomes `true`; the UI shows `(OVER BUDGET)` in red. New modules over budget cannot be equipped.

## 9. AI × Junkyard Integration (Item 5)

Installed AI modules connect to the Junkyard run-time model (`JunkyardModel.cs`) so they affect combat, navigation, and salvage during a run.

### 9.1 Navigation — Move speed
- **Nav AI**: `+15%` move speed per active Nav module (`JunkyardModel.MoveSpeed`).
- Combat and Support modules do not affect move speed.

### 9.2 Scavenger detection — Aggro range
- **Support AI**: `+20%` scavenger detection (aggro) range per active Support module (`JunkyardModel.TickScavengers`).
- Damage taken within `ScavengerRange` is unaffected.

### 9.3 Shooting — Aim cone & targeting
- **Combat AI**: aim cone tightened by `25%` (`ShotConeDegrees × 0.75`) per active Combat module (`JunkyardModel.Shoot`).
- High-value target priority: if the Combat module's `behaviorProfile == "target_priority_high_value"`, the shooter targets the highest-HP scavenger instead of the nearest.

### 9.4 Salvage — Speed
- **Support AI**: `+25%` salvage speed per active Support module (`JunkyardModel.TickSalvage` applies `effectiveDt = dt × (1 + 0.25 × supportCount)`).

### 9.5 Helper methods
`JunkyardModel` exposes:
- `ActiveAiModules()` — reads occupied/active modules from `SaveRules.BuildMech(Save).aiModules`
- `HasAiType(AIModuleType)`, `GetCombatAi()`, `GetNavAi()`, `GetSupportAi()` — typed lookups

Test coverage: `AiJunkyardChecks()` in `Assets/Editor/RulesSelfTest.cs` verifies nav speed bonus (+15%), no speed change for combat/support, shoot result, and multi-module power budget.
