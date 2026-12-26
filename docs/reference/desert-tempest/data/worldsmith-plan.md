# DesertTempest - WorldSmith run sheet (draft locations)

> **Status:** Generated: 72 of 72 WorldSmith entries captured in raw/ (waves 1–3, 20 Dec 2026). Canon rulings confirmed (see canon.md); locations remain DRAFT (6 site ids kept, more may be added).
>
> Version 1.2 - 72 entries (all generated) - all locations are `draft`.

Readable copy of `worldsmith-plan.json` (the source of truth). See `world.md` for the world brief, `canon.md` for the rulings, and `README.md` for the folder guide.

## Sources

- **maps:** source/maps/ (8 labeled maps, 128 px grid; see source/maps.json)
- **motorhog:** source/Motorhog Subsystem - Final v1.0 (extracted text).txt (rules index: source/motorhog-subsystem.md)
- **info:** source/Info.txt
- **credit:** Motorhog Subsystem: Plogoroid Ancestry, Stellar Ballad, CHAOSANDMAGIC (c) Mario Erick Barrera, art Veronica @voryloop Arguello. ORC License. Based on Pathfinder 2e.

## How to run

1. In WorldSmith pick the generator Type: npc, shop, group, encounter, dungeon, treasure, trap, quest, story, monster.
2. Fill the structured fields listed in entry.fields where the form has them. Any value the form does not accept goes into the custom note.
3. Paste entry.note into the 'Custom note...' box.
4. Generate, then capture the raw output to raw/<file>.json like VerdantAI/data/bandit-base/raw/.
5. entry.file is the working file name; entry.title is a working title and may differ from the final generated title.

## Locations (draft - add more here)

| id | Name | Status | Role | Maps | Keys |
| --- | --- | --- | --- | --- | --- |
| `akkoro-oasis` | Akkoro's Oasis | draft | Hub, water politics, start of the region | Akkoro Oasis - Labeled.webp | A1, A2, A3, A4, A5, A6, MT, MH |
| `battledream` | Battledream | draft | Hidden crater bunker, Votam-Z, pit garage | BATTLEDREAM - Outside (Labeled).webp<br>BATTLEDREAM - Inside - Labeled.webp | A (x3), hatch, D1, D2, D3, D4, Votam-Z |
| `festival` | Festival | draft | Yearly fair and Motorhog race night on the Battledream crater | Festival - Labeled.webp | stalls NW, stalls NE, banners, stage, crater bowl |
| `cavern-worm` | Grave of the Cavern Worm | draft | Dungeon delve, boss, big rewards | Grave of the Cavern Worm - Entrance - Labeled.webp<br>Grave of the Cavern Worm - Labeled.webp<br>Grave of the Cavern Worm - Subsurface - Labeled.webp | B1, sinkhole, B2, W, B3, B4, B5, B6, B7, B8 |
| `sandwalkers` | Sandwalkers of Perfect Breath | draft | Canyon order, breath trials, lore | Sandwalkers of Perfect Breath - Labeled - With FG.webp | C1, C2, C3, C4 |
| `region` | DesertTempest (open dunes and the Tempest) | draft | Ties the sites together: story, chases, raids | - | - |

### Open questions

- Locations are not final. Add new sites to locations[] and the entries that use them.
- MT and MH markers on Akkoro's Oasis have no legend. Meaning open.
- W (in B2) and H (in A5) have no legend. Draft guesses: W = worm chamber, H = hatch.
- Festival is treated as a state of the Battledream crater.
- Who is Akkoro? Draft: the oasis founder; the keeper is the water-warden.
- Level band draft: 3-9. Tech level draft: fantasy plus combustion vehicles.

## WorldSmith generator fields

| Generator | Fields on the form |
| --- | --- |
| npc | Detail Level, Challenge Rating, Race, Occupation, Alignment, Legendary Actions |
| shop | Type, Inventory Size, Price Range |
| group | Type Organization, Size, Alignment, Influence Level, Age, Leadership Style, Recruitment, Headquarters, Secrecy Level, Goals, Resources, Activities |
| encounter | Encounter Style, Location, Target Challenge Level, Setting, Objectives, Time of Day, Weather Conditions, Npc Involvement, Lore and Background |
| dungeon | Room Types, Hazards, Enemies, Mechanics, Type Theme, Number of Rooms, Challenge Rating, Entrance, Boss, Reward |
| treasure | Type, Number In Party, Estimated Value, Loot Rarity, Environment |
| trap | Trap Type, Trigger Mechanism, Effect Type, Damage Type, Severity, Countermeasure, Integration With Environment, Location, Complexity, Activation Delay, Audibility, Reset Mechanism, Visibility |
| quest | Detail Level, Quest Type, Setting, Tone, Difficulty Level, Quest Duration, Antagonist, Allied Npc, Reward Type, Specific Challenge, Moral Dilemma, Resolution |
| story | Genre, Theme, Tone, Number of Sessions, Number of Players, Start Level, End Level, Quest Impact, Main Conflict, Major Quest, Central Story, Antagonist, Allies, Subplots, Specific Challenges, Moral Dilemmas, Story Resolution, Twists |
| monster | Challenge Rating, Type, Size, Alignment, Origin, Legendary Actions |

## Entry counts

| Generator | Entries |
| --- | --- |
| NPCs (`npc`) | 14 |
| Shops (`shop`) | 6 |
| Groups (`group`) | 6 |
| Events (Encounter generator) (`encounter`) | 13 |
| Dungeons (`dungeon`) | 2 |
| Treasures (`treasure`) | 7 |
| Traps (`trap`) | 9 |
| Quests (`quest`) | 7 |
| Story (`story`) | 1 |
| Monsters (`monster`) | 7 |
| **Total** | **72** |

## Entries

### NPCs (01-65)

#### `01_npc_oasis_warden` - The Water-Warden of Akkoro's Oasis

Generator **npc** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Detail Level:** High
- **Challenge Rating:** 4
- **Race:** Human
- **Occupation:** Water-warden and oasis broker
- **Alignment:** Lawful neutral
- **Legendary Actions:** No

> **Custom note:** The water-warden of Akkoro's Oasis: an old, sun-leathered broker who rations the only sweet water for a hundred miles from a shaded stone pump-house on the shore of lake A1. The warden keeps peace between caravan masters, Sandwalker pilgrims and Tempest Circuit pit crews, holds the brass keys to the pump, and privately fears what stirs in the dark pool (A2) and the old pit (A4). Speaks softly, never drinks before guests, and remembers every debt.

#### `02_npc_caravan_master` - Caravan Master of the Dune Road

Generator **npc** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Detail Level:** High
- **Challenge Rating:** 6
- **Race:** Human
- **Occupation:** Caravan master and diesel runner
- **Alignment:** Neutral good
- **Legendary Actions:** No

> **Custom note:** A road-worn caravan master who hauls diesel, spare tyres and contraband from the trail head at A6 toward the crater at Battledream across the dunes. Lost two wagons to the Rustcart clans on the last run and needs drivers who can fight from a moving vehicle. Knows the dashed square at A5 is not empty, and that someone has been buying digging tools in the oasis.

#### `03_npc_well_foreman` - Foreman of the Old Pit

Generator **npc** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Detail Level:** High
- **Challenge Rating:** 3
- **Race:** Human
- **Occupation:** Well-digger and foreman of the pit crew
- **Alignment:** Chaotic neutral
- **Legendary Actions:** No

> **Custom note:** The stubborn foreman of the well-digging crew working the old pit at A4 for the water-warden. Convinced the old paving grid at A5 hides a sealed cistern, the foreman has been blasting at night with borrowed charges and has not climbed out of the pit since the last blast. Carries a pick, a lamp and a grudge against the water-warden's rationing.

#### `04_npc_votam_engineer` - Engineer of Votam-Z

Generator **npc** - Location `battledream` (Battledream)

- **Detail Level:** High
- **Challenge Rating:** 7
- **Race:** Human
- **Occupation:** Combustion engineer of Votam-Z
- **Alignment:** Neutral
- **Legendary Actions:** No

> **Custom note:** The soot-stained engineer who keeps the Votam-Z machine alive from the workshop at D2 and sleeps in the bunk room at D3. Uses a green power crystal as her only lamp and knows the exact pressure where the machine starts to sing, and where it starts to scream. Needs rare parts from the surface, trusts no one who cannot read a gauge, and wants to know what the vault gate at B8 is shielding.

#### `05_npc_pit_chief` - Pit Chief of Battledream

Generator **npc** - Location `battledream` (Battledream)

- **Detail Level:** High
- **Challenge Rating:** 8
- **Race:** Human
- **Occupation:** Pit chief and race boss of Battledream
- **Alignment:** Lawful evil
- **Legendary Actions:** No

