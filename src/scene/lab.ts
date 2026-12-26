import * as THREE from 'three';
import type { Zone } from '../data/town';
import { DISTRICTS, GATES } from '../data/town';
import { GATE_POS, HINGE_FRONT, LANDMARK_POS } from '../data/world';
import { formatMMSS, gateStatus } from '../game/clock';
import {
  CAPERS,
  MAP_ORIGIN,
  ROOM_DOOR,
  THEATRE_ORIGIN,
  suspicionTitle,
  type CaperJobDef,
  type CaperStage,
} from '../data/lab';
import { makeGlowTexture } from './textures';
import { canvasTexture, makeLabelTexture } from './hinge';

const ZONE_LETTER: Record<Zone, string> = { modern: 'M', scifi: 'S', fantasy: 'F' };

const std = (color: string, opts: Partial<THREE.MeshStandardMaterialParameters> = {}): THREE.MeshStandardMaterial =>
  new THREE.MeshStandardMaterial({ color, roughness: 0.8, metalness: 0.08, ...opts });

// ----- Canvas boards (dynamic textures) -----

interface Board {
  mesh: THREE.Mesh;
  ctx: CanvasRenderingContext2D;
  tex: THREE.CanvasTexture;
}

function makeBoard(w: number, h: number, pw: number, ph: number): Board {
  const canvas = document.createElement('canvas');
  canvas.width = w;
  canvas.height = h;
  const ctx = canvas.getContext('2d')!;
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.anisotropy = 8;
  const mesh = new THREE.Mesh(
    new THREE.PlaneGeometry(pw, ph),
    new THREE.MeshStandardMaterial({ map: tex, emissiveMap: tex, emissive: '#ffffff', emissiveIntensity: 0.55, roughness: 0.8 }),
  );
  return { mesh, ctx, tex };
}

const SERIF = "Georgia, 'Times New Roman', serif";

function drawCaperBoard(ctx: CanvasRenderingContext2D, w: number, h: number, view: MapRoomView): void {
  const caper = CAPERS[view.caperIndex] ?? CAPERS[0];
  ctx.fillStyle = '#0d1b17';
  ctx.fillRect(0, 0, w, h);
  ctx.strokeStyle = '#9a7a3a';
  ctx.lineWidth = 10;
  ctx.strokeRect(12, 12, w - 24, h - 24);
  ctx.textAlign = 'center';
  ctx.fillStyle = '#f0c96a';
  ctx.font = `bold 50px ${SERIF}`;
  ctx.fillText(caper.title.toUpperCase(), w / 2, 76);
  ctx.font = `italic 25px ${SERIF}`;
  ctx.fillStyle = '#d8cfb8';
  ctx.fillText(caper.tagline, w / 2, 114);
  let status: string;
  let statusColor: string;
  if (view.stage === 'idle') {
    status = 'Not planned yet — stand at the town model and plan aloud.';
    statusColor = '#e8dcc0';
  } else if (view.stage === 'active') {
    status = 'IN PROGRESS — finish the three jobs in the town.';
    statusColor = '#ffd27a';
  } else {
    status = caper.doneLine;
    statusColor = '#9fdf80';
  }
  ctx.font = `bold 23px ${SERIF}`;
  ctx.fillStyle = statusColor;
  ctx.fillText(status, w / 2, 162);
  caper.jobs.forEach((job, i) => {
    const y = 226 + i * 68;
    const done = !!view.jobs[job.zone];
    ctx.strokeStyle = job.color;
    ctx.lineWidth = 4;
    ctx.strokeRect(56, y - 28, 32, 32);
    if (done) {
      ctx.fillStyle = job.color;
      ctx.fillRect(64, y - 20, 16, 16);
    }
    ctx.textAlign = 'left';
    ctx.font = `bold 27px ${SERIF}`;
    ctx.fillStyle = done ? '#9fdf80' : '#f4ead2';
    ctx.fillText(`${job.place} — ${job.action}`, 108, y);
    ctx.font = `22px ${SERIF}`;
    ctx.fillStyle = '#bfb49c';
    ctx.fillText(`${job.where}${job.applause ? ` · Applause +${job.applause}` : ''}`, 108, y + 28);
    ctx.textAlign = 'right';
    ctx.font = `bold 22px ${SERIF}`;
    ctx.fillStyle = done ? '#9fdf80' : '#8fa89c';
    ctx.fillText(done ? 'DONE' : 'OPEN', w - 44, y);
  });
  ctx.textAlign = 'center';
  ctx.font = `21px ${SERIF}`;
  ctx.fillStyle = '#e8dcc0';
  ctx.fillText(caper.rewardLine, w / 2, h - 24);
}

function drawGateBoard(ctx: CanvasRenderingContext2D, w: number, h: number, elapsed: number): void {
  ctx.fillStyle = '#0c191f';
  ctx.fillRect(0, 0, w, h);
  ctx.strokeStyle = '#3c6a72';
  ctx.lineWidth = 8;
  ctx.strokeRect(10, 10, w - 20, h - 20);
  ctx.textAlign = 'center';
  ctx.fillStyle = '#8fd8ff';
  ctx.font = `bold 42px ${SERIF}`;
  ctx.fillText('GATE CLOCKS', w / 2, 68);
  ctx.font = `20px ${SERIF}`;
  ctx.fillStyle = '#bfd0d4';
  ctx.fillText('Public breaches · game clock (MM:SS)', w / 2, 100);
  const timed = GATES.filter((g) => g.kind === 'timed');
  timed.forEach((g, i) => {
    const st = gateStatus(g, elapsed);
    const y = 162 + i * 86;
    ctx.textAlign = 'left';
    ctx.font = `bold 28px ${SERIF}`;
    ctx.fillStyle = '#f2ead6';
    ctx.fillText(`${g.id} ${g.name}`, 36, y);
    ctx.font = `20px ${SERIF}`;
    ctx.fillStyle = '#9fb6ba';
    ctx.fillText(
      `${ZONE_LETTER[g.link[0]]} ↔ ${ZONE_LETTER[g.link[1]]} · every ${g.period} min · open ${Math.round((g.window ?? 0) * 60)} s`,
      36,
      y + 28,
    );
    ctx.textAlign = 'right';
    ctx.font = `bold 25px ${SERIF}`;
    ctx.fillStyle = st.open ? '#9fdf80' : '#e8dcc0';
    ctx.fillText(st.open ? `OPEN ${formatMMSS(st.remaining)}` : `next ${formatMMSS(st.nextIn)}`, w - 36, y + 4);
  });
}

