"""Core data models for Worldsmith requirement planning."""

from __future__ import annotations

from dataclasses import dataclass, field, asdict
from typing import Any, List, Optional
import uuid
import time


def _new_id() -> str:
    return uuid.uuid4().hex[:12]


@dataclass
class ImageRef:
    """A local image the user wants attached to a Worldsmith generation."""

    path: str            # absolute local path to the image file
    purpose: str         # e.g. "character_reference", "map_sketch", "item_icon"
    mime: str = "image/png"
    note: str = ""

    def to_dict(self) -> dict:
        return asdict(self)


@dataclass
class Choice:
    """A user-made choice that constrains a requirement (e.g. system, tone, level)."""

    id: str
    label: str
    value: Any

    def to_dict(self) -> dict:
        return asdict(self)


@dataclass
class Requirement:
    """A single Worldsmith generator invocation derived from a user goal.

    One requirement = one generator run (one stat-block / map / encounter,
    with chosen input settings and output sections).
    """

    id: str
    goal: str                      # source goal text this requirement serves
    generator: str                 # Worldsmith generator name (e.g. "NPC", "Quest")
    input_prompt: str              # prompt sent to that generator
    input_images: List[ImageRef] = field(default_factory=list)
    input_library: List[str] = field(default_factory=list)  # library creations to attach
    output_sections: List[str] = field(default_factory=list)  # stat-block sections to generate
    depends_on: List[str] = field(default_factory=list)  # requirement ids that must run first
    choices: List[Choice] = field(default_factory=list)
    priority: int = 0
    status: str = "pending"        # pending | done | failed | skipped
    worldsmith_creation_id: Optional[str] = None  # filled in after successful generation
    notes: str = ""
    powers: str = ""  # distinct superpower/ability set (T17): justification, limits, cost

    def to_dict(self) -> dict:
        d = asdict(self)
        d["input_images"] = [i.to_dict() for i in self.input_images]
        d["choices"] = [c.to_dict() for c in self.choices]
        return d

    @classmethod
    def from_dict(cls, d: dict) -> "Requirement":
        return cls(
            id=d["id"],
            goal=d["goal"],
            generator=d["generator"],
            input_prompt=d["input_prompt"],
            input_images=[ImageRef(**i) for i in d.get("input_images", [])],
            input_library=d.get("input_library", []),
            output_sections=d.get("output_sections", []),
            depends_on=d.get("depends_on", []),
            choices=[Choice(**c) for c in d.get("choices", [])],
            priority=d.get("priority", 0),
            status=d.get("status", "pending"),
            worldsmith_creation_id=d.get("worldsmith_creation_id"),
            notes=d.get("notes", ""),
            powers=d.get("powers", ""),
        )


@dataclass
class Plan:
    """An ordered, dependency-resolved plan of Worldsmith requirements."""

    id: str
    goal: str
    requirements: List[Requirement]
    order: List[str]                    # requirement ids in execution order
    created_at: float
    notes: str = ""

    def to_dict(self) -> dict:
        return {
            "id": self.id,
            "goal": self.goal,
            "requirements": [r.to_dict() for r in self.requirements],
            "order": self.order,
            "created_at": self.created_at,
            "notes": self.notes,
        }

    @classmethod
    def from_dict(cls, d: dict) -> "Plan":
        return cls(
            id=d["id"],
            goal=d["goal"],
            requirements=[Requirement.from_dict(r) for r in d.get("requirements", [])],
            order=d.get("order", []),
            created_at=d.get("created_at", time.time()),
            notes=d.get("notes", ""),
        )

    def requirement_by_id(self, rid: str) -> Optional[Requirement]:
        for r in self.requirements:
            if r.id == rid:
                return r
        return None


@dataclass
class GeneratorCatalogEntry:
    """Describes one Worldsmith generator and its input/output settings."""

    name: str
    description: str
    typical_output_sections: List[str]   # stat-block sections this generator produces
    accepts_images: bool = False         # can attach images/files to input
    accepts_library: bool = True         # can attach existing library creations
    example_prompts: List[str] = field(default_factory=list)

    def to_dict(self) -> dict:
        return asdict(self)