> **Custom note:** The broad, easy-smiling pit chief who runs the Battledream garage and its race crews from the lounge at D4. Decides who gets fuel, who gets an engine, and who may drive in the Tempest Run at the Festival above. Never drives, grooms a champion, and fears the Tempest Circuit will take Battledream away from him. Keeps a loaded shotgun under the couch cushions.

#### `06_npc_festival_promoter` - Promoter of the Festival

Generator **npc** - Location `festival` (Festival)

- **Detail Level:** High
- **Challenge Rating:** 5
- **Race:** Human
- **Occupation:** Festival promoter and Master of Ceremonies
- **Alignment:** Chaotic neutral
- **Legendary Actions:** No

> **Custom note:** The gaudy, fast-talking promoter of the Festival at the Battledream crater. Runs the lit stage above the hatch, sells the crowd the idea that tonight's Tempest Death Rally is the greatest race in the desert, and handles the book and the bets. Has promised payouts he cannot cover and will do anything to keep the crowd from finding out.

#### `07_npc_champion_racer` - Champion of the Tempest Circuit

Generator **npc** - Location `festival` (Festival)

- **Detail Level:** High
- **Challenge Rating:** 9
- **Race:** Human
- **Occupation:** Motorhog champion and Circuit driver
- **Alignment:** Chaotic neutral
- **Legendary Actions:** No

> **Custom note:** The reigning champion of the Tempest Circuit: a scarred driver with a stripped Junkel Dieselrat, a pilot's visor and a taste for the bonus table. Charming on the podium, ruthless on the course: cuts rivals into the outer crater, saves caltrops for the final stretch, and treats any loss as a personal insult. The crowds love the champion; the pit chiefs hate them.

#### `08_npc_wormbound_keeper` - Keeper of the Grave

Generator **npc** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Detail Level:** High
- **Challenge Rating:** 6
- **Race:** Human
- **Occupation:** Wormbound keeper of the Grave
- **Alignment:** Lawful evil
- **Legendary Actions:** No

> **Custom note:** The masked keeper of the Grave of the Cavern Worm who tends the blue-grey pavilion at B1 and the spiral drawn in the sand. Collects bones from the sinkhole, leaves offerings in the little north chamber at B6, and insists the worm is not dead but only sleeping beneath the silver sandfall in B2. Knows the way down to the vault gate at B8 and will trade it for a living sacrifice.

#### `09_npc_lost_delver` - The Lost Delver

Generator **npc** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Detail Level:** High
- **Challenge Rating:** 4
- **Race:** Halfling
- **Occupation:** Lost tomb-delver and map thief
- **Alignment:** Neutral good
- **Legendary Actions:** No

> **Custom note:** A dusty, limping delver hiding in the tunnels of the Grave of the Cavern Worm after a failed expedition. Escaped the web chamber at B4 and watched something huge move through the glow of the green pool at B5. Carries a half-finished map of the tunnels and the only key to the sunken sinkhole at B1, and will not go back down alone.

#### `10_npc_breath_elder` - Elder of Perfect Breath

Generator **npc** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Detail Level:** High
- **Challenge Rating:** 10
- **Race:** Human
- **Occupation:** Elder of the Sandwalkers of Perfect Breath
- **Alignment:** Lawful neutral
- **Legendary Actions:** Yes

> **Custom note:** The ancient elder of the Sandwalkers of Perfect Breath, who teaches the canyon order to hold one perfect breath through the worst of the desert tempest. Holds court in the hexagonal pavilion at C1 inside the cobble ring at C2, sends scouts to the cave at C4, and guards the order's relic. Believes the world outside the canyon is drowning in noise and fumes, and that the combustion engines at Battledream are a sickness.

#### `11_npc_breath_scout` - Sandwalker Scout

Generator **npc** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Detail Level:** High
- **Challenge Rating:** 5
- **Race:** Human
- **Occupation:** Sandwalker scout and breath-tester
- **Alignment:** Neutral
- **Legendary Actions:** No

> **Custom note:** A young, quick-footed Sandwalker scout who meets strangers at the canyon mouth before they reach the tents at C3. Tests visitors by asking them to sit still and count breaths, races them across the salt flat, and reports straight to the elder at C1. Tempted by the speed of the Motorhogs at Battledream and ashamed of the temptation.

### Shops (12-66)

#### `12_shop_water_exchange` - Akkoro's Water Exchange

Generator **shop** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Type:** Water market and desert outfitters
- **Inventory Size:** Medium
- **Price Range:** Moderate to expensive

> **Custom note:** Akkoro's Water Exchange, a canvas-roofed market on the shore of lake A1 where the oasis sells sweet water, skins, rations, desert gear, sun-cloaks and camel tack. Prices rise with every rumour of drought, and the water-warden's seal is stamped on every jar. A discreet back shelf holds water-testing charms and maps of the wells.

#### `13_shop_pit_garage` - Battledream Pit Garage

Generator **shop** - Location `battledream` (Battledream)

- **Type:** Combustion garage, fuel depot and siege-weapon market
- **Inventory Size:** Large
- **Price Range:** Expensive

> **Custom note:** The Battledream Pit Garage in the hall at D1, stocked from the workshop at D2: diesel fuel, tyres, spare engines, tools and mounted siege weapons built for Death Rallies (Spinning Pop-Shooter, Firespitter, Whack-a-Man and the rare Zoom-Boom), plus the junk vehicles Junkel Dieselrat, Junk Rocketbeettle and Rampart Motored Lifter. Everything is sold with a pit chief's markup and a racing licence.

#### `14_shop_festival_row` - Festival Row

Generator **shop** - Location `festival` (Festival)

- **Type:** Festival stalls and fairground market
- **Inventory Size:** Medium
- **Price Range:** Cheap to moderate

> **Custom note:** Festival Row: the tent stalls along the upper rim of the Battledream crater, lit by braziers and banner poles during the Festival. Sells spiced skewers, cactus beer, sun-charms, race tokens, luck trinkets, caltrops and cheap fireworks. The bookmaker's stall takes bets on the Tempest Death Rally and offers odds on who survives the first zone.

#### `15_shop_breath_apothecary` - The Perfect Breath Apothecary

Generator **shop** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Type:** Apothecary and breath-tonic shop
- **Inventory Size:** Small
- **Price Range:** Moderate

> **Custom note:** The Perfect Breath Apothecary, a quiet canvas stall among the tents at C3 run by the Sandwalkers. Sells breath-tonics, silt filters, lung balms, calming incense, desert herbs and hand-blown vials from the crystal cave at B7. The elder at C1 sets the price: coin is accepted, but a true favour is preferred.

### Groups (16-21)

#### `16_group_wellwardens` - The Well-Wardens of Akkoro

Generator **group** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Type Organization:** Civic water-keepers and militia
- **Size:** Small (two dozen wardens and diggers)
- **Alignment:** Lawful neutral
- **Influence Level:** Local
- **Age:** Three generations
- **Leadership Style:** Elder warden and elected foremen
- **Recruitment:** Sworn by the pump
- **Headquarters:** Akkoro's Oasis (pump-house on A1)
- **Secrecy Level:** Open
- **Goals:** Protect the water, keep the peace, keep the oasis out of the Circuit's hands
- **Resources:** Sweet water, cisterns, masons, camel patrols
- **Activities:** Rationing water, guarding the lake, digging wells, judging disputes, watching A2 and A4

> **Custom note:** The Well-Wardens of Akkoro, the sworn keepers of Akkoro's Oasis: wardens, diggers and pump-masters who ration the sweet water of lake A1, patrol the dunes around A6 and judge disputes at the pump-house. Stretched thin by drought, the digging at A4 and A5, and the racers who arrive thirsty.

#### `17_group_battledream_crew` - The Battledream Crew

Generator **group** - Location `battledream` (Battledream)

- **Type Organization:** Combustion pit crew and racing stable
- **Size:** Medium (engineers, gunners, drivers)
- **Alignment:** Lawful evil
- **Influence Level:** Regional
- **Age:** A decade
- **Leadership Style:** Pit chief with an iron hand
- **Recruitment:** Apprenticeship and indenture
- **Headquarters:** Battledream (D1-D4, Votam-Z)
- **Secrecy Level:** Hidden behind the crater hatch
- **Goals:** Keep Votam-Z running, win the Tempest, sell engines to the highest bidder
- **Resources:** Votam-Z, diesel stock, siege weapons, three vehicle classes, workshop and bunk room
- **Activities:** Building and tuning Motorhogs, racing, refuelling, testing weapons in the crater

> **Custom note:** The Battledream Crew: engineers, gunners and drivers who live below the crater hatch and tend the Votam-Z machine. They build and sell Motorhogs, supply the Festival's races, and guard the dark. Loyalty runs from the pit chief down, and every crew member owes the crew the price of their first engine.

#### `18_group_tempest_circuit` - The Tempest Circuit

Generator **group** - Location `festival` (Festival)

