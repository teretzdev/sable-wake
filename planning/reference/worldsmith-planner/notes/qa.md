# T15 QA — rewritten cyberpunk plan (verification notes)

**Files verified (read-only, no edits):**
- `plan_cyberpunk_city.json` — regenerated plan (22 requirements)
- `runbook_cyberpunk_city.md` — regenerated runbook (22 steps)
- Method: read-only QA script in `.thoth/scratch/qa_cyberpunk_plan.py` (stdlib `difflib`, `json`, `re`; no test framework built).

## Result: all checks pass

| Check | Result |
|---|---|
| JSON valid | Yes |
| Requirements count | 22 (req-0 .. req-21) |
| Requirement ids unique | Yes |
| Execution order entries | 22, exactly the id set, each once |
| Generators | 22 unique = the full Worldsmith catalog, each used exactly once (World, Deity, Species, Class, NPC, Monster, Encounter, Quest, Story, Trap, Magic Item, Spell, Shop, Puzzle, Feat, Treasure, Calendar, Roll Table, Player, Group, Mount, Familiar) |
| Requirement fields | All 13 fields present on every requirement |
| goal != input_prompt | All 22 |
| Every input_prompt opens with the single shared style line + a generator-specific body | Yes (shared line: 234 chars) |
| output_sections match generator catalog | All 22 |
| input_images paths exist on disk | 0 paths, 0 missing (all `input_images` are `[]`) |
| input_library | All `[]` (0 entries) |
| depends_on refs exist | All 10 edges resolve (no dangling refs, no self-deps) |
| Dependency graph acyclic | Yes |
| Execution order respects depends_on | Yes (every dep appears earlier in `order`) |
| Runbook steps | 22 numbered steps |
| Runbook ```json payload block | 22 payloads |
| Runbook payloads match JSON field-for-field | Yes (generator, input_prompt, input_images, input_library, output_sections, depends_on, choices, notes) |
| Runbook step order == JSON execution order | Yes |

## Prompt distinctness (difflib similarity matrix, 231 pairs)

- Max full `input_prompt` similarity: **0.855** — req-16 (Calendar) vs req-19 (Group)
- Max similarity of prompt bodies **after stripping the shared 234-char style line**: **0.599** — req-16 vs req-19
- Longest common opening between any two prompts: **253 chars** — req-4 vs req-16; of that, **234 chars are the one shared style line kept by design**, and the remaining 19 are `"Create the city's "`
- Max goal similarity: **0.605** — req-4 vs req-7

Interpretation: every pair of prompts shares the single intentionally-kept shared style line (T14 decision: exactly one common line, the old 1300-char boilerplate removed). Beyond that shared line, no pair shares a long generator-specific opening — each body opens with its own generator-specific first sentence (Deliver / Refit / Create / Stage / Craft + generator-specific content). The 0.855 full-prompt figure is driven entirely by the shared style line, not by duplicated generator content.

## Images

TEXT-ONLY run: `assets/user/` does not exist in this worktree, so the supplied images are absent on disk and no image paths were wired or fabricated (per T14 decision and task instructions). The path-existence check is vacuous (0 paths). Image wiring remains an open TODO under `assets/user/`; see `make_cyberpunk_plan.py` for the intended filenames and purpose per generator. Do not reference plan images anywhere the plan doesn't list them (none are listed).

## Renders on disk (T12, for context)

8 preview PNGs present under `renders/`: city_arena, city_bridge, city_full, city_rooftops, town_bridge, town_full, town_plaza, town_rooftops.

## Limits

- Worldsmith has no public API and no browser is available here, so the runbook could not be executed end-to-end in Worldsmith (human login required; runbook is human-executable by design).
- Could not confirm the supplied images exist outside this worktree (source cache path referenced in the TODO is outside the worktree and was not checked).
