"""Goal decomposition into Worldsmith requirements.

Takes a user goal (+ images + choices) and produces a dependency-ordered list of
Worldsmith generator invocations. Two backends:

* ``OllamaLLM`` — calls a local Ollama chat model (qwen3.5:4b default) to do the
  decomposition. No API keys, no network beyond localhost.
* ``RuleBasedFallback`` — deterministic keyword/heuristic decomposition that runs
  fully offline. Used when Ollama is unavailable or as a safety net.

The planner runs fully offline and never touches a website. It emits a
:class:`Plan` that the adapter turns into generator payloads and a human runbook.
"""

from __future__ import annotations

import json
import re
import time
import urllib.error
import urllib.request
from dataclasses import dataclass, field
from typing import Any, Callable, Dict, List, Optional, Sequence, Tuple

from .catalog import GeneratorCatalog
from .models import (
    Choice,
    ImageRef,
    Plan,
    Plan as PlanModel,
    Requirement,
    GENERATORS,
    generator_names,
)


# --------------------------------------------------------------------------- #
# LLM client interface
# --------------------------------------------------------------------------- #
class LLMClient:
    """Interface: complete(system, user) -> str."""

    def complete(self, system: str, user: str) -> str:
        raise NotImplementedError


class OllamaLLM(LLMClient):
    """Talk to a local Ollama chat/completions endpoint."""

    def __init__(self, base_url: str = "http://127.0.0.1:11434", model: str = "qwen3.5:4b"):
        self.base_url = base_url.rstrip("/")
        self.model = model

    def complete(self, system: str, user: str) -> str:
        payload = {
            "model": self.model,
            "messages": [
                {"role": "system", "content": system},
                {"role": "user", "content": user},
            ],
            "stream": False,
            "format": "json",
            "options": {"temperature": 0.2, "num_predict": 4000, "think": 0},
        }
        data = json.dumps(payload).encode("utf-8")
        req = urllib.request.Request(
            self.base_url + "/api/chat",
            data=data,
            headers={"Content-Type": "application/json"},
            method="POST",
        )
        with urllib.request.urlopen(req, timeout=90) as resp:
            body = json.loads(resp.read().decode("utf-8"))
        msg = body.get("message", {})
        content = msg.get("content", "") or ""
        thinking = msg.get("thinking", "") or ""
        # qwen3.5:4b (and other thinking models) may place the actual
        # response in the ``thinking`` field when ``content`` is empty.
        return content or thinking


# --------------------------------------------------------------------------- #
# Decomposition prompt
# --------------------------------------------------------------------------- #
DECOMPOSE_SYSTEM = """You are a Worldsmith requirement planner.

The planner works offline with a fixed set of tabletop-RPG generators:
World, Deity, Species, Class, NPC, Monster, Encounter, Quest, Story, Trap,
Magic Item, Spell, Shop, Puzzle, Feat, Treasure, Calendar, Roll Table, Player,
Group, Mount, Familiar.

Each generator run takes: an input prompt, optional attached images / library
creations (input settings), and a choice of output stat-block sections to
generate (output settings). One requirement = one generator run.

TASK: Given a user goal, optional attached images, and user choices, break the
goal into the SMALLEST useful set of Worldsmith requirements. Prefer separate
requirements over cramming everything into one generator. Add dependency edges
(depends_on) where one result feeds another (e.g. World -> Deity -> Species ->
NPC -> Encounter -> Quest -> Story).

RETURN STRICT JSON only, no markdown fences:
{
  "requirements": [
    {
      "generator": "NPC",
      "input_prompt": "...",
      "input_images": [{"path": "...", "purpose": "character_reference"}],
      "input_library": ["existing creation name or omit"],
      "output_sections": ["Name","Appearance","Stats"],
      "depends_on": [],
      "choices": [{"id":"c1","label":"system","value":"D&D 5e"}],
      "priority": 1,
      "notes": "why this requirement exists"
    }
  ],
  "plan_notes": "..."
}

Rules:
- Only use generators from the list above.
- Only list images the user actually supplied (in the prompt under IMAGES).
- Only honor choices the user actually supplied (in CHOICES).
- If the user did not supply images, input_images is [].
- Keep prompts concrete and Worldsmith-appropriate (statblocks, lore, maps).
- priority: 1 = foundational (World/Deity), 2 = content, 3 = scenes.
"""

DECOMPOSE_USER_TEMPLATE = """GOAL:
{goal}

CHOICES (user-supplied, honor these):
{choices}

IMAGES (user-supplied, only reference these paths):
{images}

GENERATORS AVAILABLE: {generators}

Return the JSON plan."""


@dataclass
class PlanResult:
    plan: Plan
    backend: str          # "ollama" | "rules"
    raw: str              # raw LLM output (for debugging)


