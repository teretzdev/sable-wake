/**
 * The new level drafted from WorldSmith.
 *
 * It takes the live WorldSmith Session "Riverwatch Scrapring: Big-Top Key,
 * Small-Time Terror" (worldsmith/sessions/riverwatch-big-top-key.md) and the
 * live WorldSmith procgen Map of ten numbered rooms
 * (worldsmith/maps/riverwatch-scrapring-klown-keep-run.png). The scene text
 * sets the encounters; the map sets the room layout and the walk between them.
 *
 * Status is `draft-unapproved`: this is added as a new level beside the built
 * park. Nothing already built is moved, replaced or deleted.
 */

export const NEW_LEVEL = {
  format: "riverwatch-new-level/1",
  status: "draft-unapproved",
  name: "Riverwatch Scrapring: Big-Top Key, Small-Time Terror",
  tagline: "A neon-blacklight junkyard carnival where every laugh sounds like a threat.",
  source: {
    session: "worldsmith/sessions/riverwatch-big-top-key.md",
    mapImage: "worldsmith/maps/riverwatch-scrapring-klown-keep-run.png",
    mapNotes: "worldsmith/maps/README.md",
    mapTitle: "Untitled Map",
    mapGenerator: "https://www.worldsmith.io/generator/content/maps",
    sessionGenerator: "worldsmith.io Session generator",
    mapSettings: {
      layout: "Sprawling",
      roomSize: "Medium (5-9)",
      rooms: "Large (10)",
      chaos: "Loose",
      corridorIntensity: "Long",
      circularChance: "Many",
      roomNumbers: true,
    },
    note: "Both outputs were generated live on worldsmith.io with the JASONJAMES account and saved to My Creations. The session text is copied in full; the map is the PNG download.",
  },
  /** PNG pixel size, so room markers can sit on the real map. */
  image: { w: 1228, h: 1780 },
  /** The room the entry stairs open into. */
  entry: 1,
  /**
   * How each pair of rooms is joined. Both rooms are islands in a pit, so a
   * player cannot walk across: every link is a crossing of its own kind.
   * `kind`: plank (boards over the pit), spring (launch pads), slide
   * (funhouse tube), chute (ribbed service slide) or coaster (neon track).
   */
  crossings: [
    { id: "north-plank", from: 1, to: 2, kind: "plank", name: "Ticket Plank", note: "Boards over the pit from the north gate to the dark tents." },
    { id: "gate-bowl", from: 1, to: 3, kind: "plank", name: "Gate Walk", note: "Wide boards from the gate to the fighting bowl." },
    { id: "bowl-pits", from: 3, to: 6, kind: "plank", name: "Pit Walk", note: "Narrow boards with missing planks over the spiked pit." },
    { id: "tents-funhouse", from: 2, to: 4, kind: "slide", name: "Crooked Crawl Tube", note: "A striped funhouse tube up to the Crooked House." },
    { id: "funhouse-bigtop", from: 4, to: 8, kind: "slide", name: "Service Chute", note: "The crawlspace chute from the Crooked House to the Showground Big Top service platform." },
    { id: "tents-teacup", from: 2, to: 5, kind: "spring", name: "Teacup Spring Pads", note: "Spring pads launch across the pit to the Tilted Teacup Exchange." },
    { id: "bowl-gate", from: 3, to: 7, kind: "coaster", name: "Scrap Coaster", note: "A short neon coaster track over the pit to the Klownlock Gate." },
    { id: "gate-keep", from: 7, to: 10, kind: "spring", name: "Keep Spring Pads", note: "Spring pads up to the Klown Keep." },
    { id: "gate-exit", from: 7, to: 9, kind: "chute", name: "Exit Chute", note: "The Keep exit service chute, a ribbed slide back to the midway exit." },
  ],
  /**
   * The ten rooms of the WorldSmith map, in PNG pixels. `shape` is square or
   * circle; square rooms carry `w` and `h`, circle rooms carry `r`. `links`
   * are the rooms joined to this one by a corridor or a shared door.
   */
  rooms: [
    {
      id: 1,
      shape: "square",
      x: 437,
      y: 1088,
      w: 130,
      h: 140,
      scene: 1,
      title: "North Gate Into the Scrapring",
      role: "Entry · Scene 1",
      links: [2, 3],
      points: [
        "The entry stairs open into this room. Ticket booths flank the gate, the turnstile is a weapon rack, and a painted sign reads WELCOME, WORTHLESS WANDERERS. PLEASE REMAIN PANICKED.",
        "Blacklight arrows: DC 13 Investigation or Perception tells safe marks from marks that lure victims toward pits.",
        "Roaming scrap-mascots: 2-4 painted scavengers; they flee when bloodied.",
        "Faint ride music: DC 12 Wisdom save at the start of a turn in the gate area or the first check has disadvantage.",
        "Scrapring Lookout: AC 12, HP 11. Loot: Scrapring Entry Token.",
      ],
    },
    {
      id: 2,
      shape: "square",
      x: 438,
      y: 888,
      w: 140,
      h: 115,
      scene: 3,
      title: "The Three Dark Carnival Tents",
      role: "Midway · Scene 3",
      links: [1, 4, 5],
      points: [
        "Fortune tent (Fortuna Stitch), prize tent and repair tent. In any order they give clues about the key, the Gate riddle or the warden head's panic trigger.",
        "Fortuna Stitch: tiefling tent oracle, AC 12, HP 18. Rot-Cut Reading gives one useful clue for coin or a secret. Loot: Fortuna's Marked Card.",
      ],
    },
    {
      id: 3,
      shape: "square",
      x: 578,
      y: 1088,
      w: 145,
      h: 155,
      scene: 2,
      title: "The Scrapring Fighting Bowl",
      role: "Hub · Scene 2",
      links: [1, 6, 7],
      points: [
        "A 40 ft Grand Top over the fighting bowl. Slogan on the floor: HURT IS FUNNY FROM FAR AWAY.",
        "Arena floor hazards: each round a random 10 ft square is difficult terrain and another may act as caltrops.",
        "Crowd leverage: DC 14 Charisma (Performance or Intimidation) for advantage on the next check to influence the supervisor or a fight-goer.",
        "Grand Top rigs: DC 13 Dexterity (Sleight of Hand) or Strength (Athletics) drops a beam, blocks a path or gives half cover.",
        "Ring Exit Token: earn it from the ringmaster or champion to open the service gate toward the key.",
        "Scrapring Bruiser: AC 14, HP 32. Ringmaster Bolo Vane. Trap: Helter-Skelter Ring Drop. Loot: Arena Token (a reroll at the Big Top), Route Chalk.",
      ],
    },
    {
      id: 4,
      shape: "square",
      x: 478,
      y: 705,
      w: 118,
      h: 125,
      scene: 3,
      title: "The Crooked House",
      role: "Funhouse · Scene 3",
      links: [2, 8],
      points: [
        "Tilted floors, distorting mirrors and false doors.",
        "A hidden crawlspace leads to the Showground Big Top service platform. DC 14 Investigation or Perception finds it.",
      ],
    },
    {
      id: 5,
      shape: "square",
      x: 642,
      y: 898,
      w: 170,
      h: 135,
      scene: 3,
      title: "The Tilted Teacup Exchange",
      role: "Shop · Scene 3",
      links: [2],
      points: [
        "Mags 'Teeth' Volgrin sells a map fragment, a hint or a stolen route token. She favors favors over coin.",
        "Loot: Teacup Exchange Scrip x2 (buys a small favor or one cheap rumor).",
      ],
    },
    {
      id: 6,
      shape: "square",
      x: 785,
      y: 1098,
      w: 170,
      h: 135,
      scene: 3,
      title: "The Spiked Pits of the Smiling Floor",
      role: "Trap run · Scene 3",
      links: [3],
      points: [
        "Pits hidden under colorful tarps and painted smiley faces.",
        "Moving faster than half speed: DC 13 Dexterity save or fall in for 2d8 piercing damage and land prone.",
        "Midway Menace: AC 15, HP 22. Loot: Route Fragment (shows the crawlspace and pit warning marks).",
      ],
    },
    {
      id: 7,
      shape: "circle",
      x: 585,
      y: 1392,
      r: 100,
      scene: 4,
      title: "The Klownlock Gate",
      role: "Gate · Scene 4",
      links: [3, 9, 10],
      points: [
        "A welded iron mouth with hinged teeth where the lock should be. Lintel: LAUGH TO ENTER. CRY TO REMAIN.",
        "Riddle: the gate opens only for the one who carries the key home; answer 'The key' and hold the oversized key.",
        "Teeth trap: a wrong answer or a bad pick snaps the bite trap. The gate sulks shut for 1 minute and the noise may bring patrols.",
        "Waiting out the 1 minute risks a wandering patrol or a random Klown insult-squad.",
        "Klown Gate Biter: AC 16, HP 45. Klown Heraldo. Trap: Klownlock Teeth Trap. Puzzle: The Klownlock Riddle. Loot: Gate Scratch Sigil.",
      ],
    },
    {
      id: 8,
      shape: "circle",
      x: 520,
      y: 495,
      r: 108,
      scene: 3,
      title: "The Showground Big Top",
      role: "Key room · Scene 3",
      links: [4],
      points: [
        "The Big-Top Key lies on a crate under a spotlight: an 8 lb brass-and-ivory key, absurdly large, that fits the Klownlock Gate.",
        "Arena Token from the fighting bowl buys a single reroll on one performance-based check at the attendant here.",
        "The Crooked House crawlspace comes out on the service platform beside this room.",
      ],
    },
    {
      id: 9,
      shape: "circle",
      x: 880,
      y: 1392,
      r: 100,
      scene: 5,
      title: "Keep Exit: Service Chute",
      role: "Exit · Scene 5",
      links: [7],
      points: [
        "One of the three Keep exits from the session: a service chute back into the midway.",
        "Use the Keep Keyring (exit hatch, side scaffold gate, chained supply locker) once the klowns panic.",
        "The session also lists a trailer roof ladder and a rusted maintenance tunnel behind a curtain of painted teeth.",
      ],
    },
    {
      id: 10,
      shape: "square",
      x: 335,
      y: 1415,
      w: 168,
      h: 132,
      scene: 5,
      title: "The Klown Keep and the Lime Warden Head",
      role: "Climax · Scene 5",
      links: [7],
      points: [
        "Six Killer Klowns: AC 15, HP 52, 14-17 ft tall. They stay coordinated until the lime warden head cracks.",
        "Lime warden head: object, AC 12, HP 24. Each hit or the breaking hit makes each klown that can see or hear it roll a DC 13 Wisdom save (+1) or panic for 1 minute and run for the nearest exit.",
        "The session repeats the save at the start of each klown turn. The built park repeats it at the end of each 6 s turn.",
        "Ambient hazards: cut dangling lights, topple scaffold ladders, make loud noise.",
        "Scrapring Warden-Klown Trio. Puzzle: The Lime Warden Head Bond. Loot: Keep Keyring, Warden Core Shard, Klown Scrap Trophy.",
      ],
    },
  ],
  /**
   * The walk through the map, room by room. Branches off the route (4-8, 2-5,
   * 3-6, 7-10, 7-9) are walked out and back, as a tabletop party would.
   */
  route: [1, 3, 6, 3, 1, 2, 4, 8, 4, 2, 5, 2, 1, 3, 7, 10, 7, 9],
  scenes: [
    {
      id: 1,
      title: "North Gate Into the Scrapring",
      subtitle: "The carnival opens its mouth",
      rooms: [1],
      objective: "Get the party safely inside and establish the carnival's bizarre rules, threats, and shortcuts.",
      readAloud:
        "The north gate of Riverwatch Scrapring stands ahead in a wall of riveted sheet metal and welded rebar, its arch crowned with flickering neon tubing that spells words no sane foreman ever approved. Beyond it, blacklight paint blooms across piles of crushed auto parts, hanging masks, dangling bunting, and striped carnival tarps stretched over scrap frames. The air smells like ozone, fryer grease, rust, and sugar gone sour. Somewhere inside the yard, distant music thumps like a heartbeat with stage fright. A painted sign at the gate reads: WELCOME, WORTHLESS WANDERERS. PLEASE REMAIN PANICKED.",
      features: [
        {
          name: "North gate checkpoint",
          text: "Two splintered ticket-booths flank the opening. A rusted turnstile has been converted into a weapon rack. Entering openly may draw the attention of roaming Klown lookouts.",
        },
        {
          name: "Blacklight scrapscape",
          text: "Neon paint reveals hidden arrows, warning marks, and mocking graffiti. A DC 13 Intelligence (Investigation) or Wisdom (Perception) check notices that some markings indicate safe paths and others lure victims toward pits.",
        },
        {
          name: "Roaming scrap-mascots",
          text: "For a soft combat opener use 2-4 bandits, cultists, or guards as carnival scavengers in painted masks. They are not fanatics; they flee if bloodied or if the party shows obvious force.",
        },
        {
          name: "Faint ride music",
          text: "A creature that starts its turn within the gate area and can hear the music must succeed on a DC 12 Wisdom save or have disadvantage on its first ability check this scene.",
        },
      ],
      monsters: [{ name: "Scrapring Lookout", ac: 12, hp: 11 }],
      npcs: ["Mags 'Teeth' Volgrin"],
      traps: [],
      puzzles: [],
      loot: ["Scrapring Entry Token — a stamped tin token for minor favors, or proof of entry at the gate booths."],
    },
    {
      id: 2,
      title: "The Scrapring Fighting Bowl",
      subtitle: "Under the Grand Top, the crowd wants blood",
      rooms: [3],
      objective: "Survive or exploit the fighting bowl to gain access to the route toward the Showground Big Top and the key.",
      readAloud:
        "At the center of the Scrapring yawns a 40-foot Grand Top: a skeletal dome of welded girders, torn canvas, and hanging floodlamps that bathe the ring below in a bruised neon glow. The fighting bowl sits beneath it like an arena carved from old truck beds and circular fencing. Scrap benches rise around the edge. Rusted banners snap in the hot wind. Every surface is painted with grinning faces, all teeth and bad intentions. The crowd wants a spectacle, and the ring is already marked with chalked circles, hazard arrows, and one especially cheerful slogan: HURT IS FUNNY FROM FAR AWAY.",
      features: [
        {
          name: "Arena floor hazards",
          text: "Moving across the bowl during combat is risky. Each round, one random 10-foot square becomes difficult terrain from shifting scrap; another may expose a jagged metal ridge that counts as caltrops.",
        },
        {
          name: "Crowd leverage",
          text: "A PC can spend an action to taunt, perform, or bargain with the crowd. On a DC 14 Charisma (Performance or Intimidation) check, the party gains advantage on the next check made to influence the arena supervisor or fight-goer in this scene.",
        },
        {
          name: "The Grand Top rigs",
          text: "Roped pulleys and spotlight chains can be used creatively. A DC 13 Dexterity (Sleight of Hand) or Strength (Athletics) check can drop a hanging beam, block a path, or create half cover until the end of the next round.",
        },
        {
          name: "Ring exit token",
          text: "Winning, embarrassing the champion, or negotiating with the ringmaster earns a Ring Exit Token, which opens the service gate to the Cross-Park route.",
        },
      ],
      monsters: [{ name: "Scrapring Bruiser", ac: 14, hp: 32 }],
      npcs: ["Ringmaster Bolo Vane"],
      traps: ["Helter-Skelter Ring Drop"],
      puzzles: [],
      loot: [
        "Arena Token — traded to the Showground Big Top attendant for one reroll on a performance-based check.",
        "Route Chalk — neon chalk that marks one path as 'safe' for one hour, though that may or may not be true.",
      ],
    },
    {
      id: 3,
      title: "Crossing the Midway of Bad Ideas",
      subtitle: "Three tents, one shop, and enough traps to ruin a career",
      rooms: [2, 4, 5, 6, 8],
      objective: "Navigate the midway, gather clues, and obtain the big-top key or the information needed to claim it.",
      readAloud:
        "The central park of the Scrapring is a crooked midway lined with three dark carnival tents, the Crooked House funhouse, and the Tilted Teacup Exchange jammed between stacks of rusted ride parts. Everything leans. Everything creaks. Everything glows in terrible colors under blacklight paint that turns grime into decoration. Far overhead, the helter-skelter slide coils around the ring walkway like a worm made of sheet steel. At ground level, spiked pits yawn under torn carpets, and every few steps a sign offers a joke so bad it might be a warning.",
      features: [
        {
          name: "The three dark carnival tents",
          text: "Each tent offers a different method of progress: a fortune tent with lies, a prize tent with rigged games, and a repair tent with illegal shortcuts. In any order, the tents can provide clues about the key's location, the Gate riddle, or the Keep's panic trigger.",
        },
        {
          name: "Crooked House funhouse",
          text: "Tilted floors, distorting mirrors, false doors, and one hidden crawlspace that leads toward the Showground Big Top service platform. DC 14 Investigation or Perception finds the crawlspace.",
        },
        {
          name: "Tilted Teacup Exchange",
          text: "Mags 'Teeth' Volgrin can sell a map fragment, a hint, or a stolen route token. She favors favors over coin and likes to see customers sweat.",
        },
        {
          name: "Spiked pits",
          text: "The pits are disguised with colorful tarps and painted smiley faces. A creature moving faster than half speed in this area must succeed on a DC 13 Dexterity save or fall into a pit, taking 2d8 piercing damage and landing prone.",
        },
      ],
      monsters: [{ name: "Midway Menace", ac: 15, hp: 22 }],
      npcs: ["Fortuna Stitch", "Mags 'Teeth' Volgrin"],
      traps: ["Spiked Pit of the Smiling Floor"],
      puzzles: ["The Three Dark Tents", "Crooked House Crawlspace"],
      loot: [
        "Big-Top Key — an oversized brass-and-ivory key on a crate beneath a spotlight in the Showground Big Top. 8 lb, fits the Klownlock Gate.",
        "Route Fragment — a torn map section showing the Crooked House crawlspace and pit warnings.",
        "Fortuna's Marked Card — once, advantage on a single check to navigate the Scrapring.",
        "Teacup Exchange Scrip x2 — a small favor or one cheap rumor from Mags 'Teeth' Volgrin.",
      ],
    },
    {
      id: 4,
      title: "The Klownlock Gate",
      subtitle: "A riddle with teeth",
      rooms: [7],
      objective: "Solve the riddle, avoid the teeth trap, and open the gate to the Keep.",
      readAloud:
        "At the far side of the midway rises the Klownlock Gate, a slab of welded iron shaped like a smiling mouth with rows of hinged teeth where the lock should be. Its jaw is painted in fluorescent greens and blood-pinks, and the hinges twitch when anyone speaks too loudly. Behind the gate sits the shadowy bulk of the Klown Keep, a fortress of stacked trailers, scaffold towers, and patchwork walls. The mouth in the metal gate seems to listen for the wrong answer. On the lintel above it, in cracked luminous script, someone has painted: LAUGH TO ENTER. CRY TO REMAIN.",
      features: [
        {
          name: "The riddle mechanism",
          text: "The gate only opens for the one who carries the key home. The party must present the oversized key or answer correctly. The intended answer is 'The key.'",
        },
        {
          name: "Teeth trap",
          text: "A wrong answer or a bad pick triggers a snapping bite trap. The gate then sulks shut for 1 minute, becoming effectively sealed and making noise that may attract patrols.",
        },
        {
          name: "Echoed clues",
          text: "Scrapring graffiti, Mags's hints, and the display-on-a-crate clue all point to the key as the answer and physical object.",
        },
        {
          name: "Gate patience",
          text: "The gate can be waited out for 1 minute, but doing so risks a wandering patrol or a random Klown insult-squad arriving.",
        },
      ],
      monsters: [{ name: "Klown Gate Biter", ac: 16, hp: 45 }],
      npcs: ["Klown Heraldo"],
      traps: ["Klownlock Teeth Trap"],
      puzzles: ["The Klownlock Riddle"],
      loot: ["Gate Scratch Sigil — a glowing scratch-mark that can orient the party within the Keep."],
    },
    {
      id: 5,
      title: "Klown Keep and the Lime Warden Head",
      subtitle: "The grin breaks, the keep panics",
      rooms: [10, 9],
      objective: "Survive the Keep, destroy or disable the lime warden head, and escape before the Killer Klowns regroup.",
      readAloud:
        "The Klown Keep is a stacked ruin of trailers, scaffold ramps, speaker towers, and welded carnival teeth, all painted in layers of lime, magenta, and soot-black. Inside, the corridors smell like greasepaint, hot wiring, and sweat trapped in a costume forever. The six Killer Klowns stand watch among dangling spotlights and hanging banners: towering 14- to 17-foot monstrosities in patched oversized suits, each one wearing a different expression of murderous delight. At the heart of the Keep sits the lime warden head: a grotesque ceremonial idol or control-node, painted acid green and mounted on a steel pedestal. Its eyes glow like stage lamps. It is the thing that keeps the Klowns coordinated, and also the thing they fear when it starts to crack.",
      features: [
        {
          name: "Six towering Killer Klowns",
          text: "Treat as a coordinated elite group. They should feel oppressive by presence, but not all must be fought to the death if the warden head is broken. Use size and environment to make them seem ridiculous and lethal at once.",
        },
        {
          name: "Lime warden head",
          text: "Object with AC 12 and 24 hit points. Every time it takes damage, or when the final breaking hit reduces it to 0, each Killer Klown that can see or hear it must make a DC 13 Wisdom save. On a failure, the klown panics for 1 minute, uses its movement to run toward the nearest exit each turn, and repeats the save at the start of each of its turns. The save bonus is +1 for these klowns.",
        },
        {
          name: "Keep exits",
          text: "There should be multiple ways out: a service chute back into the midway, a trailer roof ladder, and a rusted maintenance tunnel hidden behind a curtain of painted teeth. Once panic starts, these exits become viable escape routes or pursuit hazards.",
        },
        {
          name: "Ambient hazards",
          text: "Dangling lights can be cut, scaffold ladders can be toppled, and loud sounds can provoke chaos. Creative play should make the final combat easier without trivializing it.",
        },
      ],
      monsters: [
        { name: "Killer Klown", ac: 15, hp: 52 },
        { name: "Lime Warden Head", ac: 12, hp: 24 },
      ],
      npcs: ["Scrapring Warden-Klown Trio"],
      traps: [],
      puzzles: ["The Lime Warden Head Bond"],
      loot: [
        "Keep Keyring — keys to an exit hatch, a side scaffold gate, and a chained supply locker.",
        "Warden Core Shard — a brittle lime-green shard prized by collectors and criminals.",
        "Klown Scrap Trophy — can be sold or used to bluff status in other underworld spaces.",
      ],
    },
  ],
  notes: [
    "The session repeats the Warden Morale save at the start of each klown turn. The built park repeats it at the end of each 6 s turn.",
    "The map has ten rooms; the session has five scenes. Scene 3 is spread over five rooms and Scene 5 over the Keep and its exit.",
    "The level is draft-unapproved. It is added beside the built park and changes nothing already built.",
  ],
};