- **Type Organization:** Racing league and event promoters
- **Size:** Medium (promoters, marshals, bookmakers, crews)
- **Alignment:** Chaotic neutral
- **Influence Level:** Regional
- **Age:** Young, a few seasons
- **Leadership Style:** A board of promoters and bookmakers
- **Recruitment:** Sponsors, drivers and hired muscle
- **Headquarters:** The Festival circuit (Battledream crater and dune track)
- **Secrecy Level:** Public
- **Goals:** Run the biggest, bloodiest race in the desert and sell it to the crowds
- **Resources:** Money, banners, marshals, the race course, the book
- **Activities:** Promoting the Festival, setting odds, paying prize purses, hiring drivers, bending the rules

> **Custom note:** The Tempest Circuit: the promoters, marshals and bookmakers who stage the Festival races at the Battledream crater and along the dune track. They employ the champion, pay the purses (when they can) and turn a blind eye to what the pit chiefs do below the hatch. This season the Circuit has promised a purse of a thousand gold.

#### `19_group_rustcarts` - The Rustcart Clans

Generator **group** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Type Organization:** Warband of combustion raiders
- **Size:** Medium (several vehicles, crews of two to four)
- **Alignment:** Chaotic evil
- **Influence Level:** Regional
- **Age:** Two generations
- **Leadership Style:** A war-rig captain and the fastest driver
- **Recruitment:** Prisoners, runaways, anyone who can hold a wrench or a gun
- **Headquarters:** None: the open dunes and wreck-camps
- **Secrecy Level:** Mobile
- **Goals:** Loot caravans, steal fuel and engines, rule the dune roads
- **Resources:** Armoured war-rigs, rusted Pop-Shooters, caltrops, fear
- **Activities:** Ambushing convoys, racing victims down for sport, hijacking Motorhogs, raiding the oasis edge

> **Custom note:** The Rustcart Clans: desert raiders who bolt scrap armour and siege weapons onto stolen Junkel Dieselrats and Junk Rocketbeetles and fall on caravans along the dune road between Akkoro's Oasis and Battledream. They treat every ambush as a Death Rally and every victim as a race to be won.

#### `20_group_wormbound` - The Wormbound

Generator **group** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Type Organization:** Cult of the sleeping worm
- **Size:** Small (a dozen masked keepers and diggers)
- **Alignment:** Lawful evil
- **Influence Level:** Local
- **Age:** Older than the oasis
- **Leadership Style:** The masked keeper at B1
- **Recruitment:** Offerings and rescued orphans
- **Headquarters:** Blue-grey pavilion at B1 and the shrine at B6
- **Secrecy Level:** High
- **Goals:** Keep the worm asleep, collect offerings, open the vault gate at B8 for the worthy
- **Resources:** Tunnel maps, old keys, offerings, web-choked passages
- **Activities:** Tending the pavilion, bone-gathering, guiding delvers, guarding B7 and B8

> **Custom note:** The Wormbound: masked keepers who tend the pavilion at B1 and the spiral in the sand, worship the Cavern Worm as a sleeping god, and collect bones and offerings from the sinkhole. They know which tunnels are safe, fear the web chamber at B4, and guard the vault gate at B8 for a worthy visitor.

#### `21_group_sandwalkers` - The Sandwalkers of Perfect Breath

Generator **group** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Type Organization:** Monastic order of breath-holders
- **Size:** Small (about forty initiates and elders)
- **Alignment:** Lawful neutral
- **Influence Level:** Local
- **Age:** Ancient
- **Leadership Style:** The elder and the breath-mothers
- **Recruitment:** The Trial of Perfect Breath
- **Headquarters:** The hex pavilion (C1) inside the cobble ring (C2)
- **Secrecy Level:** Guarded
- **Goals:** Preserve the Perfect Breath, keep the canyon hidden, resist the smoke and noise of the Circuit
- **Resources:** Breath-lore, the relic, apothecary, canyon springs, the cave at C4
- **Activities:** Breath-tests, tending salt gardens, healing, sending scouts to C4 and the canyon mouth

> **Custom note:** The Sandwalkers of Perfect Breath: a canyon order who live on the cracked salt flat, gather in the hexagonal pavilion at C1 inside the cobble ring at C2, sleep in the tents at C3 and send their young to the cave at C4. They teach one perfect breath to survive the tempest, heal the sick, and distrust the combustion engines that foul the air beyond their canyon.

### Events (Encounter generator) (22-34)

#### `22_event_water_riot` - First Light at the Water Pump

Generator **encounter** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Encounter Style:** Roleplay
- **Location:** Akkoro's Oasis, the pump-house on lake A1
- **Target Challenge Level:** 3
- **Setting:** Dawn queue at the oasis pump
- **Objectives:** Stop the fight, find who cut the water line, calm the crowd
- **Time of Day:** Dawn
- **Weather Conditions:** Hot and clear
- **Npc Involvement:** Water-warden (01), caravan master (02), thirsty pilgrims
- **Lore and Background:** The pump valve was cut overnight and a jar of sweet water is gone

> **Custom note:** First light at the pump-house on lake A1: a long queue of pilgrims and drovers turns into a brawl when someone finds the pump valve cut and a jar of sweet water missing. The water-warden needs the party to stop the fight, read the cut valve and follow the wet footprints before the crowd turns on the wardens.

#### `23_event_dark_pool` - Something in the Dark Pool

Generator **encounter** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Encounter Style:** Exploration
- **Location:** Akkoro's Oasis, the dark pool at A2
- **Target Challenge Level:** 5
- **Setting:** Black-rimmed rock basin in the south-east corner
- **Objectives:** Find why the pool is draining, recover the warden's probe, survive the thing in the water
- **Time of Day:** Dusk
- **Weather Conditions:** Still and warm
- **Npc Involvement:** A missing warden's lamp and rope
- **Lore and Background:** The dark pool drains at night; the water smells of oil and iron

> **Custom note:** The dark pool inside the black rock basin at A2 is draining overnight into a gap at the bottom. A pale thing with too many joints hauls a warden's rope-lamp under the surface. The water smells of oil and iron, and the rock rim holds old MT marks. Exploration: climb down, probe the gap, and decide whether to plug the drain or let the dark pool empty.

#### `24_event_votam_surge` - Votam-Z at Full Pressure

Generator **encounter** - Location `battledream` (Battledream)

- **Encounter Style:** Exploration
- **Location:** Battledream inside, the Votam-Z pit and the catwalk at D1
- **Target Challenge Level:** 6
- **Setting:** Teal glass walkway looping the machine pit
- **Objectives:** Shut the pressure valve, cross the walkway during the surge, save the crew in the hall
- **Time of Day:** None (underground)
- **Weather Conditions:** Steam and heat
- **Npc Involvement:** Votam-Z engineer (04), Battledream crew
- **Lore and Background:** The machine surges when its fuel mix runs lean

> **Custom note:** Votam-Z screams: the glass loop around the pit flashes teal, steam punches up through the floor grate in D1, and the gantry arms swing over the pit. Crossing the catwalk is a skill challenge (engine checks, balance, timing); a wrong move drops a character toward the pit and its pressure lock (43). The engineer at D2 knows the valve order.

#### `25_event_festival_night` - The Night Before the Tempest

Generator **encounter** - Location `festival` (Festival)

- **Encounter Style:** Roleplay
- **Location:** Festival at the Battledream crater
- **Target Challenge Level:** 3
- **Setting:** Braziers, stalls and the lit stage above the hatch
- **Objectives:** Win an audience, place a bet, get past the stage guards, learn the race lineup
- **Time of Day:** Night
- **Weather Conditions:** Clear, windy
- **Npc Involvement:** Promoter (06), champion racer (07), pit chief (05), bookmaker
- **Lore and Background:** The Festival opens the night before the Tempest Run

> **Custom note:** The night before the Tempest Run: braziers on the crater rim, stalls selling skewers and luck charms, pennants snapping in the wind, and the lit stage in the east passage. The promoter works the crowd, the champion holds court, and the hatch below the stage stays guarded. A social night of bets, rumours and quiet bargains before the races.

#### `26_event_grand_race` - The Grand Tempest Race

Generator **encounter** - Location `festival` (Festival)

- **Encounter Style:** Combat
- **Location:** Crater rim and dune track around Battledream
- **Target Challenge Level:** 5
- **Setting:** Single-pilot Motorhog Race (Race mode, 6 track events)
- **Objectives:** Win the race on Race Points
- **Time of Day:** Morning
- **Weather Conditions:** Dusty, bright
- **Npc Involvement:** Champion racer (07), Circuit rivals equal to the party
- **Lore and Background:** The Festival's opening race: single-pilot vehicles, about 30 ft speed

