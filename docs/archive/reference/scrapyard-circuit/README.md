# Scrapyard Circuit — Design Thread

Design-only package from one Freebuff session (2026-12-23). It holds the game design, the tuned numbers, the Unity prototype plan, and the session log for **Scrapyard Circuit**.

Scrapyard Circuit is built from the user's Unity asset pack. It has three loops that feed one ladder:

- **Junkyard** — gather scrap, fuel, and common parts.
- **Garage** — build a 6-part mech.
- **Arena** — fight rival pilots for scrap, prizes, and higher leagues.
- **Raids** — risk a run for rare and epic parts, key cards, and blueprints; two vaults, an alarm on the primary vault, and three exfil types.

## Files

| Path | What it is |
|---|---|
| `HANDOFF.md` | Short handoff for the integration session that combines all "WS - …" and "1 - …" threads. |
| `SESSION_LOG.md` | Full session log: every user prompt, reply, design decision, and check. |
| `design/SCRAPYARD_CIRCUIT_RAID_DESIGN.part1.md` … `part8.md` | `SCRAPYARD_CIRCUIT_RAID_DESIGN.md` v0.2 (sections 1–10) in 8 parts, split at paragraph boundaries. |
| `design/assemble-design-doc.sh` | Rebuilds `SCRAPYARD_CIRCUIT_RAID_DESIGN.md` from the 8 parts, byte-for-byte. |

## Rebuild the single design file

```bash
bash design/assemble-design-doc.sh
# writes ./SCRAPYARD_CIRCUIT_RAID_DESIGN.md (1,392 lines, 100,769 bytes)
```

## Status

Design only. No Unity project, code, scenes, or assets were made in this thread. No build or test was run.

The full document artifact (design + plan + section 11 work record) is the Freebuff doc `01a2a254-0259-76de-b774-d714502c565a`, revision 11.
