"""worldsmith-planner: turn goals into generator requirements, fully offline.

This package plans what to generate: it takes a goal (+ images + choices),
breaks it into individual requirements mapped to tabletop-RPG generators, orders
them as a dependency DAG, and emits ready payloads (prompt, input images/library
creations, output stat-block sections) plus a markdown runbook. Everything runs
locally: no website, no login and no network calls.
"""

from .models import (
    Requirement,
    ImageRef,
    Choice,
    Plan,
    GeneratorCatalogEntry,
    GENERATORS,
)
from .catalog import GeneratorCatalog
from .planner import Planner, PlanResult
from .adapter import WorldsmithAdapter, Runbook
from .glb_export import GlbBuilder, glb_summary, read_glb, validate_glb

__version__ = "0.1.0"

__all__ = [
    "Requirement",
    "ImageRef",
    "Choice",
    "Plan",
    "GeneratorCatalogEntry",
    "GENERATORS",
    "GeneratorCatalog",
    "Planner",
    "PlanResult",
    "WorldsmithAdapter",
    "Runbook",
    "GlbBuilder",
    "glb_summary",
    "read_glb",
    "validate_glb",
]