function drawCoverBoard(ctx: CanvasRenderingContext2D, w: number, h: number, suspicion: Record<Zone, number>): void {
  ctx.fillStyle = '#12101a';
  ctx.fillRect(0, 0, w, h);
  ctx.strokeStyle = '#6a4a7a';
  ctx.lineWidth = 8;
  ctx.strokeRect(10, 10, w - 20, h - 20);
  ctx.textAlign = 'center';
  ctx.fillStyle = '#e3b8f0';
  ctx.font = `bold 40px ${SERIF}`;
  ctx.fillText('THE THREE-FACED CHARITY', w / 2, 62);
  ctx.font = `italic 20px ${SERIF}`;
  ctx.fillStyle = '#c8bcd0';
  ctx.fillText('one charity, three layers, three bogeymen', w / 2, 92);
  const rows: Array<[string, string, string, string]> = [
    ['GRAYHAVEN · MODERN', 'Marrow House Free Clinic', 'Bogeyman: the Foundry Ghoul', '#4fb3e8'],
    ['NEON GRID · SCI-FI', 'Marrow Reclamation, Ward Nine', 'Bogeyman: the Null Choir', '#3fe6ff'],
    ['MARROWHOLD · FANTASY', 'Hospice of Saint Lazarus', 'Bogeyman: the Red Almoner', '#f0c96a'],
  ];
  rows.forEach(([layer, front, bogey, color], i) => {
    const y = 140 + i * 86;
    ctx.fillStyle = color;
    ctx.fillRect(34, y - 22, 8, 62);
    ctx.textAlign = 'left';
    ctx.font = `bold 24px ${SERIF}`;
    ctx.fillStyle = color;
    ctx.fillText(layer, 56, y);
    ctx.font = `23px ${SERIF}`;
    ctx.fillStyle = '#f2ead6';
    ctx.fillText(front, 56, y + 28);
    ctx.font = `italic 20px ${SERIF}`;
    ctx.fillStyle = '#c8bcd0';
    ctx.fillText(bogey, 56, y + 54);
  });
  const worst = Math.max(suspicion.modern, suspicion.scifi, suspicion.fantasy);
  ctx.textAlign = 'center';
  ctx.font = `bold 22px ${SERIF}`;
  ctx.fillStyle = worst <= 1 ? '#9fdf80' : worst >= 4 ? '#ff8a6a' : '#ffd27a';
  ctx.fillText(
    `Suspicion — M ${suspicion.modern} · S ${suspicion.scifi} · F ${suspicion.fantasy} / 6 (${suspicionTitle(worst)})`,
    w / 2,
    h - 26,
  );
}

// ----- Shared room pieces -----

function addDoorToHall(group: THREE.Group, glowTex: THREE.Texture): void {
  const door = new THREE.Group();
  door.position.set(ROOM_DOOR.lx, 0, ROOM_DOOR.lz);
  door.rotation.y = Math.PI;
  group.add(door);
  const add = (m: THREE.Mesh, parent: THREE.Object3D = door): THREE.Mesh => {
    m.receiveShadow = true;
    parent.add(m);
    return m;
  };
  const box = (w: number, h: number, d: number, mat: THREE.Material, x: number, y: number, z: number): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
    m.position.set(x, y, z);
    return add(m);
  };
  const frame = std('#5a4020', { roughness: 0.6, metalness: 0.35 });
  box(0.32, 3.3, 0.42, frame, -1.16, 1.65, 0.06);
  box(0.32, 3.3, 0.42, frame, 1.16, 1.65, 0.06);
  box(2.64, 0.34, 0.46, frame, 0, 3.46, 0.06);
  box(1.9, 3.12, 0.12, std('#4a3322', { roughness: 0.7 }), 0, 1.56, 0.08);
  box(0.08, 0.3, 0.07, std('#c9973f', { metalness: 0.75, roughness: 0.3 }), 0.76, 1.55, 0.16);
  const plateTex = makeLabelTexture([{ text: 'HALL', size: 64, color: '#f0c96a' }], 512, 160, '#1b110c', '#b48d45');
  const label = new THREE.Mesh(
    new THREE.PlaneGeometry(1.6, 0.5),
    new THREE.MeshStandardMaterial({ map: plateTex, emissiveMap: plateTex, emissive: '#ffffff', emissiveIntensity: 0.5, roughness: 0.7 }),
  );
  label.position.set(0, 3.98, 0.18);
  door.add(label);
  box(
    0.9,
    0.04,
    0.7,
    new THREE.MeshStandardMaterial({ color: '#f0c96a', emissive: '#f0c96a', emissiveIntensity: 1.4, roughness: 0.4 }),
    0,
    0.02,
    0.55,
  );
  const lamp = new THREE.PointLight('#ffd9a0', 7, 7.5, 2);
  lamp.position.set(0, 3.1, 1.0);
  door.add(lamp);
  const glow = new THREE.Sprite(
    new THREE.SpriteMaterial({ map: glowTex, color: '#ffd9a0', transparent: true, opacity: 0.35, blending: THREE.AdditiveBlending, depthWrite: false }),
  );
  glow.position.set(0, 3.9, 0.4);
  glow.scale.set(2.2, 1.4, 1);
  door.add(glow);
}

// ----- The Map Room: plot the next caper at the town model -----

export interface MapRoomView {
  caperIndex: number;
  stage: CaperStage;
  jobs: Record<Zone, boolean>;
  suspicion: Record<Zone, number>;
}

export interface MapRoom {
  group: THREE.Group;
  update(timeSec: number, dt: number, elapsed: number, view: MapRoomView): void;
}