# --------------------------------------------------------------------------- #
# Planner
# --------------------------------------------------------------------------- #
class Planner:
    def __init__(
        self,
        catalog: Optional[GeneratorCatalog] = None,
        llm: Optional[LLMClient] = None,
        prefer_llm: bool = True,
    ):
        self.catalog = catalog or GeneratorCatalog()
        self.llm = llm
        self.prefer_llm = prefer_llm

    # -- public API ------------------------------------------------------- #
    def plan(
        self,
        goal: str,
        images: Optional[Sequence[ImageRef]] = None,
        choices: Optional[Sequence[Choice]] = None,
    ) -> PlanResult:
        images = list(images or [])
        choices = list(choices or [])

        if self.prefer_llm and self.llm is not None:
            try:
                return self._plan_with_llm(goal, images, choices)
            except Exception:  # pragma: no cover - fallback path
                return self._plan_with_rules(goal, images, choices)
        return self._plan_with_rules(goal, images, choices)

    # -- LLM path --------------------------------------------------------- #
    def _plan_with_llm(self, goal, images, choices) -> PlanResult:
        system = DECOMPOSE_SYSTEM
        user = DECOMPOSE_USER_TEMPLATE.format(
            goal=goal,
            choices=self._format_choices(choices),
            images=self._format_images(images),
            generators=", ".join(self.catalog.names()),
        )
        # Local thinking models can truncate or produce empty output on the
        # first attempt; retry once before giving up.
        last_exc = None
        for attempt in range(2):
            try:
                raw = self.llm.complete(system, user)
                reqs = self._parse_llm_json(raw, goal, images, choices)
                if not reqs:
                    raise ValueError("LLM returned zero requirements")
                plan = self._build_plan(goal, reqs)
                return PlanResult(plan=plan, backend="ollama", raw=raw)
            except Exception as exc:  # pragma: no cover - fallback path
                last_exc = exc
        # All LLM attempts failed; fall back to deterministic rules.
        return self._plan_with_rules(goal, images, choices)

    # -- rule-based fallback ---------------------------------------------- #
    def _plan_with_rules(self, goal, images, choices) -> PlanResult:
        text = goal.lower()
        reqs: List[dict] = []

        # Foundational world first if the goal is broad / world-building.
        if any(k in text for k in ["world", "campaign", "realm", "setting", "universe"]):
            reqs.append(self._req(
                "World", goal,
                "Define the world and setting for: " + goal,
                images, choices,
                output_sections=["Overview", "Themes", "Regions", "Tone"],
                priority=1,
            ))

        # Deities / pantheons.
        if any(k in text for k in ["god", "deity", "pantheon", "religion", "divine", "temple", "cult"]):
            reqs.append(self._req(
                "Deity", goal,
                "Create deities and divine domains for: " + goal,
                images, choices,
                output_sections=["Name", "Domain", "Alignment", "Tenets", "Symbols"],
                depends_on=[reqs[0]["id"]] if reqs else [],
                priority=1,
            ))

        # Species / races.
        if any(k in text for k in ["species", "race", "folk", "elf", "dwarf", "creature people"]):
            reqs.append(self._req(
                "Species", goal,
                "Create species/races for: " + goal,
                images, choices,
                depends_on=[r["id"] for r in reqs if r["generator"] in ("World", "Deity")] or [],
                output_sections=["Name", "Appearance", "Traits", "Culture"],
                priority=2,
            ))

        # Classes.
        if any(k in text for k in ["class", "archetype", "profession", "role"]):
            reqs.append(self._req(
                "Class", goal,
                "Create character classes for: " + goal,
                images, choices,
                depends_on=[r["id"] for r in reqs if r["generator"] == "Species"] or [],
                output_sections=["Name", "Role", "Abilities", "Progression"],
                priority=2,
            ))

        # NPCs.
        if any(k in text for k in ["npc", "character", "villain", "hero", "merchant", "priest", "guard"]):
            reqs.append(self._req(
                "NPC", goal,
                "Create NPCs for: " + goal,
                images, choices,
                depends_on=[r["id"] for r in reqs if r["generator"] in ("Species", "Class")] or [],
                output_sections=["Name", "Role", "Appearance", "Personality", "Stats"],
                priority=2,
            ))

        # Monsters.
        if any(k in text for k in ["monster", "beast", "stalker", "golem", "dragon", "horror"]):
            reqs.append(self._req(
                "Monster", goal,
                "Create monsters for: " + goal,
                images, choices,
                output_sections=["Name", "Type", "Abilities", "Tactics", "Loot"],
                priority=2,
            ))

        # Encounters.
        if any(k in text for k in ["encounter", "battle", "fight", "ambush", "scene"]):
            lib = [r["id"] for r in reqs if r["generator"] in ("NPC", "Monster")]
            reqs.append(self._req(
                "Encounter", goal,
                "Stage an encounter for: " + goal,
                images, choices,
                input_library=[],
                depends_on=lib or [],
                output_sections=["Setup", "Enemies", "Environment", "Tactics", "Reward"],
                priority=3,
            ))

        # Quests.
        if any(k in text for k in ["quest", "adventure", "mission", "hook", "objective"]):
            reqs.append(self._req(
                "Quest", goal,
                "Create a quest for: " + goal,
                images, choices,
                depends_on=[r["id"] for r in reqs if r["generator"] in ("NPC", "Encounter")] or [],
                output_sections=["Hook", "Objectives", "Stages", "Rewards"],
                priority=3,
            ))

        # Story / campaign arc.
        if any(k in text for k in ["story", "campaign", "arc", "narrative", "plot"]):
            reqs.append(self._req(
                "Story", goal,
                "Outline a story arc for: " + goal,
                images, choices,
                depends_on=[r["id"] for r in reqs if r["generator"] in ("Quest", "Encounter")] or [],
                output_sections=["Premise", "Beats", "Climax", "Themes"],
                priority=3,
            ))

        # Magic items / spells / treasure / traps / shops as content.
        if any(k in text for k in ["item", "magic item", "artifact", "weapon", "armor", "sword", "blade"]):
            reqs.append(self._req(
                "Magic Item", goal,
                "Create magic items for: " + goal,
                images, choices,
                output_sections=["Name", "Appearance", "Powers", "Lore"],
                priority=2,
            ))
        if any(k in text for k in ["spell", "cantrip", "ritual", "magic"]):
            reqs.append(self._req(
                "Spell", goal,
                "Create spells for: " + goal,
                images, choices,
                output_sections=["Name", "Level", "Effect", "Components"],
                priority=2,
            ))
        if any(k in text for k in ["treasure", "hoard", "loot", "gold", "reward"]):
            reqs.append(self._req(
                "Treasure", goal,
                "Create treasure/hoards for: " + goal,
                images, choices,
                output_sections=["Contents", "Value", "Notable Items"],
                priority=2,
            ))
        if any(k in text for k in ["trap", "hazard", "puzzle", "lock", "riddle"]):
            if "puzzle" in text or "riddle" in text or "lock" in text:
                reqs.append(self._req(
                    "Puzzle", goal,
                    "Create a puzzle for: " + goal,
                    images, choices,
                    output_sections=["Setup", "Clues", "Solution"],
                    priority=2,
                ))
            else:
                reqs.append(self._req(
                    "Trap", goal,
                    "Create traps for: " + goal,
                    images, choices,
                    output_sections=["Trigger", "Effect", "DC", "Disable"],
                    priority=2,
                ))
        if any(k in text for k in ["shop", "merchant", "store", "ware", "trade"]):
            reqs.append(self._req(
                "Shop", goal,
                "Create a shop for: " + goal,
                images, choices,
                output_sections=["Name", "Proprietor", "Inventory", "Prices"],
                priority=2,
            ))

        if not reqs:
            reqs.append(self._req(
                "World", goal,
                "Define the setting for: " + goal,
                images, choices,
                output_sections=["Overview", "Themes"],
                priority=1,
            ))

        plan = self._build_plan(goal, reqs)
        return PlanResult(plan=plan, backend="rules", raw="")

    # -- helpers ---------------------------------------------------------- #
    @staticmethod
    def _req(generator, goal, prompt, images, choices, depends_on=None,
             output_sections=None, input_library=None, priority=0, notes=""):
        return {
            "id": "",
            "goal": goal,
            "generator": generator,
            "input_prompt": prompt,
            "input_images": [{"path": i.path, "purpose": i.purpose, "mime": i.mime} for i in images],
            "input_library": list(input_library or []),
            "output_sections": list(output_sections or []),
            "depends_on": list(depends_on or []),
            "choices": [{"id": c.id, "label": c.label, "value": c.value} for c in choices],
            "priority": priority,
            "notes": notes,
        }

    @staticmethod
    def _format_choices(choices) -> str:
        if not choices:
            return "(none)"
        lines = []
        for c in choices:
            lines.append(f"  - {c.id}: {c.label} = {c.value!r}")
        return "\n".join(lines)

    @staticmethod
    def _format_images(images) -> str:
        if not images:
            return "(none)"
        lines = []
        for i in images:
            lines.append(f"  - {i.path}  ({i.purpose}, {i.mime})")
        return "\n".join(lines)

    @staticmethod
    def _parse_llm_json(raw: str, goal, images, choices) -> List[dict]:
        # Extract the first JSON object/array robustly.
        start = raw.find("{")
        if start == -1:
            raise ValueError("no JSON object in LLM output")
        snippet = raw[start:]
        depth = 0
        end = -1
        for i, ch in enumerate(snippet):
            if ch == "{":
                depth += 1
            elif ch == "}":
                depth -= 1
                if depth == 0:
                    end = i + 1
                    break
        if end == -1:
            raise ValueError("unbalanced JSON in LLM output")
        data = json.loads(snippet[:end])
        reqs = data.get("requirements", [])
        out: List[dict] = []
        for r in reqs:
            gen = str(r.get("generator", "World")).strip()
            if gen not in generator_names():
                gen = "World"
            out.append({
                "id": "",
                "goal": goal,
                "generator": gen,
                "input_prompt": str(r.get("input_prompt", goal)),
                "input_images": [
                    {"path": im.get("path", ""), "purpose": im.get("purpose", ""), "mime": im.get("mime", "image/png")}
                    for im in r.get("input_images", [])
                    if im.get("path")
                ],
                "input_library": list(r.get("input_library", [])),
                "output_sections": list(r.get("output_sections", [])),
                "depends_on": list(r.get("depends_on", [])),
                "choices": [
                    {"id": c.get("id", ""), "label": c.get("label", ""), "value": c.get("value")}
                    for c in r.get("choices", [])
                ],
                "priority": int(r.get("priority", 2)),
                "notes": str(r.get("notes", "")),
            })
        return out

    def _build_plan(self, goal: str, req_dicts: List[dict]) -> Plan:
        # Assign ids and wire depends_on by generator name fallback when empty.
        reqs: List[Requirement] = []
        id_by_pos: Dict[int, str] = {}
        for i, d in enumerate(req_dicts):
            rid = "req-" + format(i, "x")
            id_by_pos[i] = rid
            d["id"] = rid

        # Resolve depends_on: keep only ids that exist.
        existing = {d["id"] for d in req_dicts}
        for d in req_dicts:
            d["depends_on"] = [x for x in d.get("depends_on", []) if x in existing]

        # Fill empty depends_on by generator-name ordering rules so the
        # rules-based path produces a real dependency DAG (World -> Deity ->
        # Species/Class -> NPC -> Encounter -> Quest -> Story).
        def earlier(generators):
            return [d["id"] for d in req_dicts if d["generator"] in generators]

        for d in req_dicts:
            if d.get("depends_on"):
                continue
            g = d["generator"]
            if g == "Deity":
                deps = earlier(["World"])
            elif g == "Species":
                deps = earlier(["World", "Deity"])
            elif g == "Class":
                deps = earlier(["Species"])
            elif g == "NPC":
                deps = earlier(["Species", "Class"])
            elif g == "Encounter":
                deps = earlier(["NPC", "Monster"])
            elif g == "Quest":
                deps = earlier(["NPC", "Encounter"])
            elif g == "Story":
                deps = earlier(["Quest", "Encounter"])
            else:
                deps = []
            d["depends_on"] = [x for x in deps if x in existing]

        for d in req_dicts:
            reqs.append(Requirement(
                id=d["id"],
                goal=d["goal"],
                generator=d["generator"],
                input_prompt=d["input_prompt"],
                input_images=[ImageRef(**im) for im in d.get("input_images", [])],
                input_library=d.get("input_library", []),
                output_sections=d.get("output_sections", []),
                depends_on=d.get("depends_on", []),
                choices=[Choice(**c) for c in d.get("choices", [])],
                priority=d.get("priority", 2),
                notes=d.get("notes", ""),
            ))

        order = self._topological_sort(reqs)
        plan = Plan(id="plan-" + format(abs(hash(goal + str(time.time()))), "x"),
                    goal=goal, requirements=reqs, order=order,
                    created_at=time.time())
        return plan

    @staticmethod
    def _topological_sort(reqs: List[Requirement]) -> List[str]:
        by_id = {r.id: r for r in reqs}
        visited: Dict[str, str] = {}  # id -> "temp"/"done"
        order: List[str] = []

        def visit(rid: str, stack: List[str]):
            state = visited.get(rid)
            if state == "done":
                return
            if state == "temp":
                return  # cycle: break, do not re-add
            visited[rid] = "temp"
            for dep in by_id[rid].depends_on:
                if dep in by_id:
                    visit(dep, stack)
            visited[rid] = "done"
            order.append(rid)

        # Sort by priority first so foundational things try earlier, but deps win.
        roots = sorted(reqs, key=lambda r: (r.priority, r.id))
        for r in roots:
            visit(r.id, [])
        return order