/** One room of the new level, by room number. */
export function roomById(id) {
  const room = NEW_LEVEL.rooms.find((r) => r.id === id);
  if (!room) throw new Error(`no room ${id} in the new level`);
  return room;
}

/** The crossing that joins two rooms, in either order. */
export function crossingFor(a, b) {
  const found = NEW_LEVEL.crossings.find((c) => (c.from === a && c.to === b) || (c.from === b && c.to === a));
  if (!found) throw new Error(`no crossing between rooms ${a} and ${b}`);
  return found;
}

/** One scene of the new level, by scene number. */
export function sceneById(id) {
  const scene = NEW_LEVEL.scenes.find((s) => s.id === id);
  if (!scene) throw new Error(`no scene ${id} in the new level`);
  return scene;
}

/** The sign text for a room: its scene name and the scene objective. */
export function roomSign(id) {
  const room = roomById(id);
  const scene = sceneById(room.scene);
  return { room: room.id, scene: scene.id, title: scene.title, objective: scene.objective, colour: room.scene };
}

/** True when every step of a route joins two rooms of the map. */
export function routeIsLinked(route = NEW_LEVEL.route) {
  for (let i = 0; i < route.length - 1; i++) {
    const a = roomById(route[i]);
    const b = route[i + 1];
    if (!a.links.includes(b)) return false;
  }
  return true;
}

/** The new level as plain data for the level file and the HUD. */
export function newLevelSummary() {
  return {
    format: NEW_LEVEL.format,
    status: NEW_LEVEL.status,
    name: NEW_LEVEL.name,
    entry: NEW_LEVEL.entry,
    maps: { image: NEW_LEVEL.source.mapImage, w: NEW_LEVEL.image.w, h: NEW_LEVEL.image.h, settings: NEW_LEVEL.source.mapSettings },
    session: NEW_LEVEL.source.session,
    rooms: NEW_LEVEL.rooms.map((r) => ({
      id: r.id,
      shape: r.shape,
      scene: r.scene,
      title: r.title,
      links: r.links,
    })),
    scenes: NEW_LEVEL.scenes.map((s) => ({
      id: s.id,
      title: s.title,
      rooms: s.rooms,
      objective: s.objective,
    })),
    route: NEW_LEVEL.route,
    sources: { session: NEW_LEVEL.source.session, map: NEW_LEVEL.source.mapImage, mapNotes: NEW_LEVEL.source.mapNotes },
    notes: NEW_LEVEL.notes,
  };
}
