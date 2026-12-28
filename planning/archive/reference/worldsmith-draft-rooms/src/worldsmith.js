/**
 * The level as WorldSmith parts.
 *
 * WorldSmith (worldsmith.io) is a tabletop generator site: world, encounter,
 * shop, monster, NPC, treasure, trap, puzzle and dungeon generators. This file
 * maps every built part of Riverwatch to one of those generators, with its
 * place on the pad, its size, the strange scale note, and the prompt to paste
 * into the generator. `worldsmith/parts.json` and `worldsmith/generators/*.md`
 * are written from this data; the copies are kept so nothing is lost if the
 * site changes.
 *
 * `status: "existing"` means the part is already in the park. `status:
 * "draft-unapproved"` means it is the new procedural expansion and must not
 * replace anything until the user approves it.
 */
import {
  RING,
  SECTIONS,
  SHOWGROUND,
  CARNIVAL,
  GRAND_TOP,
  BIG_RIDES,
  HELTER_ROUTE,
  COOL,
  SUMP_ALLEY,
  AVENUE,
  WARD,
  PITS,
  COASTERS,
  TEACUP,
  KLOWN_SPEC,
  GATE_PUZZLE,
} from "./plan.js";

const s = (id) => SECTIONS.find((x) => x.id === id);

/** What every generator copy starts from: the park as it looks now. */
export const BASELINE_TEMPLATE = {
  name: "Riverwatch Scrapring — baseline template",
  theme: "A crushed-car salvage yard turned neon blacklight carnival: Mad Max scrap, Insane Clown Posse paint, no copied film art.",
  graphics: [
    "files/riverwatch-junkyard-3d.webp",
    "files/riverwatch-dusk-3d.webp",
    "files/riverwatch-dusk-spook.webp",
    "files/riverwatch-junkyard-plan.webp",
  ],
  model: "files/riverwatch-junkyard.glb (one 24 s loop, meshopt + webp)",
  look: {
    day: "grit and rust under a low sun; baled cars, timber hoardings, striped canvas",
    dusk: "deep violet night, blacklight lamps, unlit UV paint and neon",
    palette: ["#ff2fb4", "#2ee6ff", "#a6ff3d", "#9b5bff", "#ffb066", "#50463a"],
  },
  scaleRule: "Weird on purpose: things are too big, too small or in the wrong place. A 40 m tent over a 12.8 m pit; a 12 m klown head over a 4 m gate.",
  numbers: "The plan in src/plan.js is the single source of truth for every position and size.",
  approvalRule: "Draft parts never move or replace a part that is already built until the user approves them.",
};

