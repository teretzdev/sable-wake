// Viewer config for the Ring level (layout of record).
// Geometry comes from the WorldSmith generated map (item 54):
// worldsmith/mecha-depot/raw/54_procgenMap_ironhold-mecha-depot-ring-floorplan-worldsmith-generated.json
// Scale 5.0 m per map grid cell, origin at the hub centre (map cell 23,16).
export default {
  title: 'IRONHOLD MECHA DEPOT - RING LEVEL',
  subtitle: 'THE PIT / bay hall / belt / WorldSmith generated floorplan',
  glb: '/worldsmith/mecha-depot/3d-ring/ironhold-mecha-depot-ring.glb',
  data: '/worldsmith/mecha-depot/3d-ring/ring-collision.json',
  fog: [300, 620],
  shadow: { left: -150, right: 150, top: 130, bottom: -130, far: 520 },
  zoneLight: { mainRange: 95, fillRange: 70, fillYMax: 4.4, fillDrop: 0.4, fillOffsets: [[-12.5, -11.0, 70], [12.5, 11.0, 70]] },
  zoneLights: [
    { p: [0, 5.0, 0], c: 0xff9f1c, i: 380 },         // 1 THE PIT
    { p: [2.5, 5.0, -47.5], c: 0x2dd4bf, i: 380 },   // 2 BAY RING & BELT
    { p: [47.5, 5.0, 0], c: 0xf43f5e, i: 320 },      // 3 ARENA DOORS
    { p: [-40, 5.0, 2.5], c: 0x38bdf8, i: 280 },     // 4 GALLERY & MECH DISPLAY
    { p: [52.5, 5.0, -50], c: 0x34d399, i: 360 },    // 5 CONSTRUCTION WORK AREA
    { p: [-40, 5.0, -47.5], c: 0xfde047, i: 340 },   // 6 MAINTENANCE WORK AREA
    { p: [95, 5.0, 2.5], c: 0xc084fc, i: 340 },      // 7 STAGING HALL & CRANES
    { p: [-82.5, 5.0, 0], c: 0xa3e635, i: 320 },     // 8 PRACTICE LANE
    { p: [102.5, 5.0, -47.5], c: 0xfb7185, i: 300 }, // 9 ARMORY WORKSHOP & VAULT
    { p: [-82.5, 5.0, -47.5], c: 0xcbd5e1, i: 320 }, // 10 WAREHOUSE
  ],
  cams: {
    topdown: { label: 'Top-down', type: 'ortho', halfH: 78, pos: [10, 220, -20], up: [0, 0, -1], look: [10, 0, -20] },
    overview: { label: 'Overview', fov: 38, near: 0.5, far: 1500, pos: [135, 115, 150], look: [10, 0, -20] },
    overview2: { label: 'Overview 2', fov: 38, near: 0.5, far: 1500, pos: [-120, 110, 150], look: [10, 0, -20] },
    'eye-pit': { label: 'The Pit', fov: 72, near: 0.1, far: 400, pos: [0, 1.2, 16.5], look: [0, 1.8, -14] },
    'eye-ring': { label: 'Bay ring', fov: 72, near: 0.1, far: 400, pos: [-3.0, 3.0, -28.0], look: [2.5, 1.8, -50.0] },
    'eye-gallery': { label: 'Gallery', fov: 68, near: 0.1, far: 400, pos: [-32.0, 2.2, 7.0], look: [-52.0, 2.2, -1.0] },
    'eye-construction': { label: 'Construction', fov: 70, near: 0.1, far: 400, pos: [38.5, 2.4, -37.5], look: [61.0, 2.0, -58.0] },
    'eye-maintenance': { label: 'Maintenance', fov: 70, near: 0.1, far: 400, pos: [-35.5, 2.2, -30.0], look: [-42.0, 2.2, -62.0] },
    'eye-staging': { label: 'Staging & cranes', fov: 70, near: 0.1, far: 400, pos: [80.5, 2.2, 9.0], look: [105.0, 2.8, -9.0] },
    'eye-practice': { label: 'Practice lane', fov: 62, near: 0.1, far: 400, pos: [-62.5, 2.2, 2.5], look: [-101.0, 2.0, -1.0] },
    'eye-armory': { label: 'Armory', fov: 70, near: 0.1, far: 400, pos: [83.5, 2.2, -41.5], look: [118.0, 2.0, -50.0] },
    'eye-warehouse': { label: 'Warehouse', fov: 72, near: 0.1, far: 400, pos: [-78.0, 2.2, -29.5], look: [-89.0, 2.0, -66.0] },
  },
  // room labels with info-card data (from map item 54; area key in the root README.md)
  rooms: [
    { id: 'pit', num: 1, name: 'THE PIT', sub: 'Area 1', center: [0, 0], size: [40, 40], ceilingY: 6, labelY: 4.2, note: 'Hub room THE PIT; entrance stairs at the south side' },
    { id: 'ring', num: 2, name: 'BAY RING & BELT', sub: 'Area 2', center: [2.5, -47.5], radius: 22.5, ceilingY: 6, labelY: 4.2, note: 'Round bay hall: eight bays round the belt transport' },
    { id: 'arena', num: 3, name: 'ARENA DOORS', sub: 'Area 3', center: [47.5, 0], size: [45, 30], ceilingY: 6, labelY: 4.2, note: 'Red arena blast doors on the west and east walls' },
    { id: 'gallery', num: 4, name: 'GALLERY & MECH DISPLAY', sub: 'Area 4', center: [-40, 2.5], size: [30, 25], ceilingY: 6, labelY: 4.2, note: 'Mechs in glass display cases' },
    { id: 'construction', num: 5, name: 'CONSTRUCTION WORK AREA', sub: 'Area 5', center: [52.5, -50], size: [45, 40], ceilingY: 6, labelY: 4.2, note: 'Mechs on stands, parts, tool benches' },
    { id: 'maintenance', num: 6, name: 'MAINTENANCE WORK AREA', sub: 'Area 6', center: [-40, -47.5], size: [30, 45], ceilingY: 6, labelY: 4.2, note: 'Repairs, gear, crates' },
    { id: 'staging', num: 7, name: 'STAGING HALL & CRANES', sub: 'Area 7', center: [95, 2.5], size: [40, 35], ceilingY: 6, labelY: 4.2, note: 'Three cranes, staged frames' },
    { id: 'practice', num: 8, name: 'PRACTICE LANE', sub: 'Area 8', center: [-82.5, 0], size: [45, 30], ceilingY: 6, labelY: 4.2, note: 'Striped lanes and target dummies' },
    { id: 'armory', num: 9, name: 'ARMORY WORKSHOP & VAULT', sub: 'Area 9', center: [102.5, -47.5], size: [45, 25], ceilingY: 6, labelY: 4.2, note: 'Benches, loader arm, racks, vault cage' },
    { id: 'warehouse', num: 10, name: 'WAREHOUSE', sub: 'Area 10', center: [-82.5, -47.5], size: [35, 45], ceilingY: 6, labelY: 4.2, note: 'Stacked crates and shelves' },
  ],
  doors: [
    { id: 'door-1', name: 'Door 1 (The Pit / Bay ring)', short: 'DOOR 1', kind: 'door', from: 'THE PIT', to: 'BAY RING & BELT', center: [2.5, -22.5], width: 5, headerY: 5.3, fromCenter: [0, 0] },
    { id: 'door-2', name: 'Door 2 (The Pit / Arena doors)', short: 'DOOR 2', kind: 'door', from: 'THE PIT', to: 'ARENA DOORS', center: [22.5, 2.5], width: 5, headerY: 5.3, fromCenter: [0, 0] },
    { id: 'door-3', name: 'Door 3 (The Pit / Gallery)', short: 'DOOR 3', kind: 'door', from: 'THE PIT', to: 'GALLERY & MECH DISPLAY', center: [-22.5, 2.5], width: 5, headerY: 5.3, fromCenter: [0, 0] },
    { id: 'door-4', name: 'Door 4 (Arena doors / Staging)', short: 'DOOR 4', kind: 'door', from: 'ARENA DOORS', to: 'STAGING HALL & CRANES', center: [72.5, 2.5], width: 5, headerY: 5.3, fromCenter: [47.5, 0] },
    { id: 'door-5', name: 'Door 5 (Bay ring / Construction)', short: 'DOOR 5', kind: 'door', from: 'BAY RING & BELT', to: 'CONSTRUCTION WORK AREA', center: [27.5, -47.5], width: 5, headerY: 5.3, fromCenter: [2.5, -47.5] },
    { id: 'door-6', name: 'Door 6 (Bay ring / Maintenance)', short: 'DOOR 6', kind: 'door', from: 'BAY RING & BELT', to: 'MAINTENANCE WORK AREA', center: [-22.5, -47.5], width: 5, headerY: 5.3, fromCenter: [2.5, -47.5] },
    { id: 'door-7', name: 'Door 7 (Practice lane / Gallery)', short: 'DOOR 7', kind: 'door', from: 'PRACTICE LANE', to: 'GALLERY & MECH DISPLAY', center: [-57.5, 2.5], width: 5, headerY: 5.3, fromCenter: [-82.5, 0] },
    { id: 'door-8', name: 'Door 8 (Construction / Armory)', short: 'DOOR 8', kind: 'door', from: 'CONSTRUCTION WORK AREA', to: 'ARMORY WORKSHOP & VAULT', center: [77.5, -47.5], width: 5, headerY: 5.3, fromCenter: [52.5, -50] },
    { id: 'hall-1', name: 'Hall 1 (Practice lane / Warehouse)', short: 'HALL 1', kind: 'hall', from: 'PRACTICE LANE', to: 'WAREHOUSE', center: [-82.5, -20], width: 5, headerY: 5.3, fromCenter: [-82.5, 0] },
    { id: 'blast-west', name: 'West arena blast door', short: 'BLAST W', kind: 'blast door', from: 'ARENA DOORS', to: 'THE PIT', center: [25, 0], width: 4.6, headerY: 5.3, fromCenter: [47.5, 0], note: 'Red arena blast door' },
    { id: 'blast-east', name: 'East arena blast door', short: 'BLAST E', kind: 'blast door', from: 'ARENA DOORS', to: 'STAGING HALL & CRANES', center: [70, 0], width: 4.6, headerY: 5.3, fromCenter: [47.5, 0], note: 'Red arena blast door' },
  ],
  // mech display names in the order of ring-collision.json mechs
  mechNames: [
    'IRONHOLD CHAMPION', 'CHALLENGER FRAME', 'VANGUARD-7', 'BULWARK DEFENSE FRAME', 'IRONCLAD HEAVY ASSAULT',
    'SPECTER RECON SCOUT', 'VANGUARD-7 (GALLERY)', 'SPECTER RECON SCOUT (GALLERY)', 'BULWARK (GALLERY)',
    'IRONCLAD (GALLERY)', 'PROJECT CHIMERA', 'COLOSSUS FRAME', 'PHANTOM STEALTH UNIT', 'HAMMERMILL',
    'STRIPPED HULL', 'STAGED FRAME A (SAW FIEND)', 'STAGED FRAME B (FIRESTORM)', 'TRAINING FRAME',
  ],
  // walkable floor shapes for walk-through mode (rooms, doors, hall and stairs of map item 54)
  walkable: [
    { kind: 'rect', min: [-20, -20], max: [20, 20], floorY: 0 },               // room 1 THE PIT (hub)
    { kind: 'circle', center: [2.5, -47.5], radius: 22.5, floorY: 0 },         // room 2 bay ring (round)
    { kind: 'rect', min: [25, -15], max: [70, 15], floorY: 0 },                // room 3 arena doors
    { kind: 'rect', min: [-55, -10], max: [-25, 15], floorY: 0 },              // room 4 gallery
    { kind: 'rect', min: [30, -70], max: [75, -30], floorY: 0 },               // room 5 construction
    { kind: 'rect', min: [-55, -70], max: [-25, -25], floorY: 0 },             // room 6 maintenance
    { kind: 'rect', min: [75, -15], max: [115, 20], floorY: 0 },               // room 7 staging
    { kind: 'rect', min: [-105, -15], max: [-60, 15], floorY: 0 },             // room 8 practice lane
    { kind: 'rect', min: [80, -60], max: [125, -35], floorY: 0 },              // room 9 armory
    { kind: 'rect', min: [-100, -70], max: [-65, -25], floorY: 0 },            // room 10 warehouse
    { kind: 'rect', min: [0, -30], max: [5, -15], floorY: 0 },                 // door-1
    { kind: 'rect', min: [15, 0], max: [30, 5], floorY: 0 },                   // door-2
    { kind: 'rect', min: [-30, 0], max: [-15, 5], floorY: 0 },                 // door-3
    { kind: 'rect', min: [65, 0], max: [80, 5], floorY: 0 },                   // door-4
    { kind: 'rect', min: [20, -50], max: [35, -45], floorY: 0 },               // door-5
    { kind: 'rect', min: [-30, -50], max: [-15, -45], floorY: 0 },             // door-6
    { kind: 'rect', min: [-65, 0], max: [-50, 5], floorY: 0 },                 // door-7
    { kind: 'rect', min: [70, -50], max: [85, -45], floorY: 0 },               // door-8
    { kind: 'rect', min: [-85, -25], max: [-80, -15], floorY: 0 },             // hall-1
    { kind: 'rect', min: [-5, 20], max: [5, 22], floorY: -0.11 },              // entrance stairs: 5 steps down from THE PIT
    { kind: 'rect', min: [-5, 22], max: [5, 24], floorY: -0.22 },
    { kind: 'rect', min: [-5, 24], max: [5, 26], floorY: -0.33 },
    { kind: 'rect', min: [-5, 26], max: [5, 28], floorY: -0.44 },
    { kind: 'rect', min: [-5, 28], max: [5, 30], floorY: -0.55 },
  ],
  spawn: { x: 0, z: 12, yaw: 0 },
  walk: { eye: 1.7, radius: 0.38, speed: 4.0, runSpeed: 8.0 },
  defaultCam: 'overview',
};