> **Custom note:** A Motorhog Racing-mode event using the subsystem: each PC or chosen driver on a single-pilot vehicle (Junkel Dieselrat or similar, speed around 30 ft), with up to six track events mixing racing rounds and obstacles: a mild curve on the crater rim, a steep curve through the dune gap, falling rocks, growing stakes, a stampede of dust-lizards and heavy fog in the low pass. Race Points, piloting checks, bonus items from the d20 table. Rival NPC drivers equal to the number of players.

#### `27_event_death_rally` - The Tempest Death Rally

Generator **encounter** - Location `festival` (Festival)

- **Encounter Style:** Combat
- **Location:** Festival: the Tempest Death Rally, seven zones from the crater rim to the far buttes and back
- **Target Challenge Level:** 7
- **Setting:** Team vehicles, pilot plus gunners, mounted siege weapons
- **Objectives:** Finish first or destroy every rival vehicle
- **Time of Day:** High noon
- **Weather Conditions:** Hot and hazy
- **Npc Involvement:** Four rival crews, champion racer (07), promoter (06)
- **Lore and Background:** The Festival's main event: no rules, 5-10 rounds, seven zones

> **Custom note:** A Death Rally for crews of two to four per vehicle: pilot plus gunners on mounted siege weapons (Spinning Pop-Shooter, Firespitter, Whack-a-Man, Zoom-Boom). Seven zones, 5-10 rounds; pilot actions: Engage, Evade, Maintain Speed, Slam, Slow Down, Speed Up; reckless actions; uncontrolled vehicles slide back a zone. Rival crews act like racers: they attack those ahead or alongside, rarely those behind. Four rival vehicles.

#### `28_event_skull_hunt` - Crater Demolition: Skull Hunt

Generator **encounter** - Location `festival` (Festival)

- **Encounter Style:** Combat
- **Location:** Festival: the crater bowl on the crater floor
- **Target Challenge Level:** 7
- **Setting:** Demolition Derby arena (100 x 100 ft), Skull Hunt
- **Objectives:** Hold the skull the longest in a 10-round Skull Hunt
- **Time of Day:** Late afternoon
- **Weather Conditions:** Dust rising
- **Npc Involvement:** Three rival vehicles with crews of two to four, pit crews
- **Lore and Background:** The skull is dropped at the lip of the Votam-Z hatch on the crater floor

> **Custom note:** A Demolition Derby in the crater bowl (about 100 x 100 feet): the skull is dropped at the lip of the Votam-Z hatch on the crater floor; vehicles capture it on contact, steal it on collision, and score by starting a turn with it aboard. Vehicles cannot be destroyed here and can be repaired with Repair Vehicle (2 actions, Crafting). Pit hazards: paving holes, craters, the stage ramp. Three rival vehicles plus the PCs' vehicle or vehicles.

#### `29_event_web_chamber` - The Webbed Dark

Generator **encounter** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Encounter Style:** Combat
- **Location:** Grave of the Cavern Worm, the web-choked chamber at B4
- **Target Challenge Level:** 6
- **Setting:** Chamber layered with giant white web, eight cocoons, a dark gap
- **Objectives:** Cut the delver free, hold the chamber, get out before the webs close
- **Time of Day:** None (underground)
- **Weather Conditions:** Damp and still
- **Npc Involvement:** Captives in cocoons, web stalkers (56)
- **Lore and Background:** The web stalkers nest in the dark gap under B4

> **Custom note:** The B4 chamber is layered in giant white web, with eight cocoons around a dark gap. Web stalkers (56) live in the dark gap and move through the webs. Pulling a cocoon free alerts them; fire thins the webs but burns the captives. One cocoon holds the lost delver's partner, one holds a mule-load of gear, and one is still moving.

#### `30_event_green_pool` - Breath of the Green Pool

Generator **encounter** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Encounter Style:** Exploration
- **Location:** Grave of the Cavern Worm, the green pool chamber at B5
- **Target Challenge Level:** 6
- **Setting:** Glowing green pool with violet crystals at its edge
- **Objectives:** Cross the pool, harvest a crystal, escape before the fumes build
- **Time of Day:** None (underground)
- **Weather Conditions:** Green vapour
- **Npc Involvement:** None
- **Lore and Background:** The green pool's fumes burn the lungs after one round in the chamber

> **Custom note:** The glowing green pool in B5 gives off vapour that burns the lungs: a Fortitude or Survival check each round in the chamber. The violet crystals at the pool's edge are worth a fortune, and harvesting one takes a steady hand. Something large shifts under the green surface when anyone breaks the pool's crust, and the air turns to poison when it does.

#### `31_event_worm_wakes` - The Worm Wakes

Generator **encounter** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Encounter Style:** Combat
- **Location:** Grave of the Cavern Worm, the glowing sandfall chamber at B2
- **Target Challenge Level:** 9
- **Setting:** Large chamber with rock pillars and a silver sandfall at the lower right
- **Objectives:** Survive the Cavern Worm and drive it back under the sandfall
- **Time of Day:** None (underground)
- **Weather Conditions:** Whirling sand
- **Npc Involvement:** The Cavern Worm (55), Wormbound keepers
- **Lore and Background:** The Worm can be driven back for a season, not killed for good

> **Custom note:** The boss fight: the Cavern Worm (55) erupts from the silver sandfall at B2. Use the rock pillars for cover, the swirling sand as difficult terrain, and the chamber marked W on the east side as the worm's hollow. The Worm can be driven back for a season, not killed for good, and the Wormbound know why.

#### `32_event_breath_trial` - The Trial of Perfect Breath

Generator **encounter** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Encounter Style:** Roleplay
- **Location:** Sandwalkers of Perfect Breath, the cobble ring at C2 and the cave at C4
- **Target Challenge Level:** 4
- **Setting:** Cobble ring with eight tethers, then the dark cave in the north wall
- **Objectives:** Pass the trial of perfect breath: sit in the ring, then stay calm in the dark of C4
- **Time of Day:** Late afternoon into night
- **Weather Conditions:** Calm
- **Npc Involvement:** Elder (10), breath scout (11), Sandwalker initiates
- **Lore and Background:** The order teaches one perfect breath

> **Custom note:** The elder sets the trial: sit inside the cobble ring at C2 while the tethers hum in the wind, then walk to the cave at C4 and spend the night holding one slow breath. Fail and you are sent back to the tents at C3; pass and the order answers one question. The scout (11) breaks the rules to bring candidates water.

#### `33_event_canyon_tempest` - The Tempest in the Canyon

Generator **encounter** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Encounter Style:** Exploration
- **Location:** Sandwalkers of Perfect Breath, the salt flat and canyon walls
- **Target Challenge Level:** 5
- **Setting:** A Desert Tempest rolling through the canyon
- **Objectives:** Cross the salt flat to C4, rescue the scout, warn the elder
- **Time of Day:** Afternoon
- **Weather Conditions:** Sandstorm
- **Npc Involvement:** Breath scout (11) trapped at C4, the elder (10)
- **Lore and Background:** A real tempest hits during the trial

> **Custom note:** A Desert Tempest rolls through the canyon: the salt flat vanishes under moving sand, the tent ropes at C3 whip loose, and the only safe path is the breath rhythm taught at C2. The scout (11) is trapped on the lip of C4. Each round in the open storm costs breath; the folk in the hex pavilion (C1) pull the tethers tight and wait it out.

#### `34_event_dune_chase` - Rustcarts on the Dune Road

Generator **encounter** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Encounter Style:** Combat
- **Location:** The open dunes between Akkoro's Oasis and Battledream
- **Target Challenge Level:** 6
- **Setting:** Death Rally chase: seven zones, a sandstorm wall closing behind
- **Objectives:** Get the caravan wagon through the dune pass or destroy the Rustcart war-rig
- **Time of Day:** Midday
- **Weather Conditions:** Rising wind
- **Npc Involvement:** Caravan master (02), Rustcart Clans (19)
- **Lore and Background:** The Rustcarts treat every ambush as a Death Rally

> **Custom note:** A Death-Rally-style chase on the open dunes: the party's vehicle (or a borrowed Dieselrat) against two Rustcart war-rigs. Use the zone rules (seven zones), pilot and gunner actions, and a sandstorm wall closing behind. The caravan master (02) pays in fuel and a share of the cargo.

### Dungeons (35-36)

#### `35_dungeon_battledream` - Battledream Below

Generator **dungeon** - Location `battledream` (Battledream)

- **Room Types:** Store hall, workshop, bunk room, lounge, machine pit
- **Hazards:** Pressure surges, catwalk drops, loose gantry arms
- **Enemies:** Battledream Crew (17), pit chief (05), Votam-Z guardian constructs (optional)
- **Mechanics:** Pressure valves, steam vents, gantry controls, the crater hatch
- **Type Theme:** Combustion bunker under a crater
- **Number of Rooms:** 5
- **Challenge Rating:** 7
- **Entrance:** The hatch in the east passage of the crater
- **Boss:** Votam-Z itself, or the pit chief at D4
- **Reward:** Votam-Z's core (38), fuel stock, vehicle parts, the Pit Garage (13)