export const WORLDSMITH_PARTS = [
  // ------------------------------------------------------------ the ring
  {
    id: "scrapring",
    name: "The Scrapring",
    kind: "ring",
    generator: "content/encounter",
    anchor: { x: RING.x, z: RING.z },
    size: "pit 12.8 m across, 3.1 m deep; tiers to 28.4 m across; walkway at 18.2 m",
    oddScale: "A championship fighting pit under one 40 m tent, with only six ways in and four of them shut.",
    status: "existing",
    prompt:
      "An arena encounter set in a 12.8 m sand pit ringed by ten tiers of welded scrap benches under a 40 m carnival tent. The walkway round it is shut by hoardings and wrecked cars, so the only way round is the helter-skelter slide. Six territories watch from the rim. Give me three arena hazards, two crowd reactions and one prize worth cheating for.",
  },
  {
    id: "grand-top",
    name: "The Grand Top",
    kind: "big-top",
    generator: "content/world",
    anchor: { x: GRAND_TOP.x, z: GRAND_TOP.z },
    size: "eave radius 20.6 m, eave 19.6 m, peak 40 m, 8 masts, mirrored orb at 24.5 m",
    oddScale: "The tent roof is wider than the whole settlement and twice as tall as any other tent; the bowl it covers is tiny under it.",
    status: "existing",
    prompt:
      "Write the lore of the Grand Top: a single vortex-print tent 40 m tall and 41 m wide built over a small fighting pit in a junkyard. Its lining is blacklit neon spirals with an eye at the peak. A mirrored orb hangs on a cable over the sand, ringed by three turning neon hoops. The roof turns once every 24 seconds. Who raised it, what does the eye watch, and why does the tent turn?",
  },
  {
    id: "show-big-top",
    name: "Showground Big Top",
    kind: "big-top",
    generator: "content/encounter",
    anchor: { x: SHOWGROUND.bigTop.x, z: SHOWGROUND.bigTop.z },
    size: "radius 7 m, eave 4.2 m, peak 11 m; blacklight mural band, porch and ticket table",
    oddScale: "The small show tent holds the key to the Klown Keep inside it, on a crate, under a rotating 2.3 m key.",
    status: "existing",
    prompt:
      "An encounter inside a striped 7 m big top with a blacklight mural band and a mirror tunnel entering from one side. On a crate inside lies an oversized glowing key (2.3 m long) that opens the Klown Gate in the walled keep across the yard. Give me the scene, the trap on the crate, and what the key's teeth unlock besides the gate.",
  },
  {
    id: "sideshow",
    name: "Sideshow Tent",
    kind: "big-top",
    generator: "content/npc",
    anchor: { x: SHOWGROUND.sideshow.x, z: SHOWGROUND.sideshow.z },
    size: "radius 4 m, eave 3.1 m, peak 6.4 m",
    oddScale: "A normal small sideshow next to a 40 m neighbour: a doll's-house tent in the shadow of the Grand Top.",
    status: "existing",
    prompt:
      "Write the sideshow barker and two acts that perform in a 4 m striped sideshow tent standing beside a 40 m monstrosity of a tent. Salvage-punk carnies, blacklight face paint, darkly funny. Give each NPC a look, a secret and a price.",
  },
  {
    id: "mirror-tunnel",
    name: "Mirror Tunnel",
    kind: "attraction",
    generator: "content/dungeon",
    anchor: { x: 25.2, z: 16.55 },
    size: "two bent bays, 7.5 m run, 2.9 m wide, 2.5 m tall, mirror walls and neon rings",
    oddScale: "A mirror walk that bends the wrong way and is the only straight line the funhouse allows; a ride camera follows it into the big top.",
    status: "existing",
    prompt:
      "Design a short crooked mirror-tunnel dungeon: four bays of leaning mirrors, pink UV strips on the glass and cyan neon frames, ending inside a striped big top. It is also a ride path. Give me three mirror encounters, one riddle about reflections, and a treasure behind the glass.",
  },
  {
    id: "high-bridge",
    name: "The High Bridge",
    kind: "attraction",
    generator: "content/puzzle",
    anchor: { x: 7.25, z: -38.75 },
    size: "17.5 m span, deck 5.4 m up, 2 m wide, crooked kink, neon underside",
    oddScale: "A crooked plank bridge over the gate road that forces a kink in the middle, linking the Crooked House to the Camp.",
    status: "existing",
    prompt:
      "A puzzle set on a 17.5 m crooked plank bridge 5.4 m over a road in a junkyard carnival. One bay is loose, one rail is a UV trap, and something hangs under the kink. Give me a crossing puzzle with three clues painted on the boards and a consequence for the wrong step.",
  },
  // ------------------------------------------------------ carnival tents
  ...CARNIVAL.tents.map((t) => ({
    id: `carnival-${t.id}`,
    name: `Dark Carnival — ${t.id === "main" ? "Main Tent" : t.id === "klown" ? "Klown Tent" : "Blacklight Tent"}`,
    kind: "big-top",
    generator: t.id === "klown" ? "content/group" : t.id === "blacklight" ? "content/treasure" : "content/encounter",
    anchor: { x: t.x, z: t.z },
    size: `radius ${t.r} m, eave ${t.eave} m, peak ${t.peak} m; neon stripes on black, blacklight mural band`,
    oddScale: `A tent that runs on blacklight lamps: click its door and a warm lamp inside turns on or off; the ${t.id} tent is ${t.peak} m tall on ${t.r} m of ground.`,
    status: "existing",
    prompt: `Write material for the ${t.id} tent of a three-tent neon carnival in a junkyard: ${t.r} m across, peak ${t.peak} m, black canvas with neon stripes, UV murals at the foot, one warm lamp inside that switches on and off. Give me a scene, ${t.id === "klown" ? "a klown gang with names and weapons" : t.id === "blacklight" ? "three UV-painted treasures and a glow hazard" : "a show encounter with a crowd complication"}.`,
  })),
  {
    id: "klown-mouth",
    name: "The Klown Mouth",
    kind: "attraction",
    generator: "content/encounter",
    anchor: { x: CARNIVAL.mouth.x, z: CARNIVAL.mouth.z },
    size: "giant painted mouth gate with black throat, big teeth and neon rim",
    oddScale: "A doorway that is a mouth: the crowd walks between the teeth and down the throat.",
    status: "existing",
    prompt:
      "An encounter at a giant painted klown mouth built as a gateway into a junkyard carnival: black throat, painted lips, big teeth, neon rim. The crowd walks in. Give me what waits on the tongue, a social challenge at the teeth, and what happens if someone tells the truth inside.",
  },
  {
    id: "fake-fronts",
    name: "Fake Fronts",
    kind: "attraction",
    generator: "content/story",
    anchor: { x: -16, z: 25 },
    size: "three flat painted fronts on legs: 7–8 m wide, 8.5–9.5 m tall",
    oddScale: "Whole buildings that are only a wall: a 9 m high painted city with nothing behind it.",
    status: "existing",
    prompt:
      "Write a story hook about three fake building fronts, 8–9 m tall, painted with neon windows and a jagged skyline and held up by legs in a junkyard carnival. They are hollow. Who hides behind them and what do they charge to keep the illusion standing?",
  },
  // -------------------------------------------------------------- rides
  {
    id: "big-wheel",
    name: "Big Wheel",
    kind: "ride",
    generator: "content/encounter",
    anchor: { x: BIG_RIDES[0].x, z: BIG_RIDES[0].z },
    size: "6.2 m rim in two planes, scrap cars on every other spoke, 5 m ground footprint, neon rings",
    oddScale: "A scrap car big wheel only 6.2 m across yet taller than its booth, turning one full turn each 24 s and speeding up when clicked.",
    status: "existing",
    prompt:
      "An encounter on a scrap-car big wheel made of scaffold A-frames and crushed car gondolas. It turns slowly and can be goaded into a fast surge. Give me a ride mishap table (d6), what a passenger sees at the top, and a prize for surviving a full fast turn.",
  },
  {
    id: "helter-skelter",
    name: "Helter-Skelter and the Local Service",
    kind: "ride",
    generator: "content/quest",
    anchor: { x: BIG_RIDES[1].x, z: BIG_RIDES[1].z },
    size: "10 m mast, chute from 9.2 m down to 3.2 m, one full lap of the 18.2 m ring, four stops",
    oddScale: "A slide that is also the only road round the ring: one lap, four named stops, four shut barriers.",
    status: "existing",
    prompt:
      "A quest built round a helter-skelter slide that runs from a 10 m tower down to the ring walkway and a full lap of the bowl, calling at four stops (carnival, fair, funhouse, gate). The walkway is shut in four places by hoardings and wrecks. Give me a four-stop quest with a token at each stop, a rival rider and a toll at the last mat.",
  },
  {
    id: "wall-of-death",
    name: "Wall of Death",
    kind: "ride",
    generator: "content/encounter",
    anchor: { x: BIG_RIDES[2].x, z: BIG_RIDES[2].z },
    size: "24-panel drum, 7.4 m tall, 5.4 m ground footprint, two stunt bikes on the rim",
    oddScale: "A blacklit drum where two bikes circle the top rim, slow on the 24 s loop and fast when the drum is clicked.",
    status: "existing",
    prompt:
      "An encounter at a 24-panel neon wall-of-death drum: blacklit mural inside, a gate with a ramp, and two stunt bikes circling the top rim that speed up when the crowd shouts. Give me the riders, the stunt table (d6), and the penalty for touching the rim.",
  },
  {
    id: "thrill-yard",
    name: "The Thrill Yard",
    kind: "attraction",
    generator: "content/group",
    anchor: { x: s("fair").x, z: s("fair").z },
    size: "15 m x 13 m plot: rim-and-axle wheel, shooting gallery, dunk tank, strength test, cage pit",
    oddScale: "Five games in one small plot, each scaled like a fairground miniature next to the 40 m tent.",
    status: "existing",
    prompt:
      "Write the Thrill Yard of a junkyard carnival: a rim-and-axle wheel, a shooting gallery, a dunk tank, a strength test and a small cage pit sharing one 15 x 13 m plot. Give me the carnie crew, the odds for each game and one rigged game the players can expose.",
  },
  // ----------------------------------------------------- shops & plots
  {
    id: "exchange",
    name: "The Exchange",
    kind: "shop",
    generator: "content/shop",
    anchor: { x: s("shops").x, z: s("shops").z },
    size: "18 m x 8 m plot, five stalls: water and fuel, armoury, cookshop, parts trader, clinic",
    oddScale: "A full market in an 18 m frontage welded from scrap, with bottles and parts out of all scale.",
    status: "existing",
    prompt:
      "THE TILTED TEACUP EXCHANGE: an oversized salvage shop built inside a 30-foot cracked porcelain teacup that leans on its side in a walled junkyard carnival. It sells bottled blacklight paint, scrap-key blanks, klown masks, canned heat and pit spikes. Sizes are strange and wrong on purpose: cups the size of bathtubs, teaspoons used as door bars, a counter 12 feet high. Tone: Mad Max neon blacklight carnival, darkly funny.",
  },
  {
    id: "bookmakers",
    name: "Bookmaker's Row",
    kind: "shop",
    generator: "content/shop",
    anchor: { x: s("bookmakers").x, z: s("bookmakers").z },
    size: "26 m x 8 m plot: six payout windows, barred cage, chalk odds wall, queue rails",
    oddScale: "A betting hall built of six tiny windows under one long awning, where the odds board is taller than the stalls.",
    status: "existing",
    prompt:
      "A betting shop on Bookmaker's Row in a junkyard arena: six payout windows, a barred cage, a towering chalk odds wall and queue rails. Give me the odds on six fighters, three betting scams, a distinctive bookmaker NPC, and items a winner can buy with scrap-token winnings.",
  },
  {
    id: "crooked-house",
    name: "The Crooked House",
    kind: "attraction",
    generator: "content/dungeon",
    anchor: { x: s("funhouse").x, z: s("funhouse").z },
    size: "16 m x 9 m plot; leaning shack of tilted floors, mirrors, wonky tower and long slide; blacklight clowns",
    oddScale: "Every wall leans its own way; the UV klowns and cocoons are the only bright things under the black canopy.",
    status: "existing",
    prompt:
      "A funhouse dungeon that leans on purpose: tilted floors, mirrors, a wonky tower, one long slide, all painted black with neon checks and UV klown faces. Nine near-black klown figures with cyan eye pins stand in the shade. Give me four rooms, a mirror puzzle and a way out through the slide.",
  },
  {
    id: "camp",
    name: "The Camp",
    kind: "attraction",
    generator: "content/npc",
    anchor: { x: s("camp").x, z: s("camp").z },
    size: "10 m x 9 m plot: tarps, cook fires, water tower for fighters and crews",
    oddScale: "A whole crew camped on a 10 m patch under a water tower that is taller than the tents.",
    status: "existing",
    prompt:
      "Write the crew camp of a junkyard arena: tarps, cook fires and a water tower on a 10 x 9 m plot. Give me three crew NPCs (a cook, a fixer, a water guard), a rumour table and the price of clean water.",
  },
  {
    id: "sump",
    name: "The Sump",
    kind: "attraction",
    generator: "content/trap",
    anchor: { x: s("sump").x, z: s("sump").z },
    size: "9 m x 9 m plot at the end of the crooked alley; chained pump house",
    oddScale: "The alley to the Sump is long, crooked and narrow; the pump house is chained shut from the outside.",
    status: "existing",
    prompt:
      "A trap encounter at a chained pump house at the end of a crooked alley through a junkyard: bone UV boards with skulls mark the way. Give me the pump-house hazard, what the chains are for, and what is pumped under the arena.",
  },
  // ------------------------------------------------------- cartoon corner
  {
    id: "cool-world-wall",
    name: "The Cool World Wall",
    kind: "attraction",
    generator: "content/story",
    anchor: { x: COOL.wall.x, z: COOL.wall.z },
    size: "6.4 m x 5.2 m painted backlot front, 9 m checkerboard floor, three doodle cards",
    oddScale: "Flat cartoon ink in a 3D scrapyard: a city front with a heavy black outline and a 9 m checkerboard floor.",
    status: "existing",
    prompt:
      "Write a story encounter at a 6.4 m painted backlot flat in flat neon ink with a heavy black outline, standing at a junkyard gate. It reads COOL WORLD / DOODLES ONLY. A checkerboard floor and three doodle cards surround it. Give me the gatekeeper, the rules of the cartoon side, and what happens if a real person steps on the checkerboard.",
  },
  // ---------------------------------------------------- draft expansion
  {
    id: "teacup-shop",
    name: "The Tilted Teacup Exchange (shop)",
    kind: "shop",
    generator: "content/shop",
    anchor: { x: TEACUP.x, z: TEACUP.z },
    size: "30 ft (9.1 m) cracked porcelain teacup on its side on a chipped saucer, 12 ft (3.66 m) counter, chain-ladder, 4 ft teaspoon door bar",
    oddScale: "A 30-foot teacup shop west of the keep, with a counter taller than a house door, a teaspoon for a door bar and tiny wind-up klown heads in the aisles.",
    status: "draft-unapproved",
    prompt:
      "THE TILTED TEACUP EXCHANGE: an oversized salvage shop built inside a 30-foot cracked porcelain teacup that leans on its side in a walled junkyard carnival. It sells bottled blacklight paint, scrap-key blanks, klown masks, canned heat and pit spikes. Sizes are strange and wrong on purpose: cups the size of bathtubs, teaspoons used as door bars, a counter 12 feet high. Tone: Mad Max neon blacklight carnival, darkly funny.",
  },
  {
    id: "klown-keep",
    name: "The Klown Keep",
    kind: "ward",
    generator: "content/world",
    anchor: { x: WARD.x, z: WARD.z },
    size: "10 m x 11 m walled pen, hoarding 3.2 m tall, gate 4 m wide, giant klown head about 12 m tall",
    oddScale: "A 10 m pen guarded by a 12 m klown head over a 4 m gate, squeezed between the big carnival tent and the Sump.",
    status: "draft-unapproved",
    prompt:
      "Write the Klown Keep: a 10 x 11 m walled pen in the south-west of a junkyard carnival, hoarding walls 3.2 m tall, one locked north gate with a padlock, an open stage door on the east and an open back door on the south. A giant pink klown head crowns the gate and a lime warden head stands at the back. Give me the history of the keep, why it was locked, what the klowns keep inside, and three rumours about it.",
  },
  {
    id: "klown-gate",
    name: "The Klown Gate",
    kind: "door",
    generator: "content/puzzle",
    anchor: { x: WARD.gate.x, z: WARD.gate.z },
    size: `4.0 m x 4.4 m double leaf gate, padlock, blacklit klown faces on each leaf, riddle: "${GATE_PUZZLE.riddle}"`,
    oddScale: "The only locked door in the park: it opens only when its riddle is answered while carrying the 2.3 m key from under the big top; wrong answers and bad picks make the teeth trap snap.",
    status: "draft-unapproved",
    prompt:
      "A puzzle door: a 4 m double gate with neon trim, teeth along the inside and a blacklit klown face on each leaf, held by a big yellow padlock. It needs the oversized key from the crate under the Showground Big Top. Give me the lock's riddle, a way to pick it badly, and what the gate does when a key holder clicks it a second time.",
  },
  {
    id: "big-top-key",
    name: "The Big-Top Key",
    kind: "treasure",
    generator: "content/treasure",
    anchor: { x: WARD.key.x, z: WARD.key.z },
    size: "2.3 m key lying on a 1.5 m crate, rotating slowly, glow ring on the floor",
    oddScale: "A key too big to carry, on a crate inside a tent, for a padlock the size of a chest.",
    status: "draft-unapproved",
    prompt:
      "Describe an oversized treasure: a 2.3 m glowing yellow key on a crate inside a striped big top, rotating slowly over a UV glow ring. It opens the Klown Gate in the walled keep. Give me its origin, a quirk while carrying it, and an extra use for its three teeth.",
  },
  {
    id: "killer-klowns",
    name: "The Killer Klowns",
    kind: "monster",
    generator: "content/monster",
    anchor: { x: WARD.x, z: WARD.z },
    size: `${KLOWN_SPEC.count} gaunt figures, 14–17 ft tall (${KLOWN_SPEC.metres.min.toFixed(2)}–${KLOWN_SPEC.metres.max.toFixed(2)} m), pink/orange/cyan/lime hats, cleavers and mallets`,
    oddScale: "Six towering Junkyard Carnival Klowns, gaunt and 14–17 ft tall, swaying in place behind the keep walls; hit or break the lime warden head and each klown makes a DC 13 Wisdom save or panics for a minute, running for the nearest exit.",
    status: "draft-unapproved",
    prompt:
      "Create a monster family: six killer klowns guarding a walled pen in a junkyard carnival. Each is 4.4 to 5.3 m tall, with a bone-white UV face, hollow sockets, cyan eye pins, a pink/orange/cyan/lime hat, striped suit, and either a cleaver or a mallet. They sway and stomp in place. Give me a stat block for the Cleaver and the Mallet, a pack tactic, and a morale rule if their warden head is smashed.",
  },
  {
    id: "spiked-pits",
    name: "The Spiked Pits",
    kind: "trap",
    generator: "content/trap",
    anchor: { x: PITS[0].x, z: PITS[0].z },
    size: "five pits, radius 1.3–1.7 m, bone spikes, orange rim, SPIKED PIT warning boards",
    oddScale: "Five black holes ringed in UV orange close every gap round the keep except the doors and the gate.",
    status: "draft-unapproved",
    prompt:
      "Design five spiked pit traps that close the gaps around a walled klown keep: black holes with UV orange rims, bone spikes and warning boards. One pit fills the west corridor, one the east, one flanks the gate and two guard the back door. Give me the fall damage, a way to disarm one with scrap, and what lives in the pit.",
  },
  {
    id: "bone-rattler",
    name: "The Bone Rattler",
    kind: "coaster",
    generator: "content/encounter",
    anchor: { x: COASTERS[0].x, z: COASTERS[0].z },
    size: "figure-eight track, 21 m x 11 m plan, 13 m tall, two three-car trains, cyan and pink rails",
    oddScale: "A full roller coaster built on the grit outside the moat, smaller than a house yet taller than the yard wall, running two trains every 12 s.",
    status: "draft-unapproved",
    prompt:
      "An encounter on a compact figure-eight roller coaster outside the moat of a junkyard carnival: cyan and pink neon rails, 13 m tall, two skull-nosed trains, a blacklight billboard reading THE BONE RATTLER. Give me three things that go wrong on the ride, a station NPC, and a prize for riding both trains back to back.",
  },
  {
    id: "violet-comet",
    name: "The Violet Comet",
    kind: "coaster",
    generator: "content/encounter",
    anchor: { x: COASTERS[1].x, z: COASTERS[1].z },
    size: "figure-eight track, 21 m x 11 m plan, 15 m tall, two three-car trains, lime and violet rails",
    oddScale: "The taller of the two outer coasters, 15 m of neon track on bare grit with a billboard that says OUTSIDE THE WALL.",
    status: "draft-unapproved",
    prompt:
      "An encounter on a 15 m tall figure-eight coaster on the grit outside a junkyard wall: lime and violet rails, two trains with skull noses, a billboard reading THE VIOLET COMET / OUTSIDE THE WALL. Give me a night-only encounter, what the comet paint does under blacklight, and a treasure left under the station deck.",
  },
  // ------------------------------------------------- the park as a whole
  {
    id: "outer-wall",
    name: "The Scrapring Wall",
    kind: "world",
    generator: "content/world",
    anchor: { x: 0, z: 0 },
    size: "409 m of wall, five gates, moat 5 m wide, nine towers and two cranes",
    oddScale: "A whole walled salvage stronghold that hides a blacklight carnival inside it; the coasters stand outside the moat.",
    status: "existing",
    prompt:
      "Write the world overview of Riverwatch Scrapring: a 409 m circuit of crushed-car ramparts with five gates and a moat, hiding a settlement built round a fighting bowl under a 40 m tent, with six territories, a crooked midway and a blacklight carnival end. Give me the factions, the economy of scrap, and why the coasters run outside the wall.",
  },
  {
    id: "visitors",
    name: "The Park Crowd",
    kind: "npc",
    generator: "content/npc",
    anchor: { x: RING.x, z: RING.z },
    size: "12 walkers on the midway, 12 queue figures at the slide stops, 16 round the bowl",
    oddScale: "Tiny blacklight guests against 40 m tents and 5 m klowns.",
    status: "existing",
    prompt:
      "Create a crowd of carnival guests for a junkyard blacklight park: twelve walkers on the midway, twelve queuing at four helter-skelter stops and sixteen round the fighting bowl. Give me six named regulars, one rumour each, and a table of what they are carrying.",
  },
  {
    id: "night-fall",
    name: "Dusk and the Blacklight Lamps",
    kind: "world",
    generator: "content/world",
    anchor: { x: -7, z: -30 },
    size: "1.5 s fade; six violet lamps; moon, halo and 520 stars",
    oddScale: "Night falls in a second and a half, and only then does the paint wake up.",
    status: "existing",
    prompt:
      "Write the lore of nightfall in a junkyard carnival: every evening the sun dims to a violet moon over 1.5 seconds, six blacklight lamps come on over the midway, the Crooked House front, one tent, the gate arch and the alley, and the UV paint glows. Give me the ritual behind it, who controls the lamps, and one thing that only appears at dusk.",
  },
];

/** Whole pack as plain JSON for worldsmith/parts.json. */
export function worldsmithPack() {
  return {
    format: "riverwatch-worldsmith/1",
    site: "worldsmith.io",
    note: "WorldSmith custom generators are listed as COMING SOON and no public API was found; each part carries a generator recipe and a saved copy under worldsmith/generators/.",
    baseline: BASELINE_TEMPLATE,
    parts: WORLDSMITH_PARTS,
  };
}

/** The list of attractions for the HUD or a script. */
export function attractionList() {
  return WORLDSMITH_PARTS.map((p) => ({
    id: p.id,
    name: p.name,
    kind: p.kind,
    status: p.status,
    where: p.anchor,
    size: p.size,
    oddScale: p.oddScale,
  }));
}

export { SUMP_ALLEY, AVENUE, HELTER_ROUTE };
