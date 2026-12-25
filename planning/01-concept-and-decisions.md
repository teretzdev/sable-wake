# 01 — Concept and decisions

This file keeps the agreed ideas from our talk. New docs build on this.

## The concept

- One open-world city map. Three layers: **Modern**, **Sci-fi**, **Fantasy**.
- The map is the same in all three zones. The look, rules, owners, and content are different.
- Players move between zones through **breaches**.
- Each zone has a **breacher shop**. Shops sell the gear that makes breaching possible.
- Parties can split across zones and use voice to plan. Two teams can also work together from different zones.

## Why the same map works

- Build the world once. Players learn it once. Each zone then gives new content.
- Landmarks keep the same shape. A bridge is a skybridge in sci-fi and a stone arch in fantasy.
- Known landmarks help players navigate all three zones.

## Why we did not refactor GTA 6

- GTA 6 is closed-source, owned by Take-Two / Rockstar. No code to refactor.
- The licence bans decompiling, reverse engineering, and derivative works.
- Rockstar's mod rules (Sept 2026) ban changes to official stories, missions, characters, and assets.
- Take-Two sent GitHub 22 takedown notices for decompiled PC builds (Nov 24 – Dec 3, 2026).
- So we build an **original** game in this genre. We do not touch Rockstar code or assets.

## Mirrored systems (same slot, three skins)

| Slot | Modern | Sci-fi | Fantasy |
|---|---|---|---|
| Ride | Car | Hover bike | Mount |
| Weapon | Gun | Energy weapon | Spell |
| Law | Police | Security bots | Guards |
| Info tool | Phone | Scanner | Spellbook / riftglass |
| Currency | Dollar | Chip | Crown |

Mirrored slots save work. They also make travel between zones easy to read.

## The four breach types (agreed)

| Breach type | How it opens | Gear needed | Loop across modern, sci-fi, and fantasy |
|---|---|---|---|
| **Timed gate** | Opens on a fixed schedule. The window is the same in all three zones. | Phase watch (shows the window) and a stabilizer suit or charm. | Players gather before the window. Rare loot sits in the first minutes after it opens. Friends in different zones meet through the same window. |
| **Keyed gate** | Opens with a key item from another zone. Modern key card → fantasy vault. Fantasy rune → sci-fi door. Sci-fi cipher → modern steel room. | The key item and a stabilizer. The key recharges for repeat runs. | A three-zone trade chain. To open a door, you must visit the other two zones. Shops sell hints or key copies at a high price. |
| **Unstable gate** | Always open, but the far side hurts without the right protection. | A stabilizer plus one hazard tool per zone: thermal coat (sci-fi), ward charm (fantasy), filter mask (modern). Each tool works only on its own hazard. | Short, risky resource runs. The far side holds a resource the other zones need. Skilled players sell runs to players who cannot cross. |
| **Crew gate** | Opens when several players stand at once, each holding a zone anchor from a different zone. Three players, three zones. | One zone anchor per zone (sold in that zone's shop) and one stabilizer per player. | Team play. One player from each zone opens the door, and the reward is shared. Each zone's breacher shop becomes a meeting point. |

**Mix rule (decision):** many timed gates, some keyed gates, fewer unstable gates, very few crew gates. Keep the same rules in every zone.

## Cross-zone mission types (agreed)

1. **Split-party heist ("The Vault")** — the party splits across the three zones at the same map spot. Each zone has one lock. All must act at once.
2. **Bounty hunt ("Flush the target")** — a team in one zone pushes the target toward a gate. A second team waits in the next zone.
3. **Corporate espionage ("Three records")** — one secret is split in three parts: a modern file, a sci-fi data core, a fantasy guild ledger. Each team steals one part.
4. **Asset acquisition ("Noise and grab")** — team A makes noise in one zone and pulls guards. Team B steals the asset in a second zone. Team C holds the escape route in the third.
5. **Meet in the middle ("Crossing")** — two teams enter one unstable breach from both sides and repair it from inside.

## What the research says

**Successes and why**
- Make talk necessary. Each side holds half the answer. *Keep Talking and Nobody Explodes* splits the device and the manual between players.
- Take information away on purpose. *GTFO* gives little info and scarce tools. One player holds the scanner and must speak its results.
- Make one player's action change the other player's world. A 2026 ACM study says players in separate worlds feel alone without this.
- Show that help worked. Players must see the effect of their help, or they lose the feeling that they helped win.
- Link players tightly. Games where each action directly affects the partner scored higher in excitement, engagement, and replay value.
- Give waiting players a small job. *Operation: Tango* adds side tasks and lore for the idle player.

**Failures and why**
- Stall-outs. In *Operation: Tango*, when one player is stuck, the other sits idle and feels bad.
- One role is dull, or too hard. Rapid tool switching overwhelmed players in one prototype.
- Separate worlds make people unsure. Different worlds and goals add friction. Players may not know if they helped.
- Forced nonstop talk. A museum co-op study found blocked talk made people solve puzzles "mechanically".
- Different speaking speeds. Slow talkers could not keep pace in a timed voice-driven test.

Sources are listed at the end of this file.

## Test plan (agreed)

1. Paper test first: one mission, three roles, three rooms, walkie-talkies.
2. Try both party shapes: 3 friends (one per zone) against two teams of 3.
3. Test voice-only against voice plus pings.
4. Measure idle time. Target: no player sits idle for more than a fifth of the mission.
5. Ask: "Did you see how your work helped?"
6. Break it on purpose: disconnect one player mid-run.
7. Run each mission twice. If the second run has no tension, add variation.

## Research sources

- Ben Kane on *Keep Talking and Nobody Explodes*: https://voicesofvr.com/98-ben-kane-on-designing-keep-talking-and-nobody-explodes
- *GTFO* design Q&A, Game Developer: http://www.gamedeveloper.com/design/q-a-how-steam-co-op-hit-i-gtfo-i-chooses-depth-over-breadth-in-game-design
- "Asymmetric Gaming Further Apart" (ACM, 2026): https://dl.acm.org/doi/10.1145/3831311
- Hancock et al., "Leveraging Asymmetries in Multiplayer Games": https://markhancock.ca/pmwiki/uploads/Publications/p350-harris.pdf
- *Operation: Tango* impressions, Destructoid: https://www.destructoid.com/operation-tango-agent-side-co-op-impressions
- Museum co-op study (ACM): https://dl.acm.org/doi/fullHtml/10.1145/3649921.3656976
- "Anyway" voice co-op game (ACM): https://dl.acm.org/doi/fullHtml/10.1145/3450337.3483509
- GTA 6 legal and modding facts: see the separate research note from this chat.
