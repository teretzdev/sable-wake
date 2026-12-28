# DesertTempest — canon register (draft)

> **Status: confirmed by the user on 20 Dec 2026.** Sections 1–6 (facts, names, rulings on the open questions, cast, and all 14 continuity rulings) are settled canon for the table. Locations stay **draft**: the 6 site ids are kept and more may be added.
>
> The `raw/` entries are untouched generator output, so they are **not** edited. When a ruling differs from an entry, the ruling wins at the table. Change any line and tell me; I will update this file, the guide and the viewer.

## 1. Settled facts (not draft)

From the 8 labeled maps and `source/Info.txt`:

- Grid: 128 px per square. Maps: Akkoro's Oasis; Battledream Outside and Inside; Festival; Grave of the Cavern Worm Entrance, Caves and Subsurface; Sandwalkers of Perfect Breath.
- Map keys are fixed: A1–A6 (oasis), D1–D4 + Votam-Z (bunker), B1–B8 (Grave), C1–C4 (Sandwalkers), plus the letter markers listed in section 3.
- Festival is the same crater as Battledream - Outside, drawn with stalls, banners and a lit stage over the east hatch.

From the Motorhog Subsystem PDF (ORC License; credit kept on the viewer and in `source/motorhog-subsystem.md`):

- Three modes: **Race** (single pilot, Race Points), **Death Rally** (crews of 2+, 7 zones, mounted siege weapons), **Demolition Arena** (derby: Total Demolition, Battle to the Death, Skull Hunt).
- Vehicles: Junkel Dieselrat (150 gp), Junk Rocketbeettle (450 gp), Rampart Motored Lifter (450 gp). Fuel: diesel.
- Mounted weapons: Spinning Pop-Shooter (260 gp), Firespitter (350 gp), Whack-a-Man (650 gp), Zoom-Boom (1,500 gp).
- Obstacles include Mild Curve, Steep Curve, Falling Rocks, Growing Stakes, Stampede, Chasing Ghosts, Heavy Fog and Colossal Vigilant.

## 2. Names and titles

| Thing | Canon (draft) | Notes |
| --- | --- | --- |
| Region | DesertTempest | The Tempest = the seasonal sandstorm. |
| The festival | **Festival of Spurs and Smoke** | Formal name (story 54). "The Festival" in play. |
| The race meet | **The Tempest Cup** | Three events: Grand Race, Death Rally, Skull Hunt. Promised purse: **1,000 gp** (group 18). |
| The machine | **Votam-Z** | Buried pre-cataclysm engine under Battledream crater. It is a machine, not a god. |
| The sleeping god | **The Cavern Worm** (55) | Alive, asleep in the deep below B2; the B8 vault is its hoard gate. "Dead titan" in 36 = its old outer husk. |
| The founder | **Akkoro** | Founder of the oasis, three generations back. Akkoro Tideglass (shop 12) is a namesake descendant. |
| The oasis | Akkoro's Oasis | An oasis-town, not a big city. "The city" in 16 and 51 is loose wording. |

## 3. Open questions — confirmed rulings

1. **Locations are not final.** All six ids (`akkoro-oasis`, `battledream`, `festival`, `cavern-worm`, `sandwalkers`, `region`) stay `draft`. New sites get a new id in `worldsmith-plan.json` and a new row in `_index.json`-driven viewer.
2. **MT / MH markers (oasis map).** Draft: **MT = Motor Track** — a waypoint on the Circuit's time-trial route round the oasis (near A2, A4, A5, A6). **MH = Motorhog Halt** — a fuel and repair cache for vehicles (near A3, A5, A6, the lake's south-east shore and A2). Both markers sit on places a vehicle crew would use; if they mean something else on your map, tell me and I will change this line.
3. **W (B2) and H (A5).** **W = the Worm's bolt-hole**: the dashed box on the east side of B2 where the Cavern Worm retreats (confirmed by encounter 31). **H = the cistern hatch**: the access hatch in the A5 dashed square that leads to the buried cistern (quest 49, treasure 37).
4. **Festival = Battledream crater.** Yes. One place, two ids: `battledream` for the site and bunker, `festival` for the event overlay.
5. **Who is Akkoro?** See section 2.
6. **Level band.** Campaign band **3–9**. Starter quest 48 runs at 1–3 (or scale it up); 49 at 4–6; 52 at 5–7; the Votam-Z finale at 7–9.
7. **Tech level.** Fantasy gear plus diesel-powered combustion vehicles, black-powder-style mounted weapons, and one strange machine (Votam-Z). Votam-Z works like **magic built as mechanism** ("forge-gin", "steamforged" in 24): treat its effects as arcane machinery.
8. **Ruleset (new question).** The WorldSmith entries use 5e-style stat blocks (AC, HP dice, Challenge Rating, "DC 13 Dexterity saving throw"). The Motorhog PDF uses Pathfinder 2e terms (Fort +9, 3 actions, "DC 5 flat check", rare item levels, prices in gp/sp). Draft: **stat blocks as written; Motorhog races use the Motorhog rules as written.** The race night sheet (`race-night.md`) adds a simple 5e-style skill-check version for groups that do not want two systems.

