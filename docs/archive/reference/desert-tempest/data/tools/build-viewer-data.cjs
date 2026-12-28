// Rebuilds desert-tempest.json, the data file for VerdantAI/demo/desert-tempest.html
// (hero, locations + maps/keys, entry sections, Motorhog block, Race night block, sources).
// Usage: node tools/build-viewer-data.cjs
const fs = require('fs');
const path = require('path');
const base = path.join(__dirname, '..');
const plan = JSON.parse(fs.readFileSync(path.join(base, 'worldsmith-plan.json'), 'utf8'));
const maps = JSON.parse(fs.readFileSync(path.join(base, 'source', 'maps.json'), 'utf8'));
const index = JSON.parse(fs.readFileSync(path.join(base, 'raw', '_index.json'), 'utf8'));
const locName = Object.fromEntries(plan.locations.map((l) => [l.id, l.name]));

const HEADINGS = ['Description', 'Lore', 'Overview', 'Layout', 'Objectives', 'Objective', 'Details', 'Rooms', 'Basic Information', 'Owners', 'Standard Items', 'Services', 'Magic Items', 'Currency', 'Basic Items', 'Notable Items', 'Goals', 'Resources', 'Activities', 'Recruitment', 'Headquarters', 'Membership Requirements', 'Organization Structure', 'Prominent Figures', 'Set the Scene', 'Key Features', 'NPCs', 'Monsters', 'Loot', 'GM Overview', 'Features', 'Reactions', 'Actions', 'Skill Checks', 'Consequence', 'Consequences', 'Trigger', 'Effect', 'Countermeasures', 'Countermeasure', 'Detection', 'Disable', 'Reset', 'Special', 'Reward', 'Rewards', 'Twists', 'Resolution', 'Pitch', 'Premise', 'Synopsis', 'Stakes', 'Major Questions', 'Starting State', 'Related Quests', 'Secrets', 'Secret', 'Notes', 'Tactics', 'Aftermath', 'Encounter', 'Stat Block', 'Traits', 'Abilities', 'Item', 'Price', 'Bonus Items', 'Challenges'];

const SECTIONS = [
  ['people', 'npc', 'NPC'], ['shops', 'shop', 'Shop'], ['factions', 'group', 'Faction'], ['events', 'encounter', 'Event'],
  ['dungeons', 'dungeon', 'Dungeon'], ['treasures', 'treasure', 'Treasure'], ['traps', 'trap', 'Trap'], ['quests', 'quest', 'Quest'],
  ['story', 'story', 'Story'], ['bestiary', 'monster', 'Monster']
];

const rawOf = (file) => JSON.parse(fs.readFileSync(path.join(base, 'raw', file + '.json'), 'utf8'));
const sections = {};
for (const [key, gen, label] of SECTIONS) {
  sections[key] = plan.entries.filter((e) => e.generator === gen).map((e) => {
    const r = rawOf(e.file);
    const paras = r.text.split(/\n\s*\n/).map((s) => s.trim()).filter(Boolean);
    return {
      n: e.file.slice(0, 2), file: e.file, generator: gen, label, title: paras[0] || e.title,
      subtitle: paras[1] || '', body: paras.slice(2).join('\n\n'),
      location: e.location, locationName: locName[e.location], chars: r.text.length
    };
  });
}
const story = sections.story[0];
const total = Object.values(sections).flat().length;

const BLURBS = {
  'akkoro-oasis': 'The only sweet water for a hundred miles: a hub of water politics, caravans and well-diggers around lake A1.',
  'battledream': 'A crater with a hidden bunker below: store hall, workshop, bunks, lounge and the Votam-Z machine.',
  'festival': 'The Battledream crater in festival dress: stalls, banners, the lit stage over the hatch and the Motorhog race night.',
  'cavern-worm': 'Entrance pavilion, sandfall chamber, web chamber, green pool, crystal geode and the gear-gate vault.',
  'sandwalkers': 'A canyon order on a salt flat: hex pavilion, cobble ring, tents and a cave in the north wall.',
  'region': 'The open dunes and the Tempest: the dune road between Akkoro\'s Oasis and Battledream, with the waystation and the Rustcarts.'
};
const locations = plan.locations.map((l) => {
  const lm = maps.maps.filter((m) => m.location === l.id);
  return {
    id: l.id, name: l.name, role: l.role, status: l.status, blurb: BLURBS[l.id] || '',
    maps: lm.map((m) => ({
      file: m.file, title: m.title, px: m.px, cells: m.cells,
      url: '/data/DesertTempest/source/maps/' + encodeURIComponent(m.file),
      keys: m.keys
    })),
    keys: lm.flatMap((m) => m.keys.map((k) => ({ key: k.key, reads: k.reads, map: m.title })))
  };
});