export function buildMapRoom(): MapRoom {
  const group = new THREE.Group();
  group.position.set(MAP_ORIGIN.x, 0, MAP_ORIGIN.z);
  const glowTex = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)');
  const solid = (mesh: THREE.Mesh, parent: THREE.Object3D = group): THREE.Mesh => {
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    parent.add(mesh);
    return mesh;
  };
  const box = (w: number, h: number, d: number, mat: THREE.Material, x: number, y: number, z: number, parent: THREE.Object3D = group): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
    m.position.set(x, y, z);
    return solid(m, parent);
  };
  const cyl = (
    rt: number,
    rb: number,
    h: number,
    mat: THREE.Material,
    x: number,
    y: number,
    z: number,
    seg = 20,
    parent: THREE.Object3D = group,
  ): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.CylinderGeometry(rt, rb, h, seg), mat);
    m.position.set(x, y, z);
    return solid(m, parent);
  };

  const R = 8.64;
  const brass = std('#b48d45', { metalness: 0.75, roughness: 0.32 });

  // Lights.
  group.add(new THREE.HemisphereLight('#b8d4dc', '#1c1410', 0.45));
  const keyLight = new THREE.DirectionalLight('#ffe2bd', 0.8);
  keyLight.position.set(-4, 9, 6);
  keyLight.target.position.set(0, 0.9, 0);
  keyLight.castShadow = true;
  keyLight.shadow.mapSize.set(1024, 1024);
  keyLight.shadow.camera.left = -10;
  keyLight.shadow.camera.right = 10;
  keyLight.shadow.camera.top = 10;
  keyLight.shadow.camera.bottom = -10;
  keyLight.shadow.camera.near = 1;
  keyLight.shadow.camera.far = 26;
  keyLight.shadow.bias = -0.0005;
  keyLight.shadow.normalBias = 0.04;
  group.add(keyLight, keyLight.target);
  const lamp = new THREE.PointLight('#ffd9a6', 20, 18, 2);
  lamp.position.set(0, 4.3, 0.8);
  group.add(lamp);

  // Floor, carpet ring, walls, ceiling, oculus.
  const floor = new THREE.Mesh(new THREE.CircleGeometry(R, 44), std('#2c3a38', { roughness: 0.9 }));
  floor.rotation.x = -Math.PI / 2;
  floor.receiveShadow = true;
  group.add(floor);
  const rug = new THREE.Mesh(new THREE.RingGeometry(3.15, 4.5, 48), std('#5a221d', { roughness: 0.96 }));
  rug.rotation.x = -Math.PI / 2;
  rug.position.y = 0.012;
  rug.receiveShadow = true;
  group.add(rug);
  const walls = new THREE.Mesh(
    new THREE.CylinderGeometry(R, R, 5.2, 44, 1, true),
    new THREE.MeshStandardMaterial({ color: '#2e403d', roughness: 0.95, side: THREE.BackSide }),
  );
  walls.position.y = 2.6;
  group.add(walls);
  const wain = new THREE.Mesh(
    new THREE.CylinderGeometry(R - 0.05, R - 0.05, 1.5, 44, 1, true),
    new THREE.MeshStandardMaterial({ color: '#211813', roughness: 0.85, side: THREE.BackSide }),
  );
  wain.position.y = 0.75;
  group.add(wain);
  const rail = new THREE.Mesh(new THREE.TorusGeometry(R - 0.07, 0.05, 8, 52), brass);
  rail.rotation.x = Math.PI / 2;
  rail.position.y = 1.52;
  group.add(rail);
  const ceiling = new THREE.Mesh(new THREE.CircleGeometry(R, 44), std('#191310', { roughness: 0.96 }));
  ceiling.rotation.x = Math.PI / 2;
  ceiling.position.y = 5.2;
  group.add(ceiling);
  const oculusRing = new THREE.Mesh(new THREE.TorusGeometry(1.35, 0.08, 10, 36), brass);
  oculusRing.rotation.x = Math.PI / 2;
  oculusRing.position.y = 5.05;
  group.add(oculusRing);
  const oculus = new THREE.Mesh(new THREE.CircleGeometry(1.28, 32), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.25, 1.1, 0.82) }));
  oculus.rotation.x = Math.PI / 2;
  oculus.position.y = 5.08;
  group.add(oculus);

  // The town model on a turntable.
  cyl(0.95, 1.3, 0.86, std('#3a2a1e', { roughness: 0.8 }), 0, 0.43, 0, 24);
  cyl(2.7, 2.7, 0.16, std('#4a3322', { roughness: 0.7 }), 0, 0.94, 0, 44);
  const rim = new THREE.Mesh(new THREE.TorusGeometry(2.71, 0.05, 10, 56), brass);
  rim.rotation.x = Math.PI / 2;
  rim.position.y = 0.99;
  group.add(rim);
  const model = new THREE.Group();
  model.position.y = 1.05;
  group.add(model);
  const S = 0.02875; // world units -> model units
  const PX = 0.1 * S; // map px -> model units (10 map px = 1 world unit)
  const mx = (px: number): number => (px - 800) * PX;
  const mz = (py: number): number => (py - 560) * PX;
  const wx = (x: number): number => x * S;
  const wz = (z: number): number => z * S;
  cyl(2.32, 2.32, 0.05, std('#14262b', { roughness: 0.6 }), 0, 0.025, 0, 44, model);
  const waterMat = new THREE.MeshStandardMaterial({ color: '#1f6f86', emissive: '#1f6f86', emissiveIntensity: 0.45, roughness: 0.35 });
  const river = new THREE.Mesh(new THREE.BoxGeometry((1320 - 40) * PX, 0.03, (648 - 536) * PX), waterMat);
  river.position.set(mx(680), 0.062, mz(592));
  model.add(river);
  const bay = new THREE.Mesh(new THREE.BoxGeometry((1450 - 1316) * PX, 0.03, (1040 - 100) * PX), waterMat);
  bay.position.set(mx(1383), 0.062, mz(570));
  model.add(bay);
  const ring = new THREE.Mesh(new THREE.TorusGeometry(2.34, 0.03, 8, 48), brass);
  ring.rotation.x = Math.PI / 2;
  ring.position.y = 0.05;
  model.add(ring);
  const districtCols = ['#3f5d52', '#4a5f6b', '#5b4c62', '#3d5c50', '#4d5368', '#5e5648', '#37596a', '#6a5b3f'];
  DISTRICTS.forEach((d, i) => {
    const dw = d.rect.w * PX * 0.86;
    const dd = d.rect.h * PX * 0.86;
    const hh = 0.07 + (i % 3) * 0.025;
    const plate = box(
      dw,
      hh,
      dd,
      std(districtCols[i % districtCols.length], { roughness: 0.85 }),
      mx(d.rect.x + d.rect.w / 2),
      0.05 + hh / 2,
      mz(d.rect.y + d.rect.h / 2),
      model,
    );
    plate.castShadow = false;
  });
  const pegCols: Record<string, string> = {
    bridge: '#c9a25a',
    vault: '#4fb3e8',
    tower: '#ffd27a',
    glasshouse: '#7fe08a',
    market: '#e8b1a6',
    shop: '#f0c96a',
    docks: '#3fe6ff',
    harbor: '#ffd27a',
  };
  for (const [key, p] of Object.entries(LANDMARK_POS)) {
    const c = pegCols[key] ?? '#f0c96a';
    const peg = cyl(
      0.032,
      0.045,
      0.2,
      new THREE.MeshStandardMaterial({ color: c, emissive: c, emissiveIntensity: 0.9, roughness: 0.4 }),
      wx(p.x),
      0.24,
      wz(p.z),
      8,
      model,
    );
    peg.castShadow = false;
  }
  for (const g of GATES) {
    const c = g.kind === 'timed' ? '#ffd27a' : g.kind === 'keyed' ? '#8fd8ff' : g.kind === 'unstable' ? '#ff8a5a' : '#c8c8c8';
    const dot = new THREE.Mesh(
      new THREE.SphereGeometry(0.045, 10, 8),
      new THREE.MeshStandardMaterial({ color: c, emissive: c, emissiveIntensity: 1.6, roughness: 0.4 }),
    );
    dot.position.set(wx(GATE_POS[g.id].x), 0.2, wz(GATE_POS[g.id].z));
    model.add(dot);
  }
  // The Hinge marker: the red drop in a white ring.
  const hx = wx(HINGE_FRONT.x);
  const hz = wz(HINGE_FRONT.z);
  const hMark = new THREE.Mesh(
    new THREE.SphereGeometry(0.085, 12, 10),
    new THREE.MeshStandardMaterial({ color: '#a3261f', emissive: '#ff5a3a', emissiveIntensity: 1.8, roughness: 0.4 }),
  );
  hMark.position.set(hx, 0.3, hz);
  model.add(hMark);
  const hRing = new THREE.Mesh(
    new THREE.TorusGeometry(0.15, 0.022, 8, 20),
    std('#f2ecdc', { emissive: '#fff6de', emissiveIntensity: 0.7 }),
  );
  hRing.rotation.x = Math.PI / 2;
  hRing.position.set(hx, 0.22, hz);
  model.add(hRing);
  const hGlow = new THREE.Sprite(
    new THREE.SpriteMaterial({ map: glowTex, color: '#ff8a5a', transparent: true, opacity: 0.55, blending: THREE.AdditiveBlending, depthWrite: false }),
  );
  hGlow.position.set(hx, 0.36, hz);
  hGlow.scale.set(0.9, 0.9, 1);
  model.add(hGlow);

  // Wall boards: caper board (north), gate clocks (east), cover board (west).
  const frameMat = std('#2a1f16', { roughness: 0.75 });
  const capBoard = makeBoard(1000, 500, 5.0, 2.5);
  box(5.26, 2.76, 0.1, frameMat, 0, 2.95, -8.16);
  capBoard.mesh.position.set(0, 2.95, -8.1);
  group.add(capBoard.mesh);
  const gateBoard = makeBoard(580, 440, 2.75, 2.09);
  box(0.1, 2.34, 3.0, frameMat, 8.16, 2.9, -1.0);
  gateBoard.mesh.position.set(8.1, 2.9, -1.0);
  gateBoard.mesh.rotation.y = -Math.PI / 2;
  group.add(gateBoard.mesh);
  box(0.1, 2.3, 3.12, frameMat, -8.16, 2.9, -1.0);
  const coverBoard = makeBoard(640, 460, 2.85, 2.05);
  coverBoard.mesh.position.set(-8.1, 2.9, -1.0);
  coverBoard.mesh.rotation.y = Math.PI / 2;
  group.add(coverBoard.mesh);

  // Entrance door to the Hall.
  addDoorToHall(group, glowTex);

  // Lamp stands by the door.
  for (const sx of [-5.87, 5.87]) {
    cyl(0.06, 0.1, 2.5, brass, sx, 1.25, 5.87, 8);
    const orb = new THREE.Mesh(
      new THREE.SphereGeometry(0.16, 14, 10),
      new THREE.MeshStandardMaterial({ color: '#ffd9a0', emissive: '#ffc27a', emissiveIntensity: 2.1, roughness: 0.3 }),
    );
    orb.position.set(sx, 2.65, 5.87);
    group.add(orb);
    const sp = new THREE.Sprite(
      new THREE.SpriteMaterial({ map: glowTex, color: '#ffc27a', transparent: true, opacity: 0.5, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    sp.position.set(sx, 2.65, 5.87);
    sp.scale.set(1.9, 1.9, 1);
    group.add(sp);
    const l = new THREE.PointLight('#ffc27a', 8, 8, 2);
    l.position.set(sx, 2.5, 5.87);
    group.add(l);
  }

  // Ladder at the caper board, globe, and a side table with rolled maps.
  const ladder = new THREE.Group();
  ladder.position.set(5.2, 0, -6.4);
  ladder.rotation.y = Math.atan2(-5.2, 6.4);
  group.add(ladder);
  const wood = std('#6b4a2a', { roughness: 0.8 });
  box(0.07, 3.4, 0.07, wood, -0.3, 1.7, 0.12, ladder);
  box(0.07, 3.4, 0.07, wood, 0.3, 1.7, 0.12, ladder);
  for (let i = 0; i < 9; i++) box(0.62, 0.05, 0.06, wood, 0, 0.4 + i * 0.34, 0.12, ladder);
  const globe = new THREE.Group();
  globe.position.set(-5.2, 0, -6.4);
  group.add(globe);
  cyl(0.06, 0.12, 1.0, wood, 0, 0.5, 0, 10, globe);
  const globeBall = new THREE.Mesh(
    new THREE.SphereGeometry(0.3, 18, 14),
    std('#2f6f78', { roughness: 0.55, metalness: 0.2 }),
  );
  globeBall.position.y = 1.32;
  globeBall.rotation.z = 0.35;
  solid(globeBall, globe);
  const globeRing = new THREE.Mesh(new THREE.TorusGeometry(0.36, 0.02, 8, 28), brass);
  globeRing.position.y = 1.32;
  globeRing.rotation.x = 0.35;
  globe.add(globeRing);
  const side = new THREE.Group();
  side.position.set(-6.6, 0, 5.2);
  side.rotation.y = Math.atan2(6.6, -5.2);
  group.add(side);
  box(1.1, 0.08, 0.6, wood, 0, 0.86, 0, side);
  for (const [lx, lz] of [[-0.48, -0.24], [0.48, -0.24], [-0.48, 0.24], [0.48, 0.24]] as Array<[number, number]>) {
    box(0.06, 0.82, 0.06, wood, lx, 0.41, lz, side);
  }
  const paper = std('#e8dfc8', { roughness: 0.9 });
  for (let i = 0; i < 3; i++) {
    const roll = cycler(0.055, 0.5, paper, -0.3 + i * 0.3, 0.96, -0.08 + (i % 2) * 0.16, side);
    roll.rotation.z = Math.PI / 2;
  }

  let caperSig = '';
  let coverSig = '';
  let gateKey = '';
  return {
    group,
    update(timeSec: number, _dt: number, elapsed: number, view: MapRoomView): void {
      model.rotation.y = Math.sin(timeSec * 0.12) * 0.6;
      globeBall.rotation.y = timeSec * 0.35;
      const sig = `${view.caperIndex}:${view.stage}:${view.jobs.modern ? 1 : 0}${view.jobs.scifi ? 1 : 0}${view.jobs.fantasy ? 1 : 0}`;
      if (sig !== caperSig) {
        caperSig = sig;
        drawCaperBoard(capBoard.ctx, 1000, 500, view);
        capBoard.tex.needsUpdate = true;
      }
      const csig = `${view.suspicion.modern}${view.suspicion.scifi}${view.suspicion.fantasy}`;
      if (csig !== coverSig) {
        coverSig = csig;
        drawCoverBoard(coverBoard.ctx, 640, 460, view.suspicion);
        coverBoard.tex.needsUpdate = true;
      }
      const timed = GATES.filter((g) => g.kind === 'timed');
      const key = timed
        .map((g) => {
          const st = gateStatus(g, elapsed);
          return st.open ? `o${Math.ceil(st.remaining * 60)}` : `n${Math.ceil(st.nextIn * 60)}`;
        })
        .join('|');
      if (key !== gateKey) {
        gateKey = key;
        drawGateBoard(gateBoard.ctx, 580, 440, elapsed);
        gateBoard.tex.needsUpdate = true;
      }
    },
  };
}

// Small helper for the rolled maps (a horizontal cylinder on a parent group).
function cycler(r: number, len: number, mat: THREE.Material, x: number, y: number, z: number, parent: THREE.Object3D): THREE.Mesh {
  const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r, len, 10), mat);
  m.position.set(x, y, z);
  parent.add(m);
  return m;
}

