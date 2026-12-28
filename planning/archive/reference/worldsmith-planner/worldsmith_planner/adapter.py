"""Translation of planned requirements into generator payloads and runbooks.

Everything here runs offline: no website, no login and no network call.

1. ``to_payload`` — converts a Requirement into a JSON payload describing one
   generator run: generator, input prompt, attached images / library creations,
   and output sections to generate.
2. ``emit_runbook`` — renders a markdown runbook that walks through every
   generator step and says where to save each result.
"""

from __future__ import annotations

import json
from dataclasses import dataclass, field
from typing import Any, Dict, List, Optional

from .catalog import GeneratorCatalog
from .models import ImageRef, Plan, Requirement


@dataclass
class Payload:
    """A single generator invocation, ready to run."""

    generator: str
    input_prompt: str
    input_images: List[Dict[str, str]]  # {path, purpose, mime}
    input_library: List[str]
    output_sections: List[str]
    depends_on: List[str]
    choices: List[Dict[str, Any]]
    notes: str = ""

    def to_dict(self) -> dict:
        return {
            "generator": self.generator,
            "input_prompt": self.input_prompt,
            "input_images": self.input_images,
            "input_library": self.input_library,
            "output_sections": self.output_sections,
            "depends_on": self.depends_on,
            "choices": self.choices,
            "notes": self.notes,
        }


@dataclass
class Runbook:
    """Human-readable execution notes for a plan."""

    title: str
    goal: str
    steps: List[str] = field(default_factory=list)
    payloads: List[Payload] = field(default_factory=list)

    def to_markdown(self) -> str:
        lines = [f"# {self.title}", "", f"**Goal:** {self.goal}", "",
                 "## How to run (offline)", "",
                 "1. This plan needs no website, no login and no network.",
                 "2. Open the generator named in each step.",
                 "3. Paste the input prompt into the generator's prompt box.",
                 "4. Attach the listed images / library creations as input.",
                 "5. Select the listed stat-block sections as output.",
                 "6. Generate, then edit the result.",
                 "7. Save the result under the item name shown in the step.",
                 ""]
        for i, step in enumerate(self.steps, 1):
            lines.append(f"### Step {i}")
            lines.append("")
            lines.append(step)
            lines.append("")
        lines.append("## Payloads (machine-readable)")
        lines.append("```json")
        lines.append(json.dumps([p.to_dict() for p in self.payloads], indent=2))
        lines.append("```")
        return "\n".join(lines)


class WorldsmithAdapter:
    """Adapters between Plan/Requirement and generator input/output settings."""

    def __init__(self, catalog: Optional[GeneratorCatalog] = None):
        self.catalog = catalog or GeneratorCatalog()

    # -- single requirement --------------------------------------------- #
    def to_payload(self, requirement: Requirement) -> Payload:
        gen = requirement.generator
        self.catalog.validate(gen)  # raises ValueError if unknown

        # Sanity: images only where the generator accepts them.
        images = requirement.input_images
        if images and not self.catalog.accepts_images(gen):
            images = []  # drop images the generator cannot take

        out_sections = requirement.output_sections or self.catalog.output_sections(gen)

        return Payload(
            generator=gen,
            input_prompt=requirement.input_prompt,
            input_images=[{"path": im.path, "purpose": im.purpose, "mime": im.mime} for im in images],
            input_library=list(requirement.input_library),
            output_sections=out_sections,
            depends_on=list(requirement.depends_on),
            choices=[{"id": c.id, "label": c.label, "value": c.value} for c in requirement.choices],
            notes=requirement.notes,
        )

    # -- whole plan ----------------------------------------------------- #
    def plan_payloads(self, plan: Plan) -> List[Payload]:
        return [self.to_payload(r) for r in plan.requirements]

    def emit_runbook(self, plan: Plan, title: Optional[str] = None) -> Runbook:
        title = title or f"Plan: {plan.goal[:60]}"
        payloads = self.plan_payloads(plan)
        steps: List[str] = []
        for payload, req in zip(payloads, plan.requirements):
            img_line = ", ".join(
                f"{im['path']} ({im['purpose']})" for im in payload.input_images
            ) or "(none)"
            lib_line = ", ".join(payload.input_library) or "(none)"
            sec_line = ", ".join(payload.output_sections) or "(default all)"
            dep_line = ", ".join(payload.depends_on) or "(none)"
            steps.append(
                f"**{payload.generator}** (depends on {dep_line}; priority {req.priority})\n"
                f"- Prompt: {payload.input_prompt}\n"
                f"- Input images: {img_line}\n"
                f"- Library creations: {lib_line}\n"
                f"- Output sections: {sec_line}\n"
                f"- Powers: {req.powers or '(none)'}\n"
                f"- Notes: {req.notes or '(none)'}"
            )
        return Runbook(title=title, goal=plan.goal, steps=steps, payloads=payloads)

    def plan_to_json(self, plan: Plan) -> str:
        return json.dumps(plan.to_dict(), indent=2)