const CREDIT = 'Motorhog Subsystem: Plogoroid Ancestry, Stellar Ballad, CHAOSANDMAGIC ©, written by Mario Erick Barrera, art by Veronica "@voryloop" Argüello. ORC License. Based on the Pathfinder 2e ruleset (Paizo Inc.).';

const data = {
  title: 'DesertTempest',
  eyebrow: 'WorldSmith-generated desert region · ' + total + ' generator runs · 20 Dec 2026',
  subtitle: story.subtitle || 'When the storm comes, the whole desert races to survive it',
  intro: [
    'A desert region of rationed water, roaring engines and old gods under the sand. Akkoro\'s Oasis rations the only sweet water for a hundred miles. The Battledream crater hides the Votam-Z machine and a combustion pit garage. The Festival fills that same crater with stalls, banners and the Tempest Circuit\'s Motorhog races. The Sandwalkers of Perfect Breath keep a hidden canyon, and the Grave of the Cavern Worm holds a sleeping god and a sealed vault.'
  ],
  draftNote: 'Draft world: the canvas comes from 8 labeled maps (128 px grid), and the 6 site ids are kept as draft — more locations may be added. Canon rulings on names and markers are confirmed (canon.md). Every entry below is untouched WorldSmith output.',
  facts: [
    { label: 'Locations', value: '5 sites + open dunes' },
    { label: 'WorldSmith entries', value: total + ' · 10 generators' },
    { label: 'Maps', value: '8 · 128 px grid' },
    { label: 'Level band', value: '3–9' },
    { label: 'Signature event', value: 'The Festival & Tempest Cup' }
  ],
  locations,
  headings: HEADINGS,
  sections,
  motorhog: {
    credit: CREDIT,
    modes: [
      { name: 'Race', text: 'Single-pilot vehicles, about 30 ft average speed. Racers earn Race Points equal to their speed each turn. A track has 5–6 events: racing rounds and obstacles.' },
      { name: 'Death Rally (Death Race)', text: 'Crews of 2+ per vehicle: a pilot and gunners. Seven zones on an elongated track, 5–10 rounds, mounted siege weapons firing across zones.' },
      { name: 'Demolition Arena (Derby)', text: 'Open arena, 100 x 100 ft on a grid. Victory modes: Total Demolition, Battle to the Death, Skull Hunt. Vehicles can be repaired during the fight.' }
    ],
    actions: ['Accelerate', 'Block', 'Overtake Rival', 'Ram', 'Brace for Impact', 'Use Bonus Item', 'Navigate Obstacle', 'Engage', 'Evade', 'Maintain Speed', 'Slam', 'Slow Down', 'Speed Up'],
    bonus: [['1–6', 'Speed Booster'], ['7–9', 'Caltrops'], ['10–12', 'Emergency Parachute'], ['13–15', 'Lateral Boxing Glove'], ['16–18', 'Wheel Spikes'], ['19', 'Guided Missile'], ['20', 'Arcane Orb']],
    obstacles: ['Mild Curve', 'Steep Curve', 'Falling Rocks', 'Growing Stakes', 'Stampede', 'Chasing Ghosts', 'Heavy Fog', 'Colossal Vigilant (3 stages)'],
    vehicles: [
      { name: 'Junkel Dieselrat', level: '3 rare', price: '150 gp', size: 'Large', crew: '1 pilot + 1 passenger', speed: '40 ft', stats: 'AC 15 · Fort +9 · Hard 5 · HP 60', note: 'Wheelie action; collision 3d8 (DC 20); diesel, 300 miles.' },
      { name: 'Junk Rocketbeettle', level: '5 rare', price: '450 gp', size: 'Huge', crew: '1 pilot + 3 passengers', speed: '30 ft', stats: 'AC 18 · Fort +12 · Hard 8 · HP 70', note: 'Slow Start; mounts: forward 1 medium, left and right 1 small; diesel, 500 miles.' },
      { name: 'Rampart Motored Lifter', level: 'rare', price: '450 gp', size: 'Huge', crew: '1 pilot + 2 passengers', speed: '35 ft', stats: 'AC 19 · Fort +13 · Hard 8 · HP 70', note: 'Slow Start; All-terrain; mounts: forward 1 medium, back 1 large; diesel, 500 miles.' }
    ],
    weapons: [
      { name: 'Spinning Pop-Shooter', item: '3 rare', price: '260 gp', aim: '1 (up to 180°)', load: '2 · DC 18', launch: '2: 60-ft line, 3d6 piercing, DC 5 misfire' },
      { name: 'Firespitter', item: '5 rare', price: '350 gp', aim: '1 (90°)', load: '2 · DC 22', launch: '2: 30-ft cone, 4d6 fire, DC 5 misfire' },
      { name: 'Whack-a-Man', item: '7 rare', price: '650 gp', aim: '2 (up to 90°)', load: '3 twice · DC 21', launch: '1: 5-ft burst in 15-ft reach, 3d12 bludgeoning' },
      { name: 'Zoom-Boom', item: '11 rare', price: '1,500 gp', aim: '—', load: '3 twice · DC 21', launch: '2: guided missile vehicle, 5d12 piercing + 5d12 fire (DC 23)' }
    ],
    vehiclesNote: 'Start Combustion Vehicle (2 actions): DC 5 flat check, DC 15 if broken. Fuel: diesel. Source: Motorhog Subsystem - Final v1.0.'
  },
  raceNight: {
    title: 'Race night: the Tempest Cup',
    intro: 'The three events of the Tempest Cup at the Festival of Spurs and Smoke: the Grand Race (Race mode), the Tempest Death Rally (Death Rally mode) and the Skull Run (Demolition Arena, Skull Hunt). Purse: 1,000 gp promised. Entry: 100 gp per crew. Full run sheet: race-night.md.',
    credit: CREDIT,
    steps: [
      ['Eve', '25 The Night Before the Tempest Run — wagers, rumours, the guarded hatch', '25'],
      ['Gate', '100 gp entry fee (or a sponsor\'s note); 6–8 crews; purse 1,000 gp promised', '50, 18'],
      ['Event 1', 'Grand Race — Crater Rim Gauntlet (Race mode, 6 track events)', '26'],
      ['Event 2', 'Tempest Death Rally — the Ashen Seven (Death Rally mode, 7 zones, 5–10 rounds)', '27'],
      ['Event 3', 'Skull Run — Skull Hunt in the Votam-Z crater (Demolition Arena, 100 x 100 ft)', '28'],
      ['Payout', 'Purse is short; the Circuit blames "costs"', '39, 50'],
      ['After', 'Votam-Z surges; the Cup winner earns Kessa Varn\'s respect and bunker access', '51, 35']
    ],
    events: [
      {
        name: 'Grand Race — the Crater Rim Gauntlet', mode: 'Race mode · single pilots · 6 track events · entry 26',
        text: 'Race Points at the end of each turn = vehicle speed; re-rank by total RP each round. A vehicle 5+ ft above average speed takes +1 to its piloting DC. Fail a piloting check by 5+ = spin out (no move next event until repaired; DC 13 Dex save or prone). Roll a bonus item (d20) at the end of each event.',
        table: {
          head: ['#', 'Track event', 'Terrain', 'Obstacle', 'Piloting DC'],
          rows: [
            ['1', 'Mild curve on the crater rim', 'cracked badlands', 'Mild Curve', '13'],
            ['2', 'Steep curve through the dune gap', 'loose sand', 'Steep Curve', '15'],
            ['3', 'Falling rocks', 'rock-strewn chute', 'Falling Rocks', '15'],
            ['4', 'Growing stakes', 'old stakes in the old road', 'Growing Stakes', '15'],
            ['5', 'Stampede of dust-lizards', 'open flat', 'Stampede', '15'],
            ['6', 'Heavy fog in the low pass', 'low foggy pass', 'Heavy Fog', '17']
          ]
        },
        rivals: 'Vexa Torchwhistle (07, Junkel Dieselrat), Saffy Korr, Vex Marrow, Hara Duneveil, the Rustcart wildcard (65); one extra crew per extra party member. Vexa scatters caltrops on event 4 (DC 14 Perception to spot; a miss costs −5 speed).'
      },
      {
        name: 'Tempest Death Rally — the Ashen Seven', mode: 'Death Rally mode · crews of 2+ · 7 zones · 5–10 rounds · entry 27',
        text: 'Every vehicle starts in zone 1; the top half of initiative (rounded up) starts one zone ahead. Pilot acts first, then gunners. Pilot actions: Engage (2), Evade (2), Maintain Speed (1), Slam (1), Slow Down (1), Speed Up (1). Uncontrolled vehicles slide back one zone and the crew is clumsy 2. Zone DC: same zone 15–25 ft +0 · 1 zone 25–55 ft +0 · 2 zones 60–115 ft +1 · 3 zones 120–235 ft +2 · 4 zones 240–485 ft +5 · 5 zones 490–1000 ft +10.',
        table: {
          head: ['Zone', 'Terrain (27)', 'Hazard on a failed pilot action'],
          rows: [
            ['1', 'Crumbling start straight (broken grandstands)', 'loose paving: swings wide, −10 ft speed'],
            ['2', 'Blistering steam vents', '2d6 fire to the vehicle (Fort save, DC 15)'],
            ['3', 'Swinging wreckage', '2d8 bludgeoning; DC 13 Acrobatics/Balance or clumsy 1'],
            ['4', 'Collapsed grandstand ramp', 'steep ramp: without Evade or Brace, slides back 1 zone'],
            ['5', 'Smoke wall', 'heavily obscured; gunners −2 to attacks beyond the same zone'],
            ['6', 'The caltrop gauntlet (Vexa\'s crew)', 'DC 14 Perception/Investigation to spot; hit = −10 ft speed'],
            ['7', 'Finish gate', 'reach it to win']
          ]
        },
        rivals: 'One rival crew per party vehicle: Vexa Torchwhistle + the Cinderback Jackals (Junk Rocketbeettle; Spinning Pop-Shooter, Firespitter), the Rustcart wildcard, a Circuit crew. Side mounts fire at the same zone, front mounts ahead, rear mounts behind; a hit forces the pilot\'s save (vehicle full damage, crew half).'
      },
      {
        name: 'Skull Run in the Votam-Z crater', mode: 'Demolition Arena · Skull Hunt · 100 x 100 ft bowl · entry 28',
        text: 'First crew to 3 points wins, or the most points after 6 rounds. The skull drops at initiative count 20 of round 1 from the hatch lip; moving into its space captures it. A crew scores 1 point at the start of its turn with the skull aboard and in control. Losing control, being knocked prone or losing the driver drops the skull. Hit a bearer and pass a DC 14 piloting check to steal it.',
        table: {
          head: ['Rule', 'How it works'],
          rows: [
            ['Floor', 'difficult terrain for vehicles moving faster than half speed unless the driver passes DC 13 piloting'],
            ['Pit hazards', 'paving holes, craters, the stage ramp: +10 ft to enter and a DC 13 piloting check or the hazard hits (2d6 damage, spin-out, or −10 ft speed)'],
            ['Repair', '2 actions + Crafting check: DC 13 restores minor damage; DC 17 fixes a vehicle below half HP or removes one major hazard'],
            ['Rivals (28)', 'Gutterfang Scraprunner (Junkel Dieselrat), Mirrorcoil Racer (Junk Rocketbeettle), Dustbarge Crusher (Rampart Motored Lifter); one extra crew per extra party member']
          ]
        },
        rivals: 'Loot: Votam-Z skull trophy, Pit Pass Chips ×4. The Votam-Z hatch sits at the centre of the bowl (the stage door at the Festival).'
      }
    ],
    crews: {
      head: ['Crew', 'Pilot', 'Vehicle', 'Weapons / tricks'],
      rows: [
        ['Party', '—', 'Junkel Dieselrat / Junk Rocketbeettle / Rampart Motored Lifter', 'as bought'],
        ['Vexa Torchwhistle', 'Vexa (07)', 'Junkel Dieselrat (stripped)', 'caltrops, feint collisions, smoke bombs'],
        ['Saffy Korr', 'Saffy Korr (26)', 'Junkel Dieselrat', 'steady driver; checkered token'],
        ['Vex Marrow', 'Vex Marrow (26)', 'patched dune-cart (Dieselrat stats)', 'reckless, fast starter'],
        ['Hara Duneveil', 'Hara Duneveil (26)', 'Junkel Dieselrat', 'knows the fog pass'],
        ['Cinderback Jackals', 'crew of 3 (27)', 'Junk Rocketbeettle', 'Spinning Pop-Shooter (front), Firespitter'],
        ['Rustcart wildcard', 'Dune Runner (65)', 'Junk Rocketbeettle (spiked)', 'ram spikes: +1 die on Slam'],
        ['Gutterfang Scraprunner', '—', 'Junkel Dieselrat', 'Skull Run only'],
        ['Mirrorcoil Racer', '—', 'Junk Rocketbeettle', 'Skull Run only'],
        ['Dustbarge Crusher', '—', 'Rampart Motored Lifter', 'Skull Run only; the heavy']
      ]
    },
    payout: [
      'Promised: 1,000 gp (18). On the day: the Purse Clerk pays 650 gp and blames "costs and damages" (50, 39).',
      'Press Nema Thrice-Counted (Insight or Persuasion DC 15) to learn the rest went to "the Ledger" — Talia Vey.',
      'Prizes: the Tempest Cup (silver wheel trophy, 39), plus event loot: pit banner, fuel canisters, checkered token (26); trophy spike, Blackfire Fuel ×2, Arena Favor Token ×3 (27); Votam-Z skull trophy, Pit Pass Chips ×4 (28).'
    ],
    fiveE: {
      head: ['Piece', '5e-style rule'],
      rows: [
        ['Piloting check', 'Dexterity check + proficiency if proficient with vehicles or tinker\'s tools. DC 13 simple, 15 difficult, 17 dangerous'],
        ['Vehicle', 'AC 15 / 18 / 19; HP 60 / 70 / 70; speed 40 / 30 / 35 ft; one move + one risky maneuver per round'],
        ['Spin-out', 'fail by 5+ → spin out, no move next event until repaired (action, DC 13 tinker\'s tools), DC 13 Dex save or prone'],
        ['Event 1', 'six piloting checks (table above); first = most passes, tie-break by margin'],
        ['Event 2', '7 steps, one check per round per vehicle (DC 13 + zone modifier 0/0/+1/+2/+2/+3/+4); gunners fire weapons (Pop-Shooter 3d6 line, Firespitter 4d6 cone, Whack-a-Man 3d12 reach, Zoom-Boom 5d12+5d12) at vehicle AC'],
        ['Event 3', '100 x 100 ft grid; 1 point when you start your turn with the skull; steal with a DC 14 check after a ram; first to 3 or most after 6 rounds'],
        ['Bonus items', 'roll d20 on the PDF table (Motorhog section above); one at a time, single use'],
        ['Fuel', 'diesel; 300 / 500 miles per tank; Blackfire canister +10 ft for one race']
      ]
    }
  },
  generators: index.map((g) => ({ file: g.file, generator: g.generator, title: g.title, chars: g.chars, capturedAt: g.capturedAt }))
};
fs.writeFileSync(path.join(base, 'desert-tempest.json'), JSON.stringify(data, null, 2) + '\n');
const counts = Object.fromEntries(Object.entries(sections).map(([k, v]) => [k, v.length]));
console.log('wrote desert-tempest.json', JSON.stringify(counts), 'total', total, '| generators', index.length, '| files', Object.values(sections).flat().length);
console.log('locations', locations.map((l) => l.id + ':' + l.maps.length + ' maps/' + l.keys.length + ' keys').join(', '));
const badSub = Object.values(sections).flat().filter((e) => !e.subtitle || e.subtitle.length > 220).map((e) => e.file);
console.log('entries without a clean subtitle:', badSub.length ? badSub.join(',') : 'none');
