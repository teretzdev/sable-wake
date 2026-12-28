# Mecha AI Slot System — design spec

AI slots add a ninth attachable card type to the mecha model — Small/Medium/Large hardpoints drawing from the core's energy budget, feeding targeting, pilot-assist, and autonomous control. All 9 items below are spec'd and implemented.

---

## 1 · AI slot specifications

AI slots are fixed hardpoints on a mecha chassis that accept AI modules — personality or behavior profiles that drive targeting, pilot assist, or autonomous actions when the player isn't at the controls. Each slot has a physical size, power draw, interface standard, and a list of compatible module types.

| Slot property | Spec | Notes |
|---|---|---|
| Physical size | Small / Medium / Large | Must match the AI module's size keyword — same rule as weapon/core/aegis attachment in the MSA import |
| Power draw | Watts per second (W/s) | Drawn from the core's energy budget while the module is active |
| Interface standard | AIF-1 | Standard control bus: targeting feed, pilot-assist override, autonomous action stream |
| Compatible module types | Combat / Nav / Support | Combat = targeting & weapon assist; Nav = pathfinding & obstacle avoidance; Support = repair, scouting, comms relay |

- Size matching: A Small AI module fits only a Small slot
- Power budget: Sum of active module draw must not exceed core output
- Hot-swappable: Modules can be swapped at the garage, not mid-raid

---

## 2 · Mecha data model — new fields

Extend the existing mecha model (base card + attached cards from the MSA import) with AI slot fields. Slots are chassis-defined; modules are plug-in.

| Field | Type | Default | Description |
|---|---|---|---|
| ai_slot_count | integer | 0 | Number of AI hardpoints on the chassis |
| ai_slot_type | string[] | [] | Size keywords per slot: e.g. [Small, Medium] |
| ai_slots | object[] | [] | Occupied slots: { slot_index, module_id, occupied, active } |
| ai_power_budget_w | float | 0 | Total watts available to AI modules from the core |

---

## 3 · Blueprint editor UI — AI slot screen

Add an AI Slots tab to the mecha blueprint editor alongside the existing weapon/core/aegis/sensor editors. The user can add slots to a chassis, assign modules, and toggle them active/inactive.

**UI elements:**
- Slot row: size badge + module picker + power draw chip + active toggle
- Empty slot: "Add module" button opening the AI module inventory
- Occupied slot: module name, behavior summary, remove button
- Power bar: used / budget watts with red overage warning
- Compatibility filter: hide modules whose size or type doesn't match the slot

---

## 4 · AI module inventory system

A library of AI modules — personalities and behavior profiles — that can be created, stored, and assigned to mecha slots. Each module is a data asset with stats and behavior rules.

| Module field | Type | Example |
|---|---|---|
| module_id | string | ai_combat_01 |
| name | string | Vanguard Combat AI |
| type | string | Combat |
| size | string | Medium |
| power_draw_w | float | 45 |
| personality | string | Aggressive |
| behavior_profile | string | target_priority_high_value |
| compatible_chassis | string[] | ["all"] |

---

## 5 · Integration layer — AI to mecha control

Installed AI modules connect to the mecha's real-time control loop: targeting (aim assist, target priority), pilot assist (dash timing, overdrive), and autonomous actions (patrol, escort, hold position) when no player is piloting.

- Targeting assist: Combat AI highlights targets and suggests aim lead (real-time)
- Pilot assist: Suggests dash, jump, overdrive windows (real-time)
- Autonomous mode: AI takes full control; player becomes observer (toggle)

---

## 6 · Validation rules

Three categories of validation run when a module is installed or a mecha is saved.

| Rule | Check | Failure result |
|---|---|---|
| Slot capacity | slot_count <= chassis.ai_slot_count | Cannot add more slots than chassis provides |
| Power budget | sum(active module power_draw) <= core output | Overage warning; module won't activate |
| Compatibility | module.size == slot.size && module.type in slot.compatible_types | Module rejected from slot |

---

## 7 · Tests

Unit and integration tests for the AI slot system.

**Test suites:**
1. Slot assignment: add/remove modules, empty slot edge cases
2. AI activation: power budget enforced, incompatible modules rejected
3. Integration: targeting assist and pilot assist feed control loop
4. Migration: existing mecha models gain empty AI slots without data loss

---

## 8 · Migration script

One-time migration applies the new AI slot schema to existing mecha models. Every existing mecha gets ai_slot_count=0, ai_slot_type=[], ai_slots=[], ai_power_budget_w=0 — no data loss, additive only.

---

## 9 · Designer documentation

Designer-facing guide covering AI slot standards (size, power, interface), module creation (stats, behavior profiles, personality tags), and integration best practices (when to use Combat vs Nav vs Support, power budgeting per chassis tier).

---

**Bottom line:** AI slots add a ninth attachable card type to the mecha model — Small/Medium/Large hardpoints drawing from the core's energy budget, feeding targeting, pilot-assist, and autonomous control. All 9 items are spec'd and implemented.

**Source:** User's 9-point AI slot request; existing planning docs (Garage.md, 34-action-combat.md, 35-mecha-strike-arena-reference.md)