> **Custom note:** Battledream Below: the hidden bunker inside the crater. The hatch in the east wall opens onto the store hall at D1, the bunk room at D3, the workshop at D2, the lounge at D4 and the Votam-Z pit in the center, where the machine hangs from two gantry arms over a glowing excavation. Keyed rooms D1-D4 and Votam-Z; source: Battledream - Inside map.

#### `36_dungeon_cavern_worm` - The Grave of the Cavern Worm

Generator **dungeon** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Room Types:** Entrance pavilion, sandfall chamber, junction, web chamber, pool chamber, shrine, crystal geode, vault cavern
- **Hazards:** Web cocoons, toxic vapour, collapsing sand, the vault seal trap (46)
- **Enemies:** Cavern Worm (55), web stalkers (56), Wormbound keepers
- **Mechanics:** Rope descent, breath tests, vault gear-gate, wind tunnel
- **Type Theme:** Underground burial cavern of a colossal worm
- **Number of Rooms:** 8
- **Challenge Rating:** 9
- **Entrance:** The blue-grey pavilion and sinkhole at B1
- **Boss:** The Cavern Worm (55) at B2
- **Reward:** The vault gate at B8 (41), the geode at B7 (40), the shrine at B6

> **Custom note:** The Grave of the Cavern Worm: entrance at B1 (pavilion and sinkhole), the silver sandfall chamber at B2 (marked W), the junction at B3, the web chamber at B4, the green pool at B5, the little shrine at B6, the crystal geode at B7 and the gear-gate vault at B8. Source: the three Grave of the Cavern Worm maps (Entrance, main, Subsurface).

### Treasures (37-68)

#### `37_treasure_buried_cistern` - The Buried Cistern of A5

Generator **treasure** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Type:** Buried cache in a sealed cistern
- **Number In Party:** 4
- **Estimated Value:** Moderate (about 500 gp)
- **Loot Rarity:** Uncommon
- **Environment:** Under the dashed square at A5

> **Custom note:** The Buried Cistern of A5: a sealed stone tank under the dashed square, left by the oasis's first diggers. Holds old silver water-jars, a brass pump-key, a dry scroll-case with well-maps of the region, and a small pouch of platinum coins. Opening it wakes the dust and draws the well crew's attention.

#### `38_treasure_votam_core` - Votam-Z's Heart

Generator **treasure** - Location `battledream` (Battledream)

- **Type:** Machine core and gear cache
- **Number In Party:** 5
- **Estimated Value:** High (about 1,500 gp)
- **Loot Rarity:** Rare
- **Environment:** The Votam-Z pit and workshop at D2

> **Custom note:** Votam-Z's Heart: a glowing pressure core the size of a helmet, still warm, on a wall rack in the workshop at D2 beside the green crystal lamp. Worth a fortune to any combustion engineer, or to the Rustcarts, who would come in force to take it.

#### `39_treasure_tempest_purse` - The Tempest Cup

Generator **treasure** - Location `festival` (Festival)

- **Type:** Prize purse and trophy
- **Number In Party:** 4
- **Estimated Value:** High (about 1,000 gp)
- **Loot Rarity:** Rare
- **Environment:** Promoter's stage above the east hatch

> **Custom note:** The Tempest Cup: the winner's purse of the Festival, a locked strongbox of coins and promissory notes kept under the promoter's stage above the hatch, with a silver trophy shaped like a wheel. The promoter has shorted the purse; the notes are signed by people who would rather not pay.

#### `40_treasure_geode_hoard` - The Crystal Geode Hoard

Generator **treasure** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Type:** Crystal geode hoard
- **Number In Party:** 5
- **Estimated Value:** High (about 1,200 gp)
- **Loot Rarity:** Rare
- **Environment:** Crystal cave at B7

> **Custom note:** The Crystal Geode Hoard: the huge blue-purple growths in B7 are raw focus crystal. Harvesting one big bulb gives a cluster worth a small fortune; touching the large blue bulbs releases a burst of spores (Fortitude save or sickened). The Sandwalkers buy the smaller shards in trade.

#### `41_treasure_vault_hatch` - The Gear-Gate Vault

Generator **treasure** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Type:** Sealed vault behind a gear-gate
- **Number In Party:** 6
- **Estimated Value:** Very high (3,000+ gp)
- **Loot Rarity:** Very rare
- **Environment:** Deep cavern B8 below the Grave

> **Custom note:** The Gear-Gate Vault: a round iron hatch with radial spokes set into the floor of B8. Behind it: the worm's first hoard of old coin, a sealed reliquary, and a working combustion blueprint older than Votam-Z. The gate is sealed with a pressure trap (46).

#### `42_treasure_breath_relic` - The Relic of Perfect Breath

Generator **treasure** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Type:** Sacred relic
- **Number In Party:** 4
- **Estimated Value:** Priceless to the order (about 750 gp as an item)
- **Loot Rarity:** Rare
- **Environment:** Hex pavilion at C1, inside the cobble ring at C2

> **Custom note:** The Relic of Perfect Breath: a palm-sized brass lung or whistle kept in the hex pavilion at C1, said to hold one perfect breath. One use lets a creature survive a sandstorm, a toxic cloud, or drowning for an hour. The Sandwalkers will not sell it, but may lend it to someone who passes the trial.

### Traps (43-70)

#### `43_trap_battledream_pit` - The Catwalk Pressure Lock

Generator **trap** - Location `battledream` (Battledream)

- **Trap Type:** Mechanical pressure lock
- **Trigger Mechanism:** Weight on the catwalk plates beside the Votam-Z pit
- **Effect Type:** Steam blast and swinging gantry arm
- **Damage Type:** Fire and bludgeoning
- **Severity:** Moderate
- **Countermeasure:** Close the pressure valve at the D1 stairs (Crafting or Thievery)
- **Integration With Environment:** Built into the teal glass loop walkway around the Votam-Z pit
- **Location:** Battledream inside: D1 catwalk and Votam-Z pit
- **Complexity:** Simple
- **Activation Delay:** 1 round
- **Audibility:** Loud hiss
- **Reset Mechanism:** Automatic after pressure drops
- **Visibility:** Clear once steam vents hiss

> **Custom note:** The Catwalk Pressure Lock: stepping onto the glass loop walkway around the Votam-Z pit without first closing the pressure valve triggers a steam blast from the floor vents and swings a gantry arm across the path. The engineer at D2 knows the bypass order.

#### `44_trap_web_chamber` - The Web-Choked Gallery

Generator **trap** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Trap Type:** Mechanical snare (web and cocoon)
- **Trigger Mechanism:** Touching the web strands across the B4 entrance
- **Effect Type:** Restrained in sticky webbing, alerts the stalkers
- **Damage Type:** None (restrained)
- **Severity:** Moderate
- **Countermeasure:** Burn or cut the strands; Acrobatics to slip through
- **Integration With Environment:** The chamber itself is webbed; the dark gap hides the stalkers
- **Location:** B4
- **Complexity:** Simple
- **Activation Delay:** Immediate
- **Audibility:** Soft
- **Reset Mechanism:** Webs regrow
- **Visibility:** Obvious

> **Custom note:** The Web-Choked Gallery: thick strands block the B4 chamber; touching them restrains a character and brings the web stalkers out of the dark gap. Fire clears a path but burns the cocoons and the captives inside.

#### `45_trap_green_pool` - Green Pool Vapours

Generator **trap** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Trap Type:** Environmental hazard (toxic pool)
- **Trigger Mechanism:** Breaking the surface or standing in the vapour of the green pool
- **Effect Type:** Poison gas and acidic splash
- **Damage Type:** Poison and acid
- **Severity:** Deadly
- **Countermeasure:** Hold breath, cloth mask, or move fast (Survival or Fortitude)
- **Integration With Environment:** The green pool fills half of B5; violet crystals grow at its edge
- **Location:** B5
- **Complexity:** Simple
- **Activation Delay:** 1 round
- **Audibility:** Faint fizz
- **Reset Mechanism:** Constant
- **Visibility:** Obvious glow

> **Custom note:** Green Pool Vapours: the glowing green pool at B5 gives off fumes that burn the lungs after one round in the chamber. The violet crystals at the edge are the bait. Anything that breaks the pool crust takes acid damage and wakes what is under the surface.

#### `46_trap_gear_vault` - The Gear-Gate Seal

Generator **trap** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Trap Type:** Magical-mechanical seal
- **Trigger Mechanism:** Forcing or turning the gear-gate at B8 without the key
- **Effect Type:** Shock burst and sealing stones
- **Damage Type:** Lightning and bludgeoning
- **Severity:** Deadly
- **Countermeasure:** Use the keeper's key or disable the spokes (Thievery or Arcana)
- **Integration With Environment:** The round hatch with radial spokes in the floor of B8
- **Location:** B8
- **Complexity:** Complex
- **Activation Delay:** 1 round
- **Audibility:** Loud clang
- **Reset Mechanism:** Resets after 1 minute
- **Visibility:** Subtle until touched