GENERATORS: List[GeneratorCatalogEntry] = [
    GeneratorCatalogEntry(
        name="World",
        description="Top-level world/campaign setting (cosmology, regions, themes).",
        typical_output_sections=["Overview", "Themes", "Regions", "Tone"],
        accepts_images=True,
        example_prompts=[
            "A gothic fantasy realm with floating islands and eternal mist",
            "Post-apocalyptic desert world with buried high-tech ruins",
        ],
    ),
    GeneratorCatalogEntry(
        name="Deity",
        description="Gods, pantheons, and divine domains.",
        typical_output_sections=["Name", "Domain", "Alignment", "Tenets", "Symbols", "Clergy"],
        accepts_images=True,
        example_prompts=[
            "The Mist Weaver, goddess of secrets and hidden paths",
            "A sun-forged god of justice whose churches guard the dunes",
        ],
    ),
    GeneratorCatalogEntry(
        name="Species",
        description="Playable or monster species/races with traits.",
        typical_output_sections=["Name", "Appearance", "Traits", "Culture", "Languages"],
        accepts_images=True,
        example_prompts=[
            "Mist-touched elves who see through illusions",
            "Burrowing desert folk with heat-sensing pits",
        ],
    ),
    GeneratorCatalogEntry(
        name="Class",
        description="Character classes and archetypes.",
        typical_output_sections=["Name", "Role", "Abilities", "Progression", "Equipment"],
        accepts_images=False,
        example_prompts=[
            "A mist-dancer rogue who teleports through fog",
            "A ruin-scavenger scholar class for the wasteland",
        ],
    ),
    GeneratorCatalogEntry(
        name="NPC",
        description="Individual named characters with statblocks.",
        typical_output_sections=["Name", "Role", "Appearance", "Personality", "Stats", "Quotes"],
        accepts_images=True,
        example_prompts=[
            "A grizzled frontier tavern keeper with a secret",
            "The high priestess of the Mist Weaver cult",
        ],
    ),
    GeneratorCatalogEntry(
        name="Monster",
        description="Combat creatures with abilities and tactics.",
        typical_output_sections=["Name", "Type", "Description", "Abilities", "Tactics", "Loot"],
        accepts_images=True,
        example_prompts=[
            "A cavern stalker that hunts by sound in the mist",
            "A rusted iron golem guarding a buried archive",
        ],
    ),
    GeneratorCatalogEntry(
        name="Encounter",
        description="A staged combat or roleplay scene.",
        typical_output_sections=["Setup", "Enemies", "Environment", "Tactics", "Reward"],
        accepts_images=True,
        accepts_library=True,
        example_prompts=[
            "Ambush in the misty ruins by three cavern stalkers",
            "Negotiation with the high priestess at the sun altar",
        ],
    ),
    GeneratorCatalogEntry(
        name="Quest",
        description="A multi-step adventure hook with objectives and rewards.",
        typical_output_sections=["Hook", "Objectives", "Stages", "Rewards", "Complications"],
        accepts_library=True,
        example_prompts=[
            "Recover the stolen Mist Weaver relic from the ruin-stalkers",
            "Escort a scholar through the buried high-tech archive",
        ],
    ),
    GeneratorCatalogEntry(
        name="Story",
        description="Campaign arc or narrative thread.",
        typical_output_sections=["Premise", "Beats", "Climax", "Themes", "Epilogue"],
        accepts_library=True,
        example_prompts=[
            "The mist rises: a campaign about reclaiming the sunken capital",
        ],
    ),
    GeneratorCatalogEntry(
        name="Trap",
        description="Hazards and mechanical or magical traps.",
        typical_output_sections=["Trigger", "Effect", "DC", "Disable", "Damage"],
        accepts_images=False,
        example_prompts=[
            "A pressure plate that releases a cloud of purple mist",
            "A rune-locked door that curses wrong guesses",
        ],
    ),
    GeneratorCatalogEntry(
        name="Magic Item",
        description="Enchanted items with powers and lore.",
        typical_output_sections=["Name", "Type", "Appearance", "Powers", "Lore", "Attunement"],
        accepts_images=True,
        example_prompts=[
            "A cloak that lets its wearer blend into mist",
            "A lantern that reveals hidden ruins",
        ],
    ),
    GeneratorCatalogEntry(
        name="Spell",
        description="Magical spells with effects and components.",
        typical_output_sections=["Name", "Level", "School", "Casting Time", "Effect", "Components"],
        accepts_images=False,
        example_prompts=[
            "Mist Step: teleport through a cloud of fog",
            "Ruin Sense: detect buried structures nearby",
        ],
    ),
    GeneratorCatalogEntry(
        name="Shop",
        description="Merchants and their wares.",
        typical_output_sections=["Name", "Proprietor", "Inventory", "Prices", "Rumors"],
        accepts_images=False,
        accepts_library=True,
        example_prompts=[
            "A frontier trading post that buys ruin relics",
        ],
    ),
    GeneratorCatalogEntry(
        name="Puzzle",
        description="Riddles, locks, and brain-teasers.",
        typical_output_sections=["Setup", "Clues", "Solution", "Failure"],
        accepts_images=True,
        example_prompts=[
            "A mist-seal door opened by aligning three rotating sigils",
        ],
    ),
    GeneratorCatalogEntry(
        name="Feat",
        description="Character feats or special abilities.",
        typical_output_sections=["Name", "Prerequisite", "Benefit", "Description"],
        accepts_images=False,
        example_prompts=[
            "Mist Step: once per rest, teleport through fog",
        ],
    ),
    GeneratorCatalogEntry(
        name="Treasure",
        description="Hoards and valuable finds.",
        typical_output_sections=["Contents", "Value", "Notable Items", "Guardian"],
        accepts_images=True,
        example_prompts=[
            "The high priestess's lost treasure vault beneath the mist",
        ],
    ),
    GeneratorCatalogEntry(
        name="Calendar",
        description="In-world calendars, holidays, and moon cycles.",
        typical_output_sections=["Months", "Holidays", "Moon Phases", "Year Length"],
        accepts_images=False,
        example_prompts=[
            "A lunar calendar for a world with two moons and a season of mist",
        ],
    ),
    GeneratorCatalogEntry(
        name="Roll Table",
        description="Random generation tables for GM improvisation.",
        typical_output_sections=["Table", "Entries", "Range"],
        accepts_images=False,
        example_prompts=[
            "Random encounters in the misty frontier",
        ],
    ),
    GeneratorCatalogEntry(
        name="Player",
        description="Player character generation aids.",
        typical_output_sections=["Name", "Species", "Class", "Backstory", "Hook"],
        accepts_images=True,
        example_prompts=[
            "A ruin-scavenger scholar seeking their lost archive",
        ],
    ),
    GeneratorCatalogEntry(
        name="Group",
        description="Factions, parties, and organizations.",
        typical_output_sections=["Name", "Purpose", "Members", "Allies", "Enemies"],
        accepts_images=True,
        example_prompts=[
            "The Mist Dancers, a rogue troupe that moves through fog",
        ],
    ),
    GeneratorCatalogEntry(
        name="Mount",
        description="Ridable creatures and vehicles.",
        typical_output_sections=["Name", "Type", "Appearance", "Abilities", "Care"],
        accepts_images=True,
        example_prompts=[
            "A six-legged mist-strider that walks on fog",
        ],
    ),
    GeneratorCatalogEntry(
        name="Familiar",
        description="Animal companions and spirit helpers.",
        typical_output_sections=["Name", "Type", "Appearance", "Bond", "Abilities"],
        accepts_images=True,
        example_prompts=[
            "A raven familiar made of living mist",
        ],
    ),
]


def generator_names() -> List[str]:
    return [g.name for g in GENERATORS]
