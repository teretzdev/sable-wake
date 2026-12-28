"""Tests for worldsmith-planner (stdlib + pytest, fully offline)."""

from __future__ import annotations

from worldsmith_planner.catalog import GeneratorCatalog
from worldsmith_planner.models import ImageRef, Choice, Requirement, GENERATORS, generator_names
from worldsmith_planner.planner import Planner
from worldsmith_planner.adapter import WorldsmithAdapter


def test_catalog_known_generators():
    catalog = GeneratorCatalog()
    names = catalog.names()
    for expected in ["World", "NPC", "Monster", "Quest", "Story", "Spell", "Magic Item", "Encounter"]:
        assert expected in names
    assert catalog.has("NPC")
    assert not catalog.has("NotAGenerator")
    assert catalog.validate("NotAGenerator") is not None
    assert catalog.validate("World") is None


def test_catalog_settings():
    catalog = GeneratorCatalog()
    assert catalog.accepts_images("NPC") is True
    assert catalog.accepts_images("Spell") is False
    assert catalog.accepts_library("Quest") is True
    assert catalog.output_sections("Monster") == ["Name", "Type", "Description", "Abilities", "Tactics", "Loot"]


def test_rules_plan_world_goal():
    planner = Planner(prefer_llm=False)
    result = planner.plan(
        goal="Create a gothic fantasy realm with a mist goddess, elves, and a ruined-city encounter.",
        images=[ImageRef("/imgs/realm.png", "world_sketch")],
        choices=[Choice("sys", "system", "D&D 5e")],
    )
    assert result.backend == "rules"
    gens = [r.generator for r in result.plan.requirements]
    assert "World" in gens
    assert "Deity" in gens
    # World should come before Deity (dependency respected).
    order = result.plan.order
    assert order.index("req-0") < order.index(next(r.id for r in result.plan.requirements if r.generator == "Deity"))
    # Every requirement is a known generator.
    for r in result.plan.requirements:
        assert r.generator in generator_names()
    # Images only attached to image-accepting generators.
    for r in result.plan.requirements:
        if r.input_images:
            assert r.generator in {"World", "Deity", "NPC", "Monster", "Encounter", "Magic Item", "Treasure", "Player", "Group", "Mount", "Familiar", "Puzzle"}


def test_rules_plan_minimal():
    planner = Planner(prefer_llm=False)
    result = planner.plan(goal="A magic sword that glows in the dark.")
    gens = [r.generator for r in result.plan.requirements]
    assert "Magic Item" in gens


def test_adapter_payload_and_runbook():
    planner = Planner(prefer_llm=False)
    result = planner.plan(goal="Build a frontier shop and a wandering merchant NPC.")
    adapter = WorldsmithAdapter()
    payloads = adapter.plan_payloads(result.plan)
    assert len(payloads) == len(result.plan.requirements)
    for p in payloads:
        assert p.generator in generator_names()
        assert isinstance(p.input_prompt, str) and p.input_prompt
    runbook = adapter.emit_runbook(result.plan)
    md = runbook.to_markdown()
    assert "# " in md
    assert "```json" in md
    # JSON payloads are valid and round-trippable.
    import json
    data = json.loads(md.split("```json", 1)[1].split("```", 1)[0])
    assert len(data) == len(payloads)


def test_plan_round_trip():
    planner = Planner(prefer_llm=False)
    result = planner.plan(goal="A desert realm with a sun god and scavenger class.")
    import json
    restored = type(result.plan).from_dict(json.loads(json.dumps(result.plan.to_dict())))
    assert restored.id == result.plan.id
    assert len(restored.requirements) == len(result.plan.requirements)
    assert restored.order == result.plan.order
    r0 = restored.requirement_by_id(result.plan.order[0])
    assert r0 is not None and r0.status == "pending"


def test_topological_sort_breaks_cycles():
    # Construct requirements with a cycle and ensure sort terminates without dupes.
    r1 = Requirement(id="a", goal="g", generator="World", input_prompt="p", depends_on=["c"])
    r2 = Requirement(id="b", goal="g", generator="NPC", input_prompt="p", depends_on=["a"])
    r3 = Requirement(id="c", goal="g", generator="Monster", input_prompt="p", depends_on=["b"])
    order = Planner._topological_sort([r1, r2, r3])
    assert sorted(order) == sorted(["a", "b", "c"])
    assert len(order) == 3