> **Custom note:** The Gear-Gate Seal: the round spoke-hatch in the floor of B8 is warded; forcing it sends a lightning shock through the spokes and drops sealing stones from the ceiling. The Wormbound keeper at B1 carries a key-shaped rod.

#### `47_trap_oasis_well` - The Collapsing Shaft

Generator **trap** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Trap Type:** Mechanical collapse trap
- **Trigger Mechanism:** Cutting the wrong rope or stepping on the loose ledge in the A4 pit
- **Effect Type:** Shaft collapse and falling stones
- **Damage Type:** Bludgeoning
- **Severity:** Moderate
- **Countermeasure:** Brace the shaft with timbers (Athletics or Crafting)
- **Integration With Environment:** Old diggings in the A4 pit
- **Location:** A4
- **Complexity:** Simple
- **Activation Delay:** Immediate
- **Audibility:** Loud rumble
- **Reset Mechanism:** Once (the shaft fills)
- **Visibility:** Subtle

> **Custom note:** The Collapsing Shaft: the old pit at A4 is propped with rotten timbers; the ledge under the well crew's ladder gives way on the wrong step and drops stones down the shaft. The foreman (03) knows which beams are safe.

### Quests (48-67)

#### `48_quest_water_debt` - The Water Debt

Generator **quest** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Detail Level:** Med
- **Quest Type:** Investigation and diplomacy
- **Setting:** Akkoro's Oasis
- **Tone:** Gritty
- **Difficulty Level:** Low (level 3)
- **Quest Duration:** One session
- **Antagonist:** The water thief and the Rustcart buyer
- **Allied Npc:** Water-warden (01)
- **Reward Type:** Water rights and coin
- **Specific Challenge:** Find who cut the pump valve before the queue riots
- **Moral Dilemma:** Turn in the thirsty family who stole water, or hide them
- **Resolution:** The thief is caught; the warden chooses justice or mercy

> **Custom note:** The Water Debt: the pump on lake A1 was cut at dawn and a jar of sweet water is missing. The water-warden asks the party to find the thief before the queue riots. The trail leads to the well crew at A4, to a hungry family in the dunes, and to a Rustcart buyer offering coin for the oasis's pump key. A good first job in the region.

#### `49_quest_buried_square` - What Lies Under A5

Generator **quest** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Detail Level:** Med
- **Quest Type:** Delve and exploration
- **Setting:** Akkoro's Oasis, the dashed square at A5
- **Tone:** Mysterious
- **Difficulty Level:** Moderate (level 4)
- **Quest Duration:** One to two sessions
- **Antagonist:** Whatever sleeps under the old paving
- **Allied Npc:** Well foreman (03)
- **Reward Type:** The buried cistern (37)
- **Specific Challenge:** Dig out the sealed cistern before the water-warden stops the work
- **Moral Dilemma:** The cistern holds water the oasis needs, but opening it may drain A1
- **Resolution:** The cistern opens; the oasis gains water or loses it

> **Custom note:** What Lies Under A5: the well foreman's night blasting broke into an old paving grid under the dashed square; a worker has gone missing and the pump level at A1 is dropping. The party must dig out the buried cistern (37) and deal with whatever is sleeping in the dark, while the water-warden wants the digging stopped.

#### `50_quest_tempest_cup` - The Tempest Cup

Generator **quest** - Location `festival` (Festival)

- **Detail Level:** High
- **Quest Type:** Race and tournament
- **Setting:** Festival at the Battledream crater
- **Tone:** High-energy and dangerous
- **Difficulty Level:** Moderate (level 5-7)
- **Quest Duration:** Two to three sessions
- **Antagonist:** Champion racer (07), the Rustcarts, the promoter's debts
- **Allied Npc:** Pit chief (05)
- **Reward Type:** The Tempest Cup purse (39)
- **Specific Challenge:** Win or survive the Grand Race, the Death Rally and the Skull Hunt
- **Moral Dilemma:** Throw the race for a payoff, or race to win
- **Resolution:** The Cup is awarded; the promoter's debt falls due

> **Custom note:** The Tempest Cup: the Festival's three Motorhog events, the single-pilot Grand Race (26), the team Death Rally (27) and the crater Skull Hunt (28). The party finds a vehicle, a crew and a sponsor, survives the champion's tricks, and discovers the purse is short. Winning buys the pit chief's respect and the Circuit's attention.

#### `51_quest_votam_z` - The Heart of Votam-Z

Generator **quest** - Location `battledream` (Battledream)

- **Detail Level:** High
- **Quest Type:** Heist and repair
- **Setting:** Battledream inside (D1-D4, Votam-Z)
- **Tone:** Tense and mechanical
- **Difficulty Level:** Moderate (level 6-7)
- **Quest Duration:** Two sessions
- **Antagonist:** Pit chief (05)
- **Allied Npc:** Votam-Z engineer (04)
- **Reward Type:** Votam-Z's core (38) or the machine's service
- **Specific Challenge:** Get past the crew and the catwalk trap to the Votam-Z pit
- **Moral Dilemma:** Steal the core and strand the crew, or repair the machine and owe the pit chief
- **Resolution:** Votam-Z runs, or is looted

> **Custom note:** The Heart of Votam-Z: the engineer at D2 needs a rare part (from the Rustcarts or the Grave vault) to stop the Votam-Z surges. The pit chief wants the machine under his control, the engineer wants to fix it, and the Circuit wants it quiet during the Festival. The party is caught between all three.

#### `52_quest_worm_grave` - Down the Worm's Throat

Generator **quest** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Detail Level:** High
- **Quest Type:** Delve and rescue
- **Setting:** Grave of the Cavern Worm (B1-B8)
- **Tone:** Dark and wondrous
- **Difficulty Level:** High (level 7-9)
- **Quest Duration:** Three sessions
- **Antagonist:** Cavern Worm (55) and the Wormbound
- **Allied Npc:** Lost delver (09)
- **Reward Type:** The vault (41) and the geode (40)
- **Specific Challenge:** Reach B8 through the web chamber, the green pool and the sandfall
- **Moral Dilemma:** Open the vault for the keeper, or for the party
- **Resolution:** The vault opens; the Worm wakes or sleeps

> **Custom note:** Down the Worm's Throat: the lost delver (09) has a half-map to the vault gate at B8, and the Wormbound keeper will open it for a price. The way runs through B2's silver sandfall, the web chamber at B4, the green pool at B5 and the crystal geode at B7. The Cavern Worm (55) guards the deep.

#### `53_quest_perfect_breath` - The Perfect Breath

Generator **quest** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Detail Level:** Med
- **Quest Type:** Trial and diplomacy
- **Setting:** Sandwalkers of Perfect Breath (C1-C4)
- **Tone:** Quiet and strange
- **Difficulty Level:** Moderate (level 4-5)
- **Quest Duration:** One to two sessions
- **Antagonist:** The elder's doubt and the approaching tempest
- **Allied Npc:** Breath scout (11)
- **Reward Type:** The breath teaching or the relic (42)
- **Specific Challenge:** Pass the Trial of Perfect Breath during a real tempest
- **Moral Dilemma:** Tell the order about the Circuit's plan, or keep silent
- **Resolution:** The order gives its blessing, or closes the canyon

> **Custom note:** The Perfect Breath: the Sandwalkers hold the secret of breathing through the tempest, and the elder will share it only with someone who passes the trial at C2 and C4. While the party sits the trial, a real Desert Tempest hits the canyon (33) and the scout needs help at C4. The order also wants to know what the Circuit is planning at Battledream.

### Story (54-54)

#### `54_story_desert_tempest` - DesertTempest

Generator **story** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Genre:** Desert fantasy with combustion technology
- **Theme:** Water, speed and survival
- **Tone:** Swashbuckling with a dangerous edge
- **Number of Sessions:** 8
- **Number of Players:** 4
- **Start Level:** 3
- **End Level:** 9
- **Quest Impact:** Who controls the water, the fuel and the races
- **Main Conflict:** Akkoro's Oasis, the Battledream pit and the Sandwalkers against the Tempest Circuit and the Rustcart Clans
- **Major Quest:** The Tempest Cup
- **Central Story:** A seasonal sandstorm is coming early; the oasis is drying, Votam-Z is surging, the Grave of the Cavern Worm is stirring, and the Festival races are the one thing everyone agrees on
- **Antagonist:** The Tempest Circuit and the Rustcart Clans, with the pit chief and the champion as faces
- **Allies:** Water-warden (01), Votam-Z engineer (04), the Sandwalkers
- **Subplots:** The water debt, the buried cistern at A5, the engineer's secret, the Wormbound's bargain
- **Specific Challenges:** Motorhog races, death rallies and demolition derby; the Grave delve; the breath trial
- **Moral Dilemmas:** Who gets the water, who gets Votam-Z's core, whether to open the vault at B8
- **Story Resolution:** The party decides who keeps the oasis's water and Votam-Z, and whether the Tempest races continue
- **Twists:** Votam-Z is older than Battledream; the champion is in debt to the Rustcarts; the keeper is a former Circuit driver; the relic at C1 is a key to the vault

