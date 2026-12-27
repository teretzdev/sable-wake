"""Generator catalog: metadata about every Worldsmith generator.

This is the single source of truth for which generators Worldsmith offers, what
inputs each accepts (images, library creations), and which output sections they
typically produce. Planner and adapter both read from it so requirement specs
stay Worldsmith-valid.
"""

from __future__ import annotations

from typing import Dict, List, Optional

from .models import GeneratorCatalogEntry, GENERATORS, generator_names


class GeneratorCatalog:
    """Lookup and validation for Worldsmith generators."""

    def __init__(self, entries: Optional[List[GeneratorCatalogEntry]] = None):
        self._entries: List[GeneratorCatalogEntry] = list(entries or GENERATORS)
        self._by_name: Dict[str, GeneratorCatalogEntry] = {e.name: e for e in self._entries}

    @property
    def entries(self) -> List[GeneratorCatalogEntry]:
        return list(self._entries)

    def names(self) -> List[str]:
        return generator_names()

    def get(self, name: str) -> Optional[GeneratorCatalogEntry]:
        return self._by_name.get(name)

    def has(self, name: str) -> bool:
        return name in self._by_name

    def validate(self, name: str) -> Optional[str]:
        """Return an error message if the generator is unknown, else None."""
        if not self.has(name):
            return f"Unknown Worldsmith generator '{name}'. Known: {', '.join(self.names())}"
        return None

    def accepts_images(self, name: str) -> bool:
        entry = self.get(name)
        return bool(entry and entry.accepts_images)

    def accepts_library(self, name: str) -> bool:
        entry = self.get(name)
        return bool(entry and entry.accepts_library)

    def output_sections(self, name: str) -> List[str]:
        entry = self.get(name)
        return list(entry.typical_output_sections) if entry else []

    def to_dict(self) -> dict:
        return {"generators": [e.to_dict() for e in self._entries]}