// ----- The Theatre: Mother's vat, the Chorus vats, and the Stitched Colossus -----

export interface TheatreView {
  busy: boolean; // vat is brewing or ready
  ready: boolean; // vat is ready to wake
  born: boolean; // the Stitched Colossus is awake
}

export interface Theatre {
  group: THREE.Group;
  update(timeSec: number, dt: number, view: TheatreView): void;
}

export function buildTheatre(): Theatre {
  const group = new THREE.Group();
  group.position.set(THEATRE_ORIGIN.x, 0, THEATRE_ORIGIN.z);
  const glowTex = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)');
  const solid = (mesh: THREE.Mesh, parent: THREE.Object3D = group): THREE.Mesh => {
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    parent.add(mesh);
    return mesh;
  };
  const box = (w: number, h: number, d: number, mat: THREE.Material, x: number, y: number, z: number, parent: THREE.Object3D = group): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
    m.position.set(x, y, z);
    return solid(m, parent);
  };
  const cyl = (
    rt: number,
    rb: number,
    h: number,
    mat: THREE.Material,
    x: number,
    y: number,
    z: number,
    seg = 20,
    parent: THREE.Object3D = group,
  ): THREE.Mesh => {
    const m = new THREE.Mesh(new THREE.CylinderGeometry(rt, rb, h, seg), mat);
    m.position.set(x, y, z);
    return solid(m, parent);
  };

  const W = 16;
  const D = 18;
  const H = 8.6;
  const daisY = 0.3;
  const vatZ = -6.3;
  const brass = std('#b48d45', { metalness: 0.75, roughness: 0.32 });
  const iron = std('#2a231d', { metalness: 0.5, roughness: 0.5 });

  // Lights.
  group.add(new THREE.HemisphereLight('#a9c4b6', '#150f0b', 0.42));
  const keyLight = new THREE.DirectionalLight('#ffe0b8', 0.75);
  keyLight.position.set(3, 10, 5);
  keyLight.target.position.set(0, 0.6, -2);
  keyLight.castShadow = true;
  keyLight.shadow.mapSize.set(1024, 1024);
  keyLight.shadow.camera.left = -11;
  keyLight.shadow.camera.right = 11;
  keyLight.shadow.camera.top = 11;
  keyLight.shadow.camera.bottom = -11;
  keyLight.shadow.camera.near = 1;
  keyLight.shadow.camera.far = 28;
  keyLight.shadow.bias = -0.0005;
  keyLight.shadow.normalBias = 0.04;
  group.add(keyLight, keyLight.target);
  const chandLight = new THREE.PointLight('#ffe0b0', 20, 20, 2);
  chandLight.position.set(0, 6.3, 0.8);
  group.add(chandLight);

  // Room shell, floor, wainscot, rails, gallery ledges.
  const shell = new THREE.Mesh(
    new THREE.BoxGeometry(W, H, D),
    new THREE.MeshStandardMaterial({ color: '#3a2f26', roughness: 0.95, side: THREE.BackSide }),
  );
  shell.position.y = H / 2;
  group.add(shell);
  const floorTex = canvasTexture(128, 128, (g) => {
    g.fillStyle = '#2b2e2b';
    g.fillRect(0, 0, 128, 128);
    g.strokeStyle = '#1b1d1b';
    g.lineWidth = 4;
    for (const p of [0, 64, 128]) {
      g.beginPath();
      g.moveTo(p, 0);
      g.lineTo(p, 128);
      g.stroke();
      g.beginPath();
      g.moveTo(0, p);
      g.lineTo(128, p);
      g.stroke();
    }
    let seed = 55;
    const rnd = (): number => {
      seed = (seed * 16807) % 2147483647;
      return seed / 2147483647;
    };
    for (let i = 0; i < 40; i++) {
      g.fillStyle = rnd() > 0.5 ? 'rgba(0,0,0,0.16)' : 'rgba(255,255,255,0.04)';
      g.fillRect(rnd() * 128, rnd() * 128, 3 + rnd() * 9, 2 + rnd() * 5);
    }
  });
  floorTex.wrapS = THREE.RepeatWrapping;
  floorTex.wrapT = THREE.RepeatWrapping;
  floorTex.repeat.set(8, 9);
  const floor = new THREE.Mesh(new THREE.PlaneGeometry(W, D), new THREE.MeshStandardMaterial({ map: floorTex, roughness: 0.8, metalness: 0.1 }));
  floor.rotation.x = -Math.PI / 2;
  floor.receiveShadow = true;
  group.add(floor);
  const wain = std('#241b14', { roughness: 0.85 });
  box(W - 0.1, 1.5, 0.08, wain, 0, 0.75, -D / 2 + 0.06);
  box(W - 0.1, 1.5, 0.08, wain, 0, 0.75, D / 2 - 0.06);
  box(0.08, 1.5, D - 0.1, wain, -W / 2 + 0.06, 0.75, 0);
  box(0.08, 1.5, D - 0.1, wain, W / 2 - 0.06, 0.75, 0);
  box(W - 0.12, 0.08, 0.05, brass, 0, 1.55, -D / 2 + 0.1);
  box(0.05, 0.08, D - 0.12, brass, -W / 2 + 0.1, 1.55, 0);
  box(0.05, 0.08, D - 0.12, brass, W / 2 - 0.1, 1.55, 0);
  const ledgeMat = std('#2e2620', { roughness: 0.85 });
  for (const sx of [-1, 1]) {
    box(1.0, 0.16, D - 2.4, ledgeMat, sx * 7.5, 4.15, 0.3);
    box(0.07, 0.07, D - 2.4, brass, sx * 7.02, 5.02, 0.3);
    for (let i = 0; i < 7; i++) box(0.05, 0.82, 0.05, brass, sx * 7.02, 4.62, -7.4 + i * 2.55);
  }
  // Chandelier.
  cyl(0.04, 0.04, 1.6, iron, 0, 7.8, 0.6, 8);
  const chand = new THREE.Mesh(new THREE.TorusGeometry(1.9, 0.07, 10, 40), brass);
  chand.rotation.x = Math.PI / 2;
  chand.position.set(0, 6.9, 0.6);
  group.add(chand);
  for (let i = 0; i < 8; i++) {
    const a = (i / 8) * Math.PI * 2;
    const bulb = new THREE.Mesh(
      new THREE.SphereGeometry(0.1, 10, 8),
      new THREE.MeshStandardMaterial({ color: '#ffe2b0', emissive: '#ffc27a', emissiveIntensity: 2.2, roughness: 0.3 }),
    );
    bulb.position.set(Math.cos(a) * 1.9, 6.98, 0.6 + Math.sin(a) * 1.9);
    group.add(bulb);
  }

  // Dais, steps, drain slab.
  box(9, 0.3, 3.5, std('#39342e', { roughness: 0.85 }), 0, 0.15, -6.7);
  box(4.4, 0.1, 0.5, std('#443e37', { roughness: 0.85 }), 0, 0.05, -4.75);
  box(4.4, 0.2, 0.45, std('#3d3731', { roughness: 0.85 }), 0, 0.1, -4.92);
  box(3.4, 0.04, 2.1, std('#1f2529', { metalness: 0.5, roughness: 0.55 }), 0, 0.022, 1.8);
  for (let i = 0; i < 5; i++) box(2.9, 0.03, 0.12, std('#0e1215', { roughness: 0.6 }), 0, 0.05, 1.2 + i * 0.3);
  const grateRim = std('#7a5a2a', { metalness: 0.6, roughness: 0.45 });
  box(3.6, 0.03, 0.08, grateRim, 0, 0.022, 0.72);
  box(3.6, 0.03, 0.08, grateRim, 0, 0.022, 2.88);

  // Mother, the First Vat.
  cyl(1.22, 1.36, 0.78, std('#2b2521', { metalness: 0.45, roughness: 0.55 }), 0, daisY + 0.39, vatZ, 28);
  const collar = new THREE.Mesh(new THREE.TorusGeometry(1.23, 0.07, 10, 36), brass);
  collar.rotation.x = Math.PI / 2;
  collar.position.set(0, daisY + 0.8, vatZ);
  group.add(collar);
  const glass = new THREE.Mesh(
    new THREE.CylinderGeometry(1.02, 1.02, 2.72, 32, 1, true),
    new THREE.MeshStandardMaterial({
      color: '#a8ecd0',
      transparent: true,
      opacity: 0.22,
      roughness: 0.12,
      metalness: 0.1,
      side: THREE.DoubleSide,
      depthWrite: false,
    }),
  );
  glass.position.set(0, daisY + 0.78 + 1.36, vatZ);
  group.add(glass);
  const fluidMat = new THREE.MeshStandardMaterial({
    color: '#1d6444',
    emissive: '#4fe08a',
    emissiveIntensity: 1.0,
    roughness: 0.35,
    transparent: true,
    opacity: 0.82,
  });
  const fluid = new THREE.Mesh(new THREE.CylinderGeometry(0.95, 0.95, 2.5, 28), fluidMat);
  fluid.position.set(0, daisY + 0.78 + 1.31, vatZ);
  group.add(fluid);
  cyl(1.1, 1.1, 0.18, std('#2b2521', { metalness: 0.45, roughness: 0.5 }), 0, daisY + 0.78 + 2.72 + 0.09, vatZ, 28);
  const lidRing = new THREE.Mesh(new THREE.TorusGeometry(0.72, 0.05, 8, 28), brass);
  lidRing.rotation.x = Math.PI / 2;
  lidRing.position.set(0, daisY + 0.78 + 2.72 + 0.19, vatZ);
  group.add(lidRing);
  const silMat = new THREE.MeshStandardMaterial({ color: '#0c1f16', roughness: 0.9 });
  const sil = new THREE.Group();
  sil.position.set(0, daisY + 1.05, vatZ);
  const silBody = new THREE.Mesh(new THREE.CapsuleGeometry(0.36, 0.6, 6, 12), silMat);
  silBody.position.y = 0.95;
  silBody.scale.set(1.1, 1, 0.8);
  sil.add(silBody);
  const silHead = new THREE.Mesh(new THREE.SphereGeometry(0.24, 12, 10), silMat);
  silHead.position.y = 1.85;
  sil.add(silHead);
  for (const sx of [-1, 1]) {
    const arm = new THREE.Mesh(new THREE.CapsuleGeometry(0.12, 0.5, 4, 8), silMat);
    arm.position.set(sx * 0.48, 0.95, 0);
    arm.rotation.z = sx * 0.25;
    sil.add(arm);
  }
  sil.visible = false;
  group.add(sil);
  const vatLight = new THREE.PointLight('#6cf0a0', 14, 13, 2);
  vatLight.position.set(0, 2.7, vatZ + 0.6);
  group.add(vatLight);
  const vatGlow = new THREE.Sprite(
    new THREE.SpriteMaterial({ map: glowTex, color: '#6cf0a0', transparent: true, opacity: 0.45, blending: THREE.AdditiveBlending, depthWrite: false }),
  );
  vatGlow.position.set(0, 2.5, vatZ + 0.4);
  vatGlow.scale.set(4.2, 4.2, 1);
  group.add(vatGlow);
  const plateTex = makeLabelTexture([{ text: 'MOTHER · THE FIRST VAT', size: 44, color: '#f0c96a' }], 640, 110, '#1a110c', '#8a6a32');
  const vatPlate = new THREE.Mesh(
    new THREE.PlaneGeometry(1.7, 0.3),
    new THREE.MeshStandardMaterial({ map: plateTex, emissiveMap: plateTex, emissive: '#ffffff', emissiveIntensity: 0.45, roughness: 0.7 }),
  );
  vatPlate.position.set(0, daisY + 0.42, vatZ + 1.37);
  group.add(vatPlate);

  // Bronze lightning frame: two Tesla posts and an arch over the vat.
  const copper = std('#c98a3f', { metalness: 0.8, roughness: 0.35 });
  for (const sx of [-2.75, 2.75]) {
    cyl(0.12, 0.16, 4.6, iron, sx, daisY + 2.3, vatZ, 12);
    for (let k = 0; k < 5; k++) {
      const winding = new THREE.Mesh(new THREE.TorusGeometry(0.24, 0.035, 8, 20), copper);
      winding.rotation.x = Math.PI / 2;
      winding.position.set(sx, 3.3 + k * 0.26, vatZ);
      group.add(winding);
    }
    const orb = new THREE.Mesh(
      new THREE.SphereGeometry(0.26, 16, 12),
      new THREE.MeshStandardMaterial({ color: '#d8f2ff', emissive: '#9fdcff', emissiveIntensity: 2.0, roughness: 0.3 }),
    );
    orb.position.set(sx, daisY + 4.72, vatZ);
    group.add(orb);
    const sp = new THREE.Sprite(
      new THREE.SpriteMaterial({ map: glowTex, color: '#9fdcff', transparent: true, opacity: 0.5, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    sp.position.copy(orb.position);
    sp.scale.set(1.7, 1.7, 1);
    group.add(sp);
    const l = new THREE.PointLight('#9fdcff', 7, 9, 2);
    l.position.set(sx, daisY + 4.7, vatZ + 0.3);
    group.add(l);
  }
  const arch = new THREE.Mesh(
    new THREE.TorusGeometry(2.75, 0.11, 10, 36, Math.PI),
    std('#3a3027', { metalness: 0.6, roughness: 0.45 }),
  );
  arch.position.set(0, daisY + 4.6, vatZ);
  group.add(arch);
  const sparkMat = new THREE.MeshBasicMaterial({
    color: new THREE.Color(0.82, 0.95, 1),
    transparent: true,
    opacity: 0.15,
    blending: THREE.AdditiveBlending,
    depthWrite: false,
  });
  const sparks = new THREE.Group();
  for (let i = 0; i < 12; i++) {
    const seg = new THREE.Mesh(new THREE.BoxGeometry(0.05, 0.26, 0.05), sparkMat);
    seg.position.set((i % 2 === 0 ? -1 : 1) * 0.09, 7.28 - i * 0.28, vatZ);
    seg.rotation.z = (i % 2 === 0 ? -1 : 1) * 0.45;
    sparks.add(seg);
  }
  group.add(sparks);

  // The Chorus vats: six small vats for the starter roster (2 squads).
  const chorusGlass = new THREE.MeshStandardMaterial({
    color: '#bfe8ff',
    transparent: true,
    opacity: 0.26,
    roughness: 0.15,
    side: THREE.DoubleSide,
    depthWrite: false,
  });
  const chorusFluid = new THREE.MeshStandardMaterial({
    color: '#143a4a',
    emissive: '#3fa8d8',
    emissiveIntensity: 1.2,
    roughness: 0.35,
    transparent: true,
    opacity: 0.82,
  });
  for (let i = 0; i < 6; i++) {
    const vz = -3.2 + i * 1.6;
    const vx = 6.25;
    cyl(0.46, 0.52, 0.55, std('#2a2420', { metalness: 0.3, roughness: 0.6 }), vx, 0.275, vz, 14);
    cyl(0.44, 0.44, 0.08, brass, vx, 1.83, vz, 14);
    const g = new THREE.Mesh(new THREE.CylinderGeometry(0.4, 0.4, 1.24, 16, 1, true), chorusGlass);
    g.position.set(vx, 1.2, vz);
    group.add(g);
    const f = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.35, 1.06, 14), chorusFluid);
    f.position.set(vx, 1.15, vz);
    group.add(f);
    const baby = new THREE.Mesh(new THREE.CapsuleGeometry(0.13, 0.34, 4, 8), silMat);
    baby.position.set(vx, 1.3, vz);
    group.add(baby);
    const sp = new THREE.Sprite(
      new THREE.SpriteMaterial({ map: glowTex, color: '#6fd8ff', transparent: true, opacity: 0.3, blending: THREE.AdditiveBlending, depthWrite: false }),
    );
    sp.position.set(vx, 1.3, vz + 0.35);
    sp.scale.set(1.5, 1.5, 1);
    group.add(sp);
  }
  const rowLight = new THREE.PointLight('#5fc8ff', 8, 10, 2);
  rowLight.position.set(5.6, 2.3, 0.8);
  group.add(rowLight);

  // Chalkboard on the west wall.
  const chalkTex = makeLabelTexture(
    [
      { text: "MOTHER'S VAT", size: 52, color: '#f0c96a' },
      { text: 'Stitched Colossus · 2 storm charges · 12 min', size: 27, color: '#e6f2e2', bold: false },
      { text: 'Prometheus Unbound · he counts to twelve', size: 22, color: '#a8c8b0', bold: false, italic: true },
      { text: 'Chorus batch · 6 clones · 6 min', size: 27, color: '#e6f2e2', bold: false },
      { text: 'Next: finish a caper to catch storm charges.', size: 22, color: '#a8c8b0', bold: false },
    ],
    900,
    500,
    '#14211b',
    '#4a5a3e',
  );
  box(0.1, 2.72, 4.76, std('#2a1f16', { roughness: 0.75 }), -7.94, 2.95, 0.4);
  const chalk = new THREE.Mesh(
    new THREE.PlaneGeometry(4.6, 2.56),
    new THREE.MeshStandardMaterial({ map: chalkTex, emissiveMap: chalkTex, emissive: '#ffffff', emissiveIntensity: 0.5, roughness: 0.85 }),
  );
  chalk.position.set(-7.88, 2.95, 0.4);
  chalk.rotation.y = Math.PI / 2;
  group.add(chalk);

  // Lectern near the dais steps.
  box(0.55, 1.0, 0.42, std('#4a3524', { roughness: 0.8 }), 2.7, 0.5, -2.7);
  const desk = box(0.78, 0.07, 0.56, std('#5a4028', { roughness: 0.75 }), 2.7, 1.12, -2.7);
  desk.rotation.x = -0.38;
  const book = box(0.56, 0.04, 0.4, std('#e8dfc8', { roughness: 0.9 }), 2.7, 1.18, -2.65);
  book.rotation.x = -0.38;

  // Entrance door to the Hall.
  addDoorToHall(group, glowTex);

  // The Stitched Colossus (shown once the vat is woken).
  const skin = std('#5d6b5c', { roughness: 0.92 });
  const skinDark = std('#3f4a41', { roughness: 0.92 });
  const ironDark = std('#33383d', { metalness: 0.55, roughness: 0.5 });
  const stitch = std('#191a17', { roughness: 0.85 });
  const colossus = new THREE.Group();
  colossus.position.set(0, 0, -4.2);
  colossus.visible = false;
  group.add(colossus);
  for (const sx of [-1, 1]) {
    cyl(0.26, 0.32, 1.05, skinDark, sx * 0.42, 0.52, 0, 12, colossus);
    box(0.46, 0.24, 0.78, ironDark, sx * 0.42, 0.12, 0.14, colossus);
  }
  const torso = new THREE.Mesh(new THREE.CapsuleGeometry(0.62, 0.95, 8, 18), skin);
  torso.position.set(0, 2.05, 0);
  torso.scale.set(1.12, 1, 0.82);
  solid(torso, colossus);
  box(1.05, 0.17, 0.72, ironDark, 0, 1.48, 0, colossus);
  for (const sx of [-1, 1]) {
    const sh = new THREE.Mesh(new THREE.SphereGeometry(0.36, 14, 10), skinDark);
    sh.position.set(sx * 0.8, 2.62, 0);
    sh.scale.set(1.05, 0.85, 0.95);
    solid(sh, colossus);
    const arm = new THREE.Mesh(new THREE.CapsuleGeometry(0.2, 0.8, 6, 10), skin);
    arm.position.set(sx * 0.98, 2.0, 0.06);
    arm.rotation.z = sx * 0.12;
    solid(arm, colossus);
    const hand = new THREE.Mesh(new THREE.SphereGeometry(0.24, 12, 10), std('#7a6a55', { roughness: 0.85 }));
    hand.position.set(sx * 1.05, 1.38, 0.1);
    solid(hand, colossus);
  }
  box(0.5, 0.1, 0.6, ironDark, -0.78, 2.92, 0, colossus);
  const head = new THREE.Mesh(new THREE.SphereGeometry(0.4, 18, 14), skin);
  head.position.set(0, 3.36, 0.04);
  head.scale.set(1, 1.02, 0.95);
  solid(head, colossus);
  for (const ex of [-0.15, 0.15]) {
    const eye = new THREE.Mesh(
      new THREE.SphereGeometry(0.06, 10, 8),
      new THREE.MeshStandardMaterial({ color: '#ffe7a8', emissive: '#ffc24a', emissiveIntensity: 2.6, roughness: 0.3 }),
    );
    eye.position.set(ex, 3.42, 0.38);
    colossus.add(eye);
  }
  box(0.5, 0.05, 0.06, stitch, 0, 3.62, 0.34, colossus);
  for (let i = 0; i < 5; i++) {
    const y = 2.9 - i * 0.24;
    const s1 = box(0.26, 0.05, 0.05, stitch, 0, y, 0.52, colossus);
    s1.rotation.z = 0.5;
    const s2 = box(0.26, 0.05, 0.05, stitch, 0, y, 0.52, colossus);
    s2.rotation.z = -0.5;
  }
  const heartMat = new THREE.MeshStandardMaterial({ color: '#c8f4ff', emissive: '#6fd8ff', emissiveIntensity: 2.6, roughness: 0.3 });
  const heart = new THREE.Mesh(new THREE.SphereGeometry(0.16, 14, 10), heartMat);
  heart.position.set(0, 2.28, 0.64);
  colossus.add(heart);
  const heartRing = new THREE.Mesh(new THREE.TorusGeometry(0.22, 0.045, 8, 24), brass);
  heartRing.position.set(0, 2.28, 0.62);
  colossus.add(heartRing);

  return {
    group,
    update(timeSec: number, _dt: number, view: TheatreView): void {
      sil.visible = view.busy && !view.born;
      fluidMat.emissiveIntensity = view.born
        ? 0.35
        : view.ready
          ? 2.0 + 0.5 * Math.sin(timeSec * 3)
          : view.busy
            ? 1.7 + 0.4 * Math.sin(timeSec * 6) + 0.15 * Math.sin(timeSec * 13)
            : 0.95 + 0.15 * Math.sin(timeSec * 1.6);
      vatLight.intensity = view.born ? 5 : view.busy ? 17 : 13 + Math.sin(timeSec * 1.6) * 1.5;
      vatGlow.material.opacity = view.born ? 0.2 : view.busy ? 0.58 : 0.42 + 0.05 * Math.sin(timeSec * 1.5);
      sparkMat.opacity = view.born ? 0 : view.ready ? 0.85 + 0.15 * Math.sin(timeSec * 9) : view.busy ? 0.7 + 0.25 * Math.sin(timeSec * 17) : 0.08;
      colossus.visible = view.born;
      if (view.born) {
        heartMat.emissiveIntensity = 2.2 + 0.7 * Math.sin(timeSec * 3.2);
        colossus.position.y = 0.015 * Math.sin(timeSec * 1.8);
        colossus.rotation.y = Math.sin(timeSec * 0.7) * 0.06;
      }
    },
  };
}