> **Custom note:** DesertTempest: a desert region of oases, dune roads, a crater festival and combustion races. Akkoro's Oasis rations the only sweet water; the Battledream crater hides the Votam-Z machine and the pit that fuels the Tempest races; the Sandwalkers of Perfect Breath guard a hidden canyon; the Grave of the Cavern Worm holds a sleeping god and an old vault; the Rustcart Clans raid the dune roads. Every year the Festival and the Tempest Circuit's Motorhog races (Race, Death Rally, Demolition Derby) pull the whole desert to the crater on the eve of the storm. This seasonal story is the umbrella for the other entries.

### Monsters (55-72)

#### `55_monster_cavern_worm` - The Cavern Worm

Generator **monster** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Challenge Rating:** 11
- **Type:** Monstrosity
- **Size:** Gargantuan
- **Alignment:** Unaligned
- **Origin:** Born in the deep sand beneath the Grave
- **Legendary Actions:** Yes

> **Custom note:** The Cavern Worm: a colossal, pale segmented worm that sleeps beneath the silver sandfall at B2 and surfaces when the sand cools or the vault at B8 is disturbed. Its maw is a ring of grinding teeth; its passing collapses tunnels; it hunts by vibration and can swallow a wagon whole. It can be driven back for a season but not killed for good, and the Wormbound know why.

#### `56_monster_web_stalker` - Web Stalker

Generator **monster** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Challenge Rating:** 6
- **Type:** Aberration
- **Size:** Large
- **Alignment:** Unaligned
- **Origin:** Nest in the dark gap under B4
- **Legendary Actions:** No

> **Custom note:** Web Stalker: a pale, long-legged spider-thing that nests in the dark gap of B4 and strings webs across the chamber. It hears through its web, wraps prey in cocoons, and retreats from fire. The cocoons in B4 hold delvers, a mule-load of gear, and one thing that is still alive.

### NPCs (01-65)

#### `57_npc_grave_guide` - The Keeper's Lamplighter

Generator **npc** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Detail Level:** High
- **Challenge Rating:** 5
- **Race:** Human
- **Occupation:** Wormbound gate-guide and lamplighter
- **Alignment:** Lawful neutral
- **Legendary Actions:** No

> **Custom note:** The Wormbound gate-guide who keeps the lamps lit at the blue-grey pavilion at B1 and leads paying delvers down the sinkhole. Knows the safe rope lines through B2 and B3, the exact price of the keeper's key, and which tunnel mouths breathe the green mist of B5. Carries three lanterns, a coil of oiled rope and a bone-white tally stick; will not step into the web chamber at B4 for any coin.

#### `58_npc_sinkhole_scavenger` - The Sinkhole Scavenger

Generator **npc** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Detail Level:** High
- **Challenge Rating:** 4
- **Race:** Human
- **Occupation:** Sinkhole bone-scavenger and relic picker
- **Alignment:** Chaotic neutral
- **Legendary Actions:** No

> **Custom note:** A wiry bone-scavenger who works the rim of the collapsed sinkhole at B1 with a hook, a rope and a lantern on a pole. Picks bones, buckles and old coins out of the rubble and sells them to pilgrims and Sandwalker herbalists. Has heard the green pool at B5 breathe at night, saw a blue glow rise from the rift at B7, and is saving coin to hire guards for a proper descent.

### Shops (12-66)

#### `59_shop_pavilion_outfitters` - The Keeper's Pavilion

Generator **shop** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Type:** Delve outfitters and offering stall
- **Inventory Size:** Small
- **Price Range:** Moderate

> **Custom note:** The Keeper's Pavilion at B1: a dim stall under the blue-grey canvas run by the Wormbound, selling what a delver needs for the Grave of the Cavern Worm: oiled rope, hooded lanterns, lamp oil, breath cloths and silt masks, iron spikes, chalk, bone tally tokens, wax-sealed offerings for the shrine at B6, and hand-drawn tunnel maps of B1 to B5. Charms are blessed at the spiral in the sand; prices are fair, but the keeper asks every buyer what they seek and why.

### Monsters (55-72)

#### `60_monster_green_pool_lurker` - The Green Pool Lurker

Generator **monster** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Challenge Rating:** 8
- **Type:** Monstrosity
- **Size:** Huge
- **Alignment:** Unaligned
- **Origin:** Lives under the green pool at B5
- **Legendary Actions:** No

> **Custom note:** A huge, pale, eel-like lurker that lives under the green-glowing pool at B5, its hide slick with the same acid that gives the water its glow. It lies still beneath the crust until prey touches the pool or breaks the surface near the violet crystals, then strikes with a hooked jaw and sprays toxic vapour. Its body glows faintly green in the dark, and its bones are stained with violet crystal.

#### `61_monster_crystal_brood` - Crystal Brood

Generator **monster** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Challenge Rating:** 6
- **Type:** Aberration
- **Size:** Medium
- **Alignment:** Unaligned
- **Origin:** Nests in the glowing geode at B7
- **Legendary Actions:** No

> **Custom note:** The blue-purple bulbs in the glowing geode at B7 are egg sacs, and the Crystal Brood are their keepers: pale, many-legged, crystal-shelled creatures the size of dogs that cling to the cavern walls and blend with the geode. They wake when a bulb is touched or a bright light shines on the walls, swarm intruders with razor shards, and burst into stinging spores when killed.

### Traps (43-70)

#### `62_trap_b7_spore_bulbs` - Spore-Burst Bulbs

Generator **trap** - Location `cavern-worm` (Grave of the Cavern Worm)

- **Trap Type:** Environmental hazard (spore bulbs)
- **Trigger Mechanism:** Touching, cutting or striking a large blue bulb at B7
- **Effect Type:** Burst of choking spores
- **Damage Type:** Poison
- **Severity:** Moderate
- **Countermeasure:** Harvest the small shards instead; cloth mask or hold breath (Survival or Fortitude)
- **Integration With Environment:** The large blue bulbs grow on walls and floor throughout the geode at B7
- **Location:** B7
- **Complexity:** Simple
- **Activation Delay:** Immediate
- **Audibility:** Soft pop
- **Reset Mechanism:** Each bulb bursts once
- **Visibility:** Obvious

> **Custom note:** Spore-Burst Bulbs: the big blue bulbs in the geode at B7 look like the easiest prize in the room, and that is the trap. Touching, cutting or striking one bursts it into a cloud of stinging spores that fills a 10-foot space: Fortitude save or sickened, and the pop wakes the Crystal Brood. The small shards at the edges of the chamber are safe to harvest.

### Monsters (55-72)

#### `63_monster_dune_strider` - The Dune Strider

Generator **monster** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Challenge Rating:** 7
- **Type:** Beast
- **Size:** Huge
- **Alignment:** Unaligned
- **Origin:** Roams the open dunes between Akkoro's Oasis and Battledream
- **Legendary Actions:** Yes

> **Custom note:** A huge, long-legged sand-predator that hunts the dune road between Akkoro's Oasis and Battledream, matching the speed of a Motorhog and herding its prey toward the glass crusts. Its hide is the colour of noon sand; it runs on six thin legs, senses vibration through its feet, and dives under the dunes to surface ahead of a racing vehicle. Caravans pay the Rustcarts to know where it hunts this season.

### Traps (43-70)

#### `64_trap_dune_glass_crust` - The Glass Crust

Generator **trap** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Trap Type:** Environmental trap (hidden sinkhole)
- **Trigger Mechanism:** Weight on a patch of cracked glassy sand on the dune road
- **Effect Type:** Crust shatters into a sinkhole; vehicle or creature drops in
- **Damage Type:** Bludgeoning (fall)
- **Severity:** Moderate
- **Countermeasure:** Perception or Survival check to spot the faint shine; slow down or steer wide
- **Integration With Environment:** Old lightning-fused sand over a buried pocket, common on the dune road
- **Location:** Open dunes between A6 and the Battledream crater
- **Complexity:** Simple
- **Activation Delay:** Immediate
- **Audibility:** Loud crack
- **Reset Mechanism:** Once (the hole stays open)
- **Visibility:** Subtle

> **Custom note:** The Glass Crust: patches of the dune road are fused into thin, glassy sheets by old lightning, and the sand has hollowed out beneath them. A walking creature or a speeding Motorhog that crosses a patch must make a Perception or Survival check (Piloting in a race); on a failure the crust cracks and the sinkhole opens beneath them, dropping a vehicle into a 20-foot pit and handing the rival racers a zone's lead. Rustcart scouts mark safe lanes with bleached bones.