## 4. Fuel and the Tempest Current

- Engines burn **diesel** (shop 13 sells it; the Rustcarts steal it).
- Story 54's **Tempest Current** is elemental pressure drawn from the crater pit by Votam-Z. The Circuit's secret (53, 54): race fuel is diesel **cut with Tempest Current**, refined through Votam-Z's pressure core (38). This is why the machine's surges matter to the races and why the Circuit wants it quiet during the Festival (51).

## 5. The cast (one row per person)

| Name | Role | Site | Source entries |
| --- | --- | --- | --- |
| Hesira Vale-of-Salt | High Warden of the Oasis (office head) | akkoro-oasis | 16 |
| The Water-Warden (elder, male) | Keeper of the pump-house at A1; the "water-warden" who hires the party; use the 01 stat block | akkoro-oasis | 01, 12, 22, 48, 49 |
| Tarek the Brasshand | Pump-Master Prime | akkoro-oasis | 16 |
| Nadir of the Long Shade | Dune Marshal (oasis patrols) | akkoro-oasis | 16 |
| Salia Nine-Scrolls | Ledger-Warden | akkoro-oasis | 16 |
| Berrik Thane | Digmaster; well-digging foreman at A4 | akkoro-oasis | 03, 16 |
| Akkoro Tideglass | Water Exchange broker | akkoro-oasis | 12 |
| Sable Venn | Caravan master, smuggler-route broker, smuggler | akkoro-oasis / region / B5 | 02, 30, 34, 48 |
| Mara Venn | Sable's kin; dive-scout at the A2 siphon | akkoro-oasis | 23 |
| Sivra Venn | Soot-stained vault engineer at D2; Sable's cousin | battledream | 04, 51 |
| Kessa Varn | Pit Chief of the Battledream Crew (the office) | battledream | 17, 51 |
| Brakka D4 | Pit chief of the Pit Garage floor; reports to Kessa | battledream | 05 |
| Brannic Toll | Deputy Spark | battledream | 17 |
| Sella Dray | Forge Marshal | battledream | 17 |
| Tovan Slate | Gun Captain | battledream | 17 |
| Nima Quill | Driver-Lead | battledream | 17 |
| Orvo Penn | Ledger Warden (crew debts) | battledream | 17 |
| Grinxa Writch | Owner, Pit Garage shop | battledream | 13 |
| Engineer Halven | Junior engineer, catwalk pressure lock | battledream | 24 |
| "Brann Ironmask" | Kessa Varn's enforcer captain; the heavy who delivers the pit chief's demand in 51 | battledream | 51 |
| Talia Vey, the Ashen Ledger | Circuit Master | festival | 18 |
| Karrik Sunwhistle | Marshal-Prime | festival | 18 |
| Nema Thrice-Counted | Master Bookmaker | festival | 18 |
| Jorren Silkmask | Promoter of the Crater | festival | 06, 18, 25, 39 |
| Sahra of the Red Veil | Circuit Dune Marshal (outriders) | region / festival | 18 |
| Veylen Cask | Festival promoter and bookkeeper (the vendors' side) | festival | 06 |
| Vexa Torchwhistle | Tempest Circuit champion racer ("Vexa" in 07; "Vexa Tarsk" in 25 is her street alias) | festival | 07, 25, 27 |
| Darin Vale, Hollis Fenn | Circuit bookmaker's runner and a festival racer | festival | 25 |
| Ressa Keen, Tharo Sunsnare | Owners, Festival Row | festival | 14 |
| Varka Two-Miles | High Kart-Khan of the Rustcart Clans | region | 19 |
| The Masked Keeper | Masked broker at B1; sets the price for the B8 gate | cavern-worm | 08, 52 |
| High Wormspeaker Selyra Vane | Spiritual head of the Wormbound ("Elder Sava" in 31) | cavern-worm | 20, 31 |
| Tarn of the Bone Torch | Spiral-keeper | cavern-worm | 20 |
| Hesk Rill | Gatewarden at B8 | cavern-worm | 20, 52 |
| Nhal Voss | Wormbound gate-guide and lamplighter at B1 | cavern-worm | 57 |
| Ssael of the Spiral | Runs the Keeper's Pavilion stall; blesses charms | cavern-worm | 59 |
| Rell Varn | Sinkhole bone-scavenger and broker | cavern-worm | 58 |
| Sella Mossmark | Hiding delver cartographer; holds half the vault map | cavern-worm | 09, 52 |
| Sabil of the Perfect Breath | Elder and Breath-Master of the Sandwalkers | sandwalkers | 10, 21, 53 |
| Talan Vey, the Quiet Lung | Senior Ring Warden, keeper of the Quiet Ring ("Elder Talan" in 32, "Talen of the Salt Pavilion" in 33) | sandwalkers | 21, 32, 33 |
| Tavi Quickstep | Sandwalker scout | sandwalkers | 11 |
| Scout Iven | Sandwalker scout (with Tavi at the trial) | sandwalkers | 32 |
| Sahra of the Sandwalkers | Owner, Perfect Breath Apothecary | sandwalkers | 15 |

Kin note: Sable Venn, Sivra Venn and Mara Venn are cousins; keep their surnames. "Sella" Mossmark and "Sella" Dray are unrelated (common desert name).

## 6. Continuity fixes (clashes and how to rule)

| # | Clash | In entries | Ruling |
| --- | --- | --- | --- |
| 1 | Two "pit chiefs": Brakka D4 and Kessa Varn; a third name, Brann Ironmask | 05, 17, 51 | Kessa Varn is the Pit Chief. Brakka D4 runs the garage floor. Brann Ironmask is Kessa's enforcer. |
| 2 | Engineer named "Sella Vane" | 51 vs 04 | Read as Sivra Venn (typo). Halven (24) is a junior engineer. |
| 3 | Promoter named three ways | 06, 18, 25, 39 | Jorren Silkmask is the Circuit's Promoter of the Crater. Veylen Cask is the vendors' promoter and bookkeeper. "The promoter" in 25 and 39 = Jorren. |
| 4 | Champion aliases | 07, 25, 27 | One person: Vexa Torchwhistle. |
| 5 | "Water-warden" and "High Warden" | 01, 16, 48, 49 | Two people: the Water-Warden (01 stat block) runs the pump-house; Hesira Vale-of-Salt heads the order. |
| 6 | Sandwalker "elder": Sabil vs Talan | 10, 21, 32, 33 | Sabil is the elder. Talan Vey is the senior Ring Warden and runs the trial. |
| 7 | Wormbound leader: Masked Keeper vs Selyra Vane vs "Elder Sava" | 08, 20, 31, 52 | Selyra Vane is the Wormspeaker (Elder Sava = her). The Masked Keeper is the B1 broker who sells passage. |
| 8 | "The city" / "lower wards" | 16, 51 | Read as the crater compound and the Pit. Akkoro's Oasis is a town. |
| 9 | Which derby is in the Cup | 54 vs 50, 26–28 | The Cup = Grand Race (26, Race mode) + Tempest Death Rally (27, Death Rally) + Skull Run (28, Demolition Arena, Skull Hunt victory). Story 54's "Demolition Derby" is the Skull Hunt. |
| 10 | Two B5 pool monsters: Greenback Mirelurker (30) and Pool-Bound Caustic Eel (60) | 30, 60 | The eel (CR 5) is the adult under the crust; the mirelurkers are its brood (use a few smaller ones). |
| 11 | Sable Venn at B5 | 30 | She leads the crystal-harvest expedition as paymaster; or swap in Rell Varn (58). |
| 12 | Fuel: diesel (PDF, 13) vs "something impossible and sacred" (53, 54) | 53, 54 vs 13 | Diesel cut with Tempest Current; see section 4. |
| 13 | "Tomb of a dead titan" (36) vs sleeping god (54, 55) | 36, 54, 55 | The Worm is alive and asleep; the "dead titan" is its shed husk, which the Grave complex is built around. |
| 14 | Stat blocks (5e) vs Motorhog (PF2e) | all vs PDF | Section 3, item 8. |

## 7. Stock gaps (for the race night sheet; draft notes)

- No WorldSmith entry lists the three vehicles or four mounted weapons for sale. Only the Rustcarts (19), Vexa (07) and the Grand Race (26) mention Junkel Dieselrats, and 19 mentions Junk Rocketbeetles. Ruling: **the Battledream Pit Garage (13) sells all three vehicles and all four weapons at the PDF prices**, on 1d4 days' order; in stock at Festival time: two Junkel Dieselrats and one Junk Rocketbeettle.
- "Rampart Motored Lifter" is rare with no listed level in the PDF; treat it as level 5 rare, like the Rocketbeettle.
- The Tempest Cup purse: 1,000 gp promised (18), short on the day (50, 39). The shortfall is the Circuit's (Talia Vey's) doing; the Purse Clerk is the scapegoat.
