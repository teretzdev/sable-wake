# 22 — Data shapes and save format (milestone 1)

Milestone 1 of `21-unified-game-and-engine-plan.md`: the spine check for the Unity switch.

## Rules are out of the view code

Rule modules in `src/game/` are engine-free (no Three.js imports). `src/main.ts` keeps thin wrappers so call sites do not change.

| Module | What it holds | Moved from |
|---|---|---|
| `src/game/inventory.ts` | bag: add, remove, count, has kind, 8 slots | `src/main.ts` |
| `src/game/shop.ts` | shop rank, zone key gate, job for day | `src/main.ts` |
| `src/game/lock.ts` | Room Dial Lock: sockets, keys, cooldown | `src/main.ts` |
| `src/game/capers.ts` | current/next caper, job count, done, block reason | `src/main.ts` |
| `src/game/vat.ts` | Mother's vat state (idle, busy, ready, born) | `src/main.ts` |
| `src/game/heat.ts` | heat, warrant, guard numbers | earlier work |
| `src/game/clock.ts` | day clock, gate windows, skips | earlier work |

The game still has no browser save. The save module is in place so the Unity build and a later save feature use one shape.

## Save format (`src/game/save.ts`)

```json
{
  "saveVersion": 1,
  "savedAt": "2026-12-23T00:00:00.000Z",
  "state": { "...": "plain JSON copy of the game state" }
}
```

- `SAVE_VERSION = 1`.
- `createSave(state)` makes a plain JSON copy.
- `parseSave(raw)` returns `null` for a bad file or any `saveVersion` other than 1. The caller starts a new game.
- Dev hook: `__breachline.save.text()` and `__breachline.save.parse(raw)`.

## Town life data shapes (`src/game/types.ts`)

Target shape for milestone 3 (Three.js town life) and the Unity tool CIVIL-AI-SYSTEM. Type-only file; not used by the game yet.

- `TownAgentDef`: id, name, zone, character pool, home, workplace, role, needs, routine.
- `TownNeeds`: sleep, food, social (0..100).
- `TownRoutineEntry`: from (game minutes), activity (sleep, work, eat, social, free), building, use spot.
- `TownBuildingDef`: id, zone, name, kind (house, workplace, shop, service, landmark), use spots, work roles.
- `TownUseSpotDef`: id, kind (bed, desk, stove, counter, stand, seat), position, facing.
- `TownRegionDef`: id, zone, name, character pool, houses, workplaces, max agents.
- `TownServicePointDef`: id, zone, kind (shop, clinic, guard post), building, open hours.

Times use game minutes of the 72-minute day: 0 = dawn, 36 = dusk, 72 = next dawn. Same clock as `src/game/clock.ts`.

## Checks

- `npx tsc --noEmit` passes.
- `npm run build` passes.
- In the cloud browser, `__breachline.save.text()` gives 3163 characters with `saveVersion: 1`. `save.parse` returns the file for that text, and `null` for a wrong version (99) and for broken JSON.