### NPCs (01-65)

#### `65_npc_rustcart_scout` - The Dune Runner

Generator **npc** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Detail Level:** High
- **Challenge Rating:** 3
- **Race:** Human
- **Occupation:** Rustcart Dune Runner and outrider
- **Alignment:** Chaotic evil
- **Legendary Actions:** No

> **Custom note:** A Rustcart Dune Runner: a fast outrider who rides ahead of the war-rigs on a stripped Junkel Dieselrat, finds caravans on the dune road, and marks false trails with bleached bones and twisted scrap. Knows every glass crust (64) between the Broken Axle waystation and the crater, and where the Dune Stalker (63) hunts this season. Will trade news for fuel or coin, and sells a safe lane past the crusts for a steep price.

### Shops (12-66)

#### `66_shop_waystation` - The Broken Axle Waystation

Generator **shop** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Type:** Fuel stop and waystation on the dune road
- **Inventory Size:** Small
- **Price Range:** Moderate

> **Custom note:** The Broken Axle: a fortified waystation midway between Akkoro's Oasis and Battledream crater, built from wrecked haulers around a diesel tank and a stone water cistern. Sells diesel by the flask, water, tyre patches, spare spark plugs, hot skewers, beds for the night, and a wheel of chalk maps of the dune road with the glass crusts marked. Neutral ground under a truce: Rustcarts, Circuit outriders and Sandwalker pilgrims drink at the same counter and leave their guns at the door. The keeper rings a bell when the Dune Stalker is seen.

### Quests (48-67)

#### `67_quest_lost_convoy` - The Lost Convoy

Generator **quest** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Detail Level:** High
- **Quest Type:** Investigation and rescue
- **Setting:** The dune road between the Broken Axle waystation and Battledream crater
- **Tone:** Tense, dusty, urgent
- **Difficulty Level:** Medium (levels 5–6; scale down for a small party)
- **Quest Duration:** One session
- **Antagonist:** Rustcart Dune Runners and the Dune Stalker (63)
- **Allied Npc:** The keeper of the Broken Axle waystation and Sable Venn (02)
- **Reward Type:** Cargo share, fuel voucher, the waystation keeper's favour
- **Specific Challenge:** The convoy's fuel drums were spilled on purpose; following the trail means reading sand, scrap and crust signs
- **Moral Dilemma:** Two of the drivers made a deal with the Rustcarts to lose the cargo and split the fee; the third driver is honest and still missing
- **Resolution:** Find the sunken caravan (68), free the drivers, and choose whether to expose the deal or honour the contract

> **Custom note:** The Lost Convoy: a water and fuel convoy left Akkoro's Oasis for the crater two days ago and never reached the Broken Axle waystation. The keeper asks the party to find it. Clues: a dropped water jar, a bent axle plate, and a trail that leads to a Glass Crust (64) that has already opened under the lead hauler. Below the crust lies the Sunken Caravan (68). A Rustcart Dune Runner (65) is waiting for the cargo too, and the Dune Stalker (63) follows the smell of diesel.

### Treasures (37-68)

#### `68_treasure_sunken_caravan` - The Sunken Caravan

Generator **treasure** - Location `region` (DesertTempest (open dunes and the Tempest))

- **Type:** Hoard
- **Number In Party:** 3–5
- **Estimated Value:** Around 500 gp
- **Loot Rarity:** Rare
- **Environment:** A 20-foot sinkhole under a broken glass crust on the dune road

> **Custom note:** The Sunken Caravan: the lead hauler and two cargo wagons lie in a 20-foot sinkhole under a collapsed glass crust (64). Half the cargo is spilled; the rest can be salvaged: sealed water jars, diesel drums, a strongbox with the convoy's pay (about 400 gp in mixed coin and a letter of credit on the Akkoro Water Exchange), a bill of lading the Rustcarts want back, a dead driver's sun-bleached map case with the safe lanes past the crusts marked, and a small brass sun-charm hidden in a water jar. The crust edge is still fragile: heavy work at the rim needs a check or a new slab breaks.

### Traps (43-70)

#### `69_trap_festival_stage_rig` - The Stage Rig

Generator **trap** - Location `festival` (Festival)

- **Trap Type:** Mechanical hazard (stage lighting gantry and hatch cover)
- **Trigger Mechanism:** Cutting a rope, pulling a banner, a missed shot, or a heavy blow on the stage floor
- **Effect Type:** The light rig drops; banners and ropes entangle; the hatch cover may slide open
- **Damage Type:** Bludgeoning
- **Severity:** Moderate
- **Countermeasure:** Perception or Investigation check to spot frayed rigging; DC 13 Dexterity save to dodge; the hatch seal holds unless the hatch bolts are cut
- **Integration With Environment:** The lit stage sits in the east passage of the Festival crater directly over the Votam-Z hatch
- **Location:** Festival — the lit stage over the east hatch
- **Complexity:** Simple
- **Activation Delay:** Immediate
- **Audibility:** Loud crash (heard across the crater bowl)
- **Reset Mechanism:** Once per stage set-up
- **Visibility:** Subtle

> **Custom note:** The Stage Rig: the spotlight booth is lashed to a scaffold over the hatch cover, with banner poles, ropes and lamp oil stacked around it. A fight on the stage, a missed shot, or careless handling brings the light rig down on the crowd's side: anyone under it makes a DC 13 Dexterity save or takes 2d6 bludgeoning damage and is restrained in cables for a round. The crash brings Circuit marshals (18) at once. If the hatch cover is forced open, the secret passage into Battledream's D1 is exposed, and the Circuit wants the witnesses kept quiet.

#### `70_trap_sandwalker_salt_crust` - The Salt-Flat Sinkholes

Generator **trap** - Location `sandwalkers` (Sandwalkers of Perfect Breath)

- **Trap Type:** Environmental hazard (salt-crust sinkhole)
- **Trigger Mechanism:** Step or run onto a thin patch of salt crust between C2 and C4
- **Effect Type:** The crust gives way; the creature drops into an old sinkhole
- **Damage Type:** Bludgeoning (fall)
- **Severity:** Dangerous
- **Countermeasure:** Perception or Survival check to spot the faint blue ring around the crust; mark the path with stones; DC 13 Athletics or Acrobatics check to catch yourself when the crust breaks
- **Integration With Environment:** Thin salt crust over old wind-eroded pockets on the canyon floor, hidden by storm dust
- **Location:** Sandwalkers — the salt flat between the cobble ring C2 and the cave C4
- **Complexity:** Simple
- **Activation Delay:** Immediate
- **Audibility:** Crack and thump
- **Reset Mechanism:** Once (the hole stays open)
- **Visibility:** Subtle

> **Custom note:** The Salt-Flat Sinkholes: the white flat looks solid but hides a dozen thin-crust pockets between the cobble ring at C2 and the trial cave at C4. A creature or a charging vehicle that crosses a thin patch makes the check on the listed DC; on a failure it drops 15 feet into a narrow hole, takes fall damage, is prone, and must be hauled out with a rope. In the storm of encounter 33 the holes open wider and the wind hides them. The Sandwalkers mark safe paths with small blue-grey stones that are easy to miss.

### Monsters (55-72)

#### `71_monster_akkoro_siphon_lurker` - The Siphon Lurker

Generator **monster** - Location `akkoro-oasis` (Akkoro's Oasis)

- **Challenge Rating:** 4
- **Type:** Monstrosity
- **Size:** Large
- **Alignment:** Unaligned
- **Origin:** Lives in the hidden drain below the dark pool at A2
- **Legendary Actions:** No

> **Custom note:** A pale, many-jointed thing with too many knees, a flat spade head and a hide slick with oil, living in the hidden drain below the dark pool at A2. It clogs the basin by night so the pool fills, then drops the siphon with a slap of its tail and drains the basin dry again. It smells of oil and iron, avoids the pump-house at A1, and is drawn to the smell of diesel spilled on the shore. The well crew at A4 heard its joints click through the pipes.

#### `72_monster_battledream_glow_shade` - Glowshade Creeper

Generator **monster** - Location `battledream` (Battledream)

- **Challenge Rating:** 6
- **Type:** Aberration
- **Size:** Large
- **Alignment:** Unaligned
- **Origin:** Nests among the green glow-fungi pads on the Battledream crater
- **Legendary Actions:** Yes

> **Custom note:** A sand-coloured, rubbery creeper that hides between the green glow-fungi pads and dead trees on the rim of the Battledream crater, wrapped in pale roots it drags under the sand like a net. On hot days it lies still; when Votam-Z surges, the fungi flare green and the creeper wakes and crawls down the bowl toward the hatch, drawn to the machine's warmth. It smells of wet mushrooms and ozone, and its roots can drag a person under the sand.
