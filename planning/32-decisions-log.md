# 32 — Decisions log (this repo)

New decisions made while building in this repository go here, one table row each.
Older decision rows are in `18-merge-decisions.md` and in the decision blocks of each planning file.

Mark a fixed choice as **decision** and a guess as **guess**. Put the number of the task
from `TASKS.md` in the Area column when one applies.

| # | Date | Area | Decision | Why | Status |
|---|---|---|---|---|---|
| 1 | 2026-12-25 | Repo baseline (T00) | This repo starts from `planning/` with a Vite + Three.js + TypeScript starter and an agent task board. | One shared tree, one build check, many agents can work in parallel. | decision |
| 2 | 2026-12-25 | Repo baseline (T00) | Data and rules stay engine-free in `src/data/` and `src/game/`; views in `src/scene/`, UI in `src/ui/`, wiring in `src/main.ts`. | Same split as `21` and `22`; keeps the later Unity move cheap. | decision |
| 3 | 2026-12-25 | Repo baseline (T00) | Older prototypes named in the planning files are not part of this tree. The planning files are the spec. | This repo starts clean from the planning folder. | decision |