// ----- Caper job marker in town (shown while the caper is active) -----

export interface JobMarker {
  group: THREE.Group;
  update(timeSec: number, show: boolean): void;
}

export function buildJobMarker(job: CaperJobDef, caperTag: string): JobMarker {
  const group = new THREE.Group();
  const glowTex = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)');
  const ring = new THREE.Mesh(
    new THREE.TorusGeometry(0.95, 0.055, 8, 36),
    new THREE.MeshStandardMaterial({ color: job.color, emissive: job.color, emissiveIntensity: 2.0, roughness: 0.4 }),
  );
  ring.rotation.x = Math.PI / 2;
  ring.position.y = 0.06;
  group.add(ring);
  const disc = new THREE.Mesh(
    new THREE.CircleGeometry(0.92, 32),
    new THREE.MeshBasicMaterial({ color: job.color, transparent: true, opacity: 0.16, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide }),
  );
  disc.rotation.x = -Math.PI / 2;
  disc.position.y = 0.02;
  group.add(disc);
  const beamMat = new THREE.MeshBasicMaterial({
    color: job.color,
    transparent: true,
    opacity: 0.28,
    blending: THREE.AdditiveBlending,
    depthWrite: false,
    side: THREE.DoubleSide,
  });
  const beam = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.2, 4.2, 12, 1, true), beamMat);
  beam.position.y = 2.1;
  group.add(beam);
  const glow = new THREE.Sprite(
    new THREE.SpriteMaterial({ map: glowTex, color: job.color, transparent: true, opacity: 0.45, blending: THREE.AdditiveBlending, depthWrite: false }),
  );
  glow.position.y = 1.2;
  glow.scale.set(2.4, 2.4, 1);
  group.add(glow);
  const labelTex = makeLabelTexture(
    [
      { text: job.action.toUpperCase(), size: 38, color: job.color },
      { text: caperTag, size: 20, color: '#eadfc8', bold: false },
    ],
    640,
    170,
    '#100c09',
    job.color,
  );
  // Two back-to-back signs, so the words read the right way round from any side.
  const signMat = new THREE.MeshBasicMaterial({ map: labelTex, transparent: true });
  for (const side of [1, -1]) {
    const sign = new THREE.Mesh(new THREE.PlaneGeometry(2.6, 0.69), signMat);
    sign.position.set(0, 3.05, side * 0.01);
    sign.rotation.y = side === 1 ? 0 : Math.PI;
    group.add(sign);
  }
  return {
    group,
    update(timeSec: number, show: boolean): void {
      group.visible = show;
      if (!show) return;
      ring.scale.setScalar(1 + 0.05 * Math.sin(timeSec * 2.6));
      glow.material.opacity = 0.4 + 0.12 * Math.sin(timeSec * 2.1);
      beamMat.opacity = 0.24 + 0.07 * Math.sin(timeSec * 1.7);
    },
  };
}
