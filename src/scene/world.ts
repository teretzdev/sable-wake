import * as THREE from 'three';
import { DISTRICTS, type Zone } from '../data/town';
import { PALETTES } from '../data/palettes';
import {
  BUILDINGS,
  GATE_POS,
  LANDMARK_POS,
  ROAD_RINGS,
  ROAD_STRIPS,
  SPAWN,
  TREES,
  WATER_BAY,
  WATER_RIVER,
  canStand,
  districtRect,
  makeRng,
} from '../data/world';
import { buildLandmarks } from './landmarks';
import { buildHingeFront } from './hinge';
import {
  flatPolygon,
  makeAwningTexture,
  makeConcreteSet,
  makeContactShadowTexture,
  makeEnvTexture,
  makeFacadeTextures,
  makeGlowTexture,
  makeGroundBumpTexture,
  makeGroundTexture,
  makeLeafTexture,
  makePuddleMaterial,
  makePuddleTexture,
  makeRoadTexture,
  makeRoofTexture,
  makeShopSignTexture,
  makeSignTexture,
  makeSkyDome,
  makeWaterMaterial,
  type PuddleUniforms,
  type SkyLook,
  type SkyUniforms,
  type WaterUniforms,
} from './textures';

export interface ZoneAtmosphere {
  background: number;
  fogColor: number;
  fogDensity: number;
  nightBackground: number;
  nightFogColor: number;
  exposure: number;
  nightExposure: number;
  saturation: number;
  contrast: number;
  nightSaturation: number;
  nightContrast: number;
  bloomStrength: number;
  bloomRadius: number;
  bloomThreshold: number;
  gradeTint: number;
  nightGradeTint: number;
  vignette: number;
  envIntensity: number;
  nightEnvIntensity: number;
  envDay: THREE.Texture;
  envNight: THREE.Texture;
}

export interface ZoneWorld {
  zone: Zone;
  group: THREE.Group;
  atmosphere: ZoneAtmosphere;
  update(timeSec: number, dt: number, dark: boolean, storm?: boolean): void;
}

interface ZoneConfig {
  ground: string;
  groundRough: number;
  groundMetal: number;
  road: string;
  roadEmissive: string;
  roadEmissiveIntensity: number;
  roadLine: string;
  body: string[];
  roof: string[];
  roofStyle: 'flat' | 'cone';
  windowEmissive: string;
  windowLit: number;
  windowNight: number;
  roughness: number;
  metalness: number;
  skyDay: SkyLook;
  skyNight: SkyLook;
  gradeTint: number;
  nightGradeTint: number;
  vignette: number;
  envIntensity: number;
  nightEnvIntensity: number;
  fogColor: number;
  fogDensity: number;
  background: number;
  nightBackground: number;
  nightFogColor: number;
  hemiSky: string;
  hemiGround: string;
  hemiIntensity: number;
  sun: string;
  sunIntensity: number;
  sunPos: [number, number, number];
  exposure: number;
  nightExposure: number;
  saturation: number;
  contrast: number;
  nightSaturation: number;
  nightContrast: number;
  bloomStrength: number;
  bloomRadius: number;
  bloomThreshold: number;
  waterDeep: string;
  waterShallow: string;
  waterGlow: string;
  foliage: string;
  park: string;
}

const ZONE_CONFIG: Record<Zone, ZoneConfig> = {
  modern: {
    ground: '#8e9089',
    groundRough: 0.94,
    groundMetal: 0.02,
    road: '#555b62',
    roadEmissive: '#000000',
    roadEmissiveIntensity: 0,
    roadLine: '#efe8d6',
    body: ['#b8ab97', '#a9b6bf', '#c7b9a4', '#9c7a66', '#8fa3ad', '#d0c6b4', '#a88f7a', '#9b968c'],
    roof: ['#5a5f66', '#4c5158', '#6b5f55'],
    roofStyle: 'flat',
    windowEmissive: '#ffd9a0',
    windowLit: 0.05,
    windowNight: 1.5,
    roughness: 0.82,
    metalness: 0.06,
    skyDay: {
      top: '#2766b4',
      horizon: '#c6deec',
      glowColor: '#ffe7c2',
      glow: 0.5,
      diskColor: '#fff2d6',
      diskGlow: 1.0,
      cloudColor: '#ffffff',
      cloud: 0.55,
      stars: 0,
    },
    skyNight: {
      top: '#081226',
      horizon: '#22355a',
      glowColor: '#4a66a8',
      glow: 0.42,
      diskColor: '#d7e2ff',
      diskGlow: 0.55,
      cloudColor: '#33456a',
      cloud: 0.3,
      stars: 1.0,
    },
    gradeTint: 0xfff6e8,
    nightGradeTint: 0xe0e8ff,
    vignette: 0.26,
    envIntensity: 0.58,
    nightEnvIntensity: 0.6,
    fogColor: 0xb3d2e3,
    fogDensity: 0.0032,
    background: 0xa6cbe2,
    nightBackground: 0x0e1a30,
    nightFogColor: 0x1c2c48,
    hemiSky: '#e3efff',
    hemiGround: '#7a7164',
    hemiIntensity: 0.78,
    sun: '#fff0d2',
    sunIntensity: 2.85,
    sunPos: [38, 56, 26],
    exposure: 1.1,
    nightExposure: 1.04,
    saturation: 1.16,
    contrast: 1.1,
    nightSaturation: 1.08,
    nightContrast: 1.06,
    bloomStrength: 0.14,
    bloomRadius: 0.5,
    bloomThreshold: 0.9,
    waterDeep: '#235f80',
    waterShallow: '#6fb2c8',
    waterGlow: '#cdeef8',
    foliage: '#5fa35a',
    park: '#5f8a4e',
  },
  scifi: {
    ground: '#14263c',
    groundRough: 0.36,
    groundMetal: 0.35,
    road: '#12314f',
    roadEmissive: '#1f8fd0',
    roadEmissiveIntensity: 0.34,
    roadLine: '#6fe6ff',
    body: ['#21396a', '#27467c', '#303472', '#1b4470', '#38306e', '#1e3e60', '#263b68'],
    roof: ['#0e1c36', '#132648'],
    roofStyle: 'flat',
    windowEmissive: '#8fe9ff',
    windowLit: 1.1,
    windowNight: 1.1,
    roughness: 0.42,
    metalness: 0.42,
    skyDay: {
      top: '#01030a',
      horizon: '#0a2148',
      glowColor: '#1f7fa8',
      glow: 0.4,
      diskColor: '#9fe6ff',
      diskGlow: 0.28,
      cloudColor: '#13254a',
      cloud: 0.35,
      stars: 0.45,
    },
    skyNight: {
      top: '#01030a',
      horizon: '#0a2148',
      glowColor: '#1f7fa8',
      glow: 0.4,
      diskColor: '#9fe6ff',
      diskGlow: 0.28,
      cloudColor: '#13254a',
      cloud: 0.35,
      stars: 0.45,
    },
    gradeTint: 0xeaf4ff,
    nightGradeTint: 0xeaf4ff,
    vignette: 0.32,
    envIntensity: 0.85,
    nightEnvIntensity: 0.85,
    fogColor: 0x040a19,
    fogDensity: 0.0042,
    background: 0x030812,
    nightBackground: 0x030812,
    nightFogColor: 0x040a19,
    hemiSky: '#3a63b5',
    hemiGround: '#0a101a',
    hemiIntensity: 1.0,
    sun: '#8ec4ff',
    sunIntensity: 1.05,
    sunPos: [-35, 60, -25],
    exposure: 1.12,
    nightExposure: 1.12,
    saturation: 1.12,
    contrast: 1.1,
    nightSaturation: 1.12,
    nightContrast: 1.1,
    bloomStrength: 0.36,
    bloomRadius: 0.55,
    bloomThreshold: 0.82,
    waterDeep: '#082342',
    waterShallow: '#16609a',
    waterGlow: '#45dcff',
    foliage: '#1fae86',
    park: '#123e3c',
  },
  fantasy: {
    ground: '#4a4f2e',
    groundRough: 0.95,
    groundMetal: 0.02,
    road: '#8a6d3c',
    roadEmissive: '#000000',
    roadEmissiveIntensity: 0,
    roadLine: '#d8b56a',
    body: ['#a8956f', '#b59c73', '#91815f', '#c0a57a', '#9b8462', '#ad9877', '#bda47c'],
    roof: ['#8a4a32', '#9b5a3a', '#6f5a3a', '#7a3f2e', '#a8613e'],
    roofStyle: 'cone',
    windowEmissive: '#ffcf80',
    windowLit: 0.1,
    windowNight: 1.35,
    roughness: 0.86,
    metalness: 0.03,
    skyDay: {
      top: '#3f6880',
      horizon: '#e8b878',
      glowColor: '#ffcf8a',
      glow: 0.6,
      diskColor: '#ffe2a6',
      diskGlow: 1.0,
      cloudColor: '#ffe8cc',
      cloud: 0.5,
      stars: 0,
    },
    skyNight: {
      top: '#081022',
      horizon: '#323258',
      glowColor: '#7a6a98',
      glow: 0.4,
      diskColor: '#dfe6ff',
      diskGlow: 0.55,
      cloudColor: '#363858',
      cloud: 0.3,
      stars: 1.0,
    },
    gradeTint: 0xfff2e0,
    nightGradeTint: 0xeef2ff,
    vignette: 0.27,
    envIntensity: 0.5,
    nightEnvIntensity: 0.76,
    fogColor: 0xb59d78,
    fogDensity: 0.0065,
    background: 0xa89070,
    nightBackground: 0x0e1422,
    nightFogColor: 0x1a2233,
    hemiSky: '#f5ecd8',
    hemiGround: '#3f4c28',
    hemiIntensity: 0.95,
    sun: '#ffd79c',
    sunIntensity: 2.65,
    sunPos: [-44, 30, 46],
    exposure: 1.07,
    nightExposure: 0.98,
    saturation: 1.13,
    contrast: 1.07,
    nightSaturation: 1.08,
    nightContrast: 1.05,
    bloomStrength: 0.24,
    bloomRadius: 0.55,
    bloomThreshold: 0.84,
    waterDeep: '#123031',
    waterShallow: '#2f7a68',
    waterGlow: '#c4ffd8',
    foliage: '#4f9a4a',
    park: '#46612e',
  },
};

const NEON = ['#ff4fd8', '#3fe6ff', '#a56bff', '#ffb347', '#36e6c8', '#ff6b9d'];

const LAMP_POSTS: Array<[number, number]> = [
  [-3.1, -7.5], [0.3, -7.5], [-3.1, -16], [0.3, -16], [-3.1, -25], [0.3, -25],
  [-3.1, -33], [0.3, -33], [-3.1, 17], [0.3, 17], [-3.1, 23], [0.3, 23],
  [-3.1, 29], [0.3, 29], [8.3, 26.5], [-0.2, 26.5], [40, 25.5], [40, 31.2],
];

export function buildZone(zone: Zone, shadowSize = 2048): ZoneWorld {
  const cfg = ZONE_CONFIG[zone];
  const pal = PALETTES[zone];
  const group = new THREE.Group();
  const rng = makeRng(4242 + zone.length * 131 + (zone === 'modern' ? 1 : zone === 'scifi' ? 7 : 13));

  const sky = makeSkyDome(cfg.skyDay.top, cfg.skyDay.horizon, cfg.sunPos);
  const skyU = (sky.material as THREE.ShaderMaterial).uniforms as SkyUniforms;
  group.add(sky);

  // ----- Lights -----
  const hemi = new THREE.HemisphereLight(cfg.hemiSky, cfg.hemiGround, cfg.hemiIntensity);
  group.add(hemi);
  const sun = new THREE.DirectionalLight(cfg.sun, cfg.sunIntensity);
  sun.position.set(...cfg.sunPos);
  sun.castShadow = true;
  sun.shadow.mapSize.set(shadowSize, shadowSize);
  const shadowCam = sun.shadow.camera;
  shadowCam.left = -98;
  shadowCam.right = 98;
  shadowCam.top = 98;
  shadowCam.bottom = -98;
  shadowCam.near = 1;
  shadowCam.far = 260;
  shadowCam.updateProjectionMatrix();
  sun.shadow.bias = -0.0004;
  sun.shadow.normalBias = 0.05;
  sun.shadow.radius = 2.2;
  sun.shadow.intensity = 0.86;
  group.add(sun);
  group.add(sun.target);

  const m4 = new THREE.Matrix4();
  const q = new THREE.Quaternion();
  const v3 = new THREE.Vector3();
  const s3 = new THREE.Vector3();
  const color = new THREE.Color();

  // ----- Ground, district curbs, water -----
  const groundTex = makeGroundTexture(zone);
  groundTex.repeat.set(30, 24);
  groundTex.anisotropy = 8;
  const groundBump = makeGroundBumpTexture(zone);
  groundBump.repeat.copy(groundTex.repeat);
  const ground = new THREE.Mesh(
    new THREE.PlaneGeometry(420, 340),
    new THREE.MeshStandardMaterial({
      map: groundTex,
      bumpMap: groundBump,
      bumpScale: zone === 'scifi' ? 0.05 : 0.035,
      roughness: cfg.groundRough,
      metalness: cfg.groundMetal,
    }),
  );
  ground.rotation.x = -Math.PI / 2;
  ground.position.y = -0.02;
  ground.receiveShadow = true;
  group.add(ground);

  // District plots: thin curbs outline each district so the ground texture stays open.
  {
    const curbs: Array<{ x: number; z: number; w: number; d: number; c: THREE.Color }> = [];
    DISTRICTS.forEach((d, i) => {
      const r = districtRect(d.id);
      const c = new THREE.Color(pal.districtFills[i] ?? cfg.ground)
        .lerp(new THREE.Color('#44443f'), zone === 'scifi' ? 0.6 : 0.5)
        .multiplyScalar(zone === 'scifi' ? 0.7 : 0.86);
      const t = 0.24;
      curbs.push({ x: (r.x1 + r.x2) / 2, z: r.z1, w: r.x2 - r.x1 + t, d: t, c });
      curbs.push({ x: (r.x1 + r.x2) / 2, z: r.z2, w: r.x2 - r.x1 + t, d: t, c });
      curbs.push({ x: r.x1, z: (r.z1 + r.z2) / 2, w: t, d: r.z2 - r.z1, c });
      curbs.push({ x: r.x2, z: (r.z1 + r.z2) / 2, w: t, d: r.z2 - r.z1, c });
    });
    const curbMesh = new THREE.InstancedMesh(
      new THREE.BoxGeometry(1, 0.08, 1),
      new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.86, metalness: 0.04 }),
      curbs.length,
    );
    curbs.forEach((e, i) => {
      m4.compose(v3.set(e.x, 0.03, e.z), q.identity(), s3.set(e.w, 1, e.d));
      curbMesh.setMatrixAt(i, m4);
      curbMesh.setColorAt(i, e.c);
    });
    curbMesh.instanceColor!.needsUpdate = true;
    curbMesh.receiveShadow = true;
    group.add(curbMesh);
  }

  const waterMat = makeWaterMaterial(cfg.waterDeep, cfg.waterShallow, cfg.waterGlow);
  const waterU = waterMat.uniforms as WaterUniforms;
  waterU.uSunDir.value.set(cfg.sunPos[0], cfg.sunPos[1], cfg.sunPos[2]).normalize();
  const waterBase = {
    deep: new THREE.Color(cfg.waterDeep),
    shallow: new THREE.Color(cfg.waterShallow),
    glow: new THREE.Color(cfg.waterGlow),
  };
  group.add(flatPolygon(WATER_BAY, waterMat, 0.08));
  group.add(flatPolygon(WATER_RIVER, waterMat, 0.08));

  // Park lawn around the Glasshouse, with a stone ring.
  {
    const lawn = new THREE.Mesh(
      new THREE.CircleGeometry(5.6, 48),
      new THREE.MeshStandardMaterial({ color: cfg.park, roughness: 0.95 }),
    );
    lawn.rotation.x = -Math.PI / 2;
    lawn.position.set(LANDMARK_POS.glasshouse.x, 0.045, LANDMARK_POS.glasshouse.z);
    lawn.receiveShadow = true;
    group.add(lawn);
    const border = new THREE.Mesh(
      new THREE.RingGeometry(5.55, 5.95, 48),
      new THREE.MeshStandardMaterial({ color: zone === 'scifi' ? '#1a3248' : zone === 'fantasy' ? '#7a6a4a' : '#9a978d', roughness: 0.85 }),
    );
    border.rotation.x = -Math.PI / 2;
    border.position.set(LANDMARK_POS.glasshouse.x, 0.05, LANDMARK_POS.glasshouse.z);
    border.receiveShadow = true;
    group.add(border);
  }

  // ----- Roads: textured strips, curbs, lane dashes, crosswalks, ring roads -----
  const unitBox = new THREE.BoxGeometry(1, 1, 1);
  const roadTex = makeRoadTexture(zone);
  roadTex.anisotropy = 8;
  const curbMat = new THREE.MeshStandardMaterial({
    color: zone === 'modern' ? '#7f7e78' : zone === 'scifi' ? '#14263c' : '#6a5e4a',
    roughness: 0.88,
    metalness: zone === 'scifi' ? 0.35 : 0.04,
  });
  const markMat =
    zone === 'scifi'
      ? new THREE.MeshStandardMaterial({ color: cfg.roadLine, emissive: cfg.roadLine, emissiveIntensity: 1.35, roughness: 0.4, metalness: 0.2 })
      : new THREE.MeshStandardMaterial({ color: cfg.roadLine, roughness: 0.72 });
  const edgeMat =
    zone === 'scifi'
      ? new THREE.MeshStandardMaterial({ color: '#2aa9dc', emissive: '#2aa9dc', emissiveIntensity: 0.8, roughness: 0.4 })
      : null;
  const dashes: Array<{ x: number; z: number; len: number; yaw: number }> = [];
  const edgeLights: Array<{ x: number; z: number; len: number; yaw: number }> = [];
  const stripMatOpts = {
    roughness: cfg.roadEmissiveIntensity > 0 ? 0.38 : 0.9,
    metalness: cfg.roadEmissiveIntensity > 0 ? 0.4 : 0.04,
    emissive: cfg.roadEmissive,
    emissiveIntensity: cfg.roadEmissiveIntensity * 0.45,
  };
  ROAD_STRIPS.forEach((s) => {
    const dx = s.x2 - s.x1;
    const dz = s.z2 - s.z1;
    const len = Math.hypot(dx, dz) + s.w;
    const yaw = Math.atan2(dx, dz);
    const cx = (s.x1 + s.x2) / 2;
    const cz = (s.z1 + s.z2) / 2;
    const tex = roadTex.clone();
    tex.needsUpdate = true;
    tex.repeat.set(Math.max(1, s.w / 2.3), Math.max(1, len / 2.3));
    const mat = new THREE.MeshStandardMaterial({ map: tex, ...stripMatOpts });
    const road = new THREE.Mesh(new THREE.BoxGeometry(s.w, 0.06, len), mat);
    road.position.set(cx, 0.045, cz);
    road.rotation.y = yaw;
    road.receiveShadow = true;
    group.add(road);
    const nx = Math.cos(yaw);
    const nz = -Math.sin(yaw);
    for (const side of [-1, 1]) {
      const c = new THREE.Mesh(new THREE.BoxGeometry(0.34, 0.11, len), curbMat);
      c.position.set(cx + nx * side * (s.w / 2 + 0.16), 0.05, cz + nz * side * (s.w / 2 + 0.16));
      c.rotation.y = yaw;
      c.receiveShadow = true;
      group.add(c);
    }
    if (zone !== 'fantasy') {
      const step = 2.1;
      const count = Math.max(1, Math.floor((len - 1.2) / step));
      const start = -((count - 1) * step) / 2;
      for (let k = 0; k < count; k++) {
        const along = start + k * step;
        dashes.push({
          x: cx + Math.sin(yaw) * along,
          z: cz + Math.cos(yaw) * along,
          len: 0.95,
          yaw,
        });
      }
    }
    if (zone === 'scifi') {
      for (const side of [-1, 1]) {
        edgeLights.push({
          x: cx + nx * side * (s.w / 2 - 0.24),
          z: cz + nz * side * (s.w / 2 - 0.24),
          len: len - 0.6,
          yaw,
        });
      }
    }
  });
  if (dashes.length > 0) {
    const dashMesh = new THREE.InstancedMesh(unitBox, markMat, dashes.length);
    dashes.forEach((d, i) => {
      q.setFromAxisAngle(new THREE.Vector3(0, 1, 0), d.yaw);
      m4.compose(v3.set(d.x, 0.08, d.z), q, s3.set(0.11, 0.02, d.len));
      dashMesh.setMatrixAt(i, m4);
    });
    dashMesh.receiveShadow = true;
    group.add(dashMesh);
  }
  if (edgeMat && edgeLights.length > 0) {
    const edgeMesh = new THREE.InstancedMesh(unitBox, edgeMat, edgeLights.length);
    edgeLights.forEach((e, i) => {
      q.setFromAxisAngle(new THREE.Vector3(0, 1, 0), e.yaw);
      m4.compose(v3.set(e.x, 0.082, e.z), q, s3.set(0.045, 0.018, e.len));
      edgeMesh.setMatrixAt(i, m4);
    });
    group.add(edgeMesh);
  }
  if (zone !== 'fantasy') {
    const bars: Array<{ x: number; z: number }> = [];
    for (const cz of [-13.2, 14.6]) {
      for (let k = 0; k < 5; k++) bars.push({ x: -1.4 - 0.76 + k * 0.38, z: cz });
    }
    const cw = new THREE.InstancedMesh(
      unitBox,
      zone === 'scifi'
        ? new THREE.MeshStandardMaterial({ color: '#9fd8f0', emissive: '#5fb8e0', emissiveIntensity: 0.35, roughness: 0.6 })
        : new THREE.MeshStandardMaterial({ color: '#ece7da', roughness: 0.8 }),
      bars.length,
    );
    bars.forEach((b, i) => {
      m4.compose(v3.set(b.x, 0.082, b.z), q.identity(), s3.set(0.2, 0.018, 1.9));
      cw.setMatrixAt(i, m4);
    });
    cw.receiveShadow = true;
    group.add(cw);
  }

  for (const r of ROAD_RINGS) {
    const ringTex = roadTex.clone();
    ringTex.needsUpdate = true;
    ringTex.repeat.set(Math.max(1, (r.rx * 2) / 2.3), Math.max(1, (r.rz * 2) / 2.3));
    const ringMat = new THREE.MeshStandardMaterial({ map: ringTex, ...stripMatOpts });
    const inner = 1 - r.w / r.rx;
    const mid = 1 - r.w / 2 / r.rx;
    const ringGeo = new THREE.RingGeometry(inner, 1, 96);
    ringGeo.rotateX(-Math.PI / 2);
    const ring = new THREE.Mesh(ringGeo, ringMat);
    ring.position.set(r.cx, 0.055, r.cz);
    ring.scale.set(r.rx, 1, r.rz);
    ring.receiveShadow = true;
    group.add(ring);
    for (const [a, b] of [[1, 1 + 0.12 / r.rx], [inner - 0.12 / r.rx, inner]] as Array<[number, number]>) {
      const g = new THREE.RingGeometry(a, b, 96);
      g.rotateX(-Math.PI / 2);
      const curb = new THREE.Mesh(g, curbMat);
      curb.position.set(r.cx, 0.075, r.cz);
      curb.scale.set(r.rx, 1, r.rz);
      curb.receiveShadow = true;
      group.add(curb);
    }
    if (zone !== 'fantasy') {
      const lineGeo = new THREE.RingGeometry(mid - 0.04 / r.rx, mid + 0.04 / r.rx, 96);
      lineGeo.rotateX(-Math.PI / 2);
      const line = new THREE.Mesh(lineGeo, markMat);
      line.position.set(r.cx, 0.085, r.cz);
      line.scale.set(r.rx, 1, r.rz);
      group.add(line);
    }
  }

  // ----- Pass 1: paved sidewalks, wet puddles, covers and street furniture -----
  // Puddle material state lives here so the zone update can change the sky look.
  let puddleU: PuddleUniforms;
  let puddleBase = new THREE.Color('#ffffff');
  {
    const sc = makeConcreteSet(
      9100 + zone.length * 37,
      zone === 'modern' ? [198, 193, 184] : zone === 'scifi' ? [98, 118, 146] : [162, 140, 106],
      4,
    );
    sc.map.anisotropy = 8;
    sc.bump.anisotropy = 8;
    const sidewalkMat = new THREE.MeshStandardMaterial({
      map: sc.map,
      bumpMap: sc.bump,
      bumpScale: 0.035,
      roughness: zone === 'scifi' ? 0.42 : 0.88,
      metalness: zone === 'scifi' ? 0.32 : 0.04,
    });
    const scaleBoxUV = (geo: THREE.BoxGeometry, su: number, sv: number): void => {
      const uv = geo.attributes.uv as THREE.BufferAttribute;
      for (let i = 0; i < uv.count; i++) uv.setXY(i, uv.getX(i) * su, uv.getY(i) * sv);
      uv.needsUpdate = true;
    };
    const swW = 1.35;
    ROAD_STRIPS.forEach((s) => {
      const dx = s.x2 - s.x1;
      const dz = s.z2 - s.z1;
      const len = Math.hypot(dx, dz) + s.w;
      const yaw = Math.atan2(dx, dz);
      const cx = (s.x1 + s.x2) / 2;
      const cz = (s.z1 + s.z2) / 2;
      const nx = Math.cos(yaw);
      const nz = -Math.sin(yaw);
      for (const side of [-1, 1]) {
        const geo = new THREE.BoxGeometry(swW, 0.07, len);
        scaleBoxUV(geo, swW / 2.4, len / 2.4);
        const sw = new THREE.Mesh(geo, sidewalkMat);
        sw.position.set(cx + nx * side * (s.w / 2 + 0.33 + swW / 2), 0.04, cz + nz * side * (s.w / 2 + 0.33 + swW / 2));
        sw.rotation.y = yaw;
        sw.receiveShadow = true;
        group.add(sw);
      }
    });
    for (const r of ROAD_RINGS) {
      const bands: Array<[number, number]> = [
        [1 + 0.14 / r.rx, 1 + (0.14 + swW) / r.rx],
        [1 - r.w / r.rx - (0.14 + swW) / r.rx, 1 - r.w / r.rx - 0.14 / r.rx],
      ];
      for (const [a, b] of bands) {
        const g = new THREE.RingGeometry(a, b, 96);
        g.rotateX(-Math.PI / 2);
        const pos = g.attributes.position as THREE.BufferAttribute;
        const uv = g.attributes.uv as THREE.BufferAttribute;
        for (let i = 0; i < pos.count; i++) uv.setXY(i, (pos.getX(i) * r.rx) / 2.4, (pos.getZ(i) * r.rz) / 2.4);
        uv.needsUpdate = true;
        const mesh = new THREE.Mesh(g, sidewalkMat);
        mesh.position.set(r.cx, 0.079, r.cz);
        mesh.scale.set(r.rx, 1, r.rz);
        mesh.receiveShadow = true;
        group.add(mesh);
      }
    }

    // Puddles: shallow water that mirrors the sky, the moon or sun disk, stars and lamp heads.
    const puddleTint = zone === 'modern' ? '#2c3a45' : zone === 'scifi' ? '#143750' : '#22332a';
    const puddleMat = makePuddleMaterial(makePuddleTexture(310 + zone.length * 7), puddleTint);
    puddleU = puddleMat.uniforms as PuddleUniforms;
    puddleU.uLampColor.value.set(zone === 'modern' ? '#ffd9a0' : zone === 'scifi' ? '#7fe8ff' : '#ffb45c');
    puddleBase = new THREE.Color(puddleTint);
    const puddleGeo = new THREE.PlaneGeometry(1, 1);
    puddleGeo.rotateX(-Math.PI / 2);
    const puddleRng = makeRng(8801 + zone.length * 53);
    const addPuddle = (x: number, z: number, yaw: number, sx: number, sz: number, y = 0.082): void => {
      const p = new THREE.Mesh(puddleGeo, puddleMat);
      p.position.set(x, y, z);
      p.rotation.y = yaw;
      p.scale.set(sx, 1, sz);
      p.renderOrder = 1;
      group.add(p);
    };
    ROAD_STRIPS.forEach((s) => {
      const dx = s.x2 - s.x1;
      const dz = s.z2 - s.z1;
      const len = Math.hypot(dx, dz);
      const yaw = Math.atan2(dx, dz);
      const cx = (s.x1 + s.x2) / 2;
      const cz = (s.z1 + s.z2) / 2;
      const count = 1 + Math.floor(len / 14);
      for (let k = 0; k < count; k++) {
        const along = (puddleRng() - 0.5) * Math.max(1, len - 3);
        const off = (puddleRng() - 0.5) * (s.w - 0.35);
        addPuddle(
          cx + Math.sin(yaw) * along + Math.cos(yaw) * off,
          cz + Math.cos(yaw) * along - Math.sin(yaw) * off,
          puddleRng() * Math.PI,
          1.8 + puddleRng() * 1.8,
          1.4 + puddleRng() * 1.6,
        );
      }
    });
    addPuddle(LANDMARK_POS.tower.x + 5.2, LANDMARK_POS.tower.z + 2.4, 0.5, 3.4, 2.6, 0.16);
    addPuddle(LANDMARK_POS.glasshouse.x - 4.6, LANDMARK_POS.glasshouse.z - 2.2, 1.1, 3.0, 2.2, 0.07);
    addPuddle(LANDMARK_POS.market.x + 5.8, LANDMARK_POS.market.z + 1.0, 0.2, 2.6, 2.0, 0.07);
    addPuddle(LANDMARK_POS.docks.x - 6.4, LANDMARK_POS.docks.z + 4.2, 0.9, 3.2, 2.4, 0.07);

    // Manhole covers and drain grates.
    const coverSpots: Array<{ x: number; z: number }> = [];
    const drainSpots: Array<{ x: number; z: number; yaw: number }> = [];
    const coverRng = makeRng(5521 + zone.length * 19);
    ROAD_STRIPS.forEach((s) => {
      const dx = s.x2 - s.x1;
      const dz = s.z2 - s.z1;
      const len = Math.hypot(dx, dz);
      const yaw = Math.atan2(dx, dz);
      const cx = (s.x1 + s.x2) / 2;
      const cz = (s.z1 + s.z2) / 2;
      if (len < 8) return;
      const covers = Math.max(1, Math.floor(len / 16));
      for (let k = 0; k < covers; k++) {
        const along = (coverRng() - 0.5) * (len - 3);
        const off = (coverRng() - 0.5) * (s.w - 0.8);
        coverSpots.push({
          x: cx + Math.sin(yaw) * along + Math.cos(yaw) * off,
          z: cz + Math.cos(yaw) * along - Math.sin(yaw) * off,
        });
        const dAlong = (coverRng() - 0.5) * (len - 3);
        const dSide = coverRng() > 0.5 ? 1 : -1;
        const dOff = dSide * (s.w / 2 - 0.16);
        drainSpots.push({
          x: cx + Math.sin(yaw) * dAlong + Math.cos(yaw) * dOff,
          z: cz + Math.cos(yaw) * dAlong - Math.sin(yaw) * dOff,
          yaw,
        });
      }
    });
    const coverMat = new THREE.MeshStandardMaterial({
      color: zone === 'scifi' ? '#24374c' : '#30353a',
      roughness: 0.42,
      metalness: 0.68,
    });
    const coverRimMat = new THREE.MeshStandardMaterial({
      color: zone === 'scifi' ? '#3a6684' : '#4b5157',
      roughness: 0.5,
      metalness: 0.55,
    });
    const covers = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.36, 0.36, 0.024, 18), coverMat, coverSpots.length);
    const coverRims = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.43, 0.43, 0.014, 18), coverRimMat, coverSpots.length);
    coverSpots.forEach((c, i) => {
      m4.compose(v3.set(c.x, 0.083, c.z), q.identity(), s3.set(1, 1, 1));
      covers.setMatrixAt(i, m4);
      m4.compose(v3.set(c.x, 0.08, c.z), q.identity(), s3.set(1, 1, 1));
      coverRims.setMatrixAt(i, m4);
    });
    covers.receiveShadow = true;
    coverRims.receiveShadow = true;
    group.add(covers, coverRims);
    const drains = new THREE.InstancedMesh(new THREE.BoxGeometry(0.46, 0.02, 0.3), coverMat, drainSpots.length);
    drainSpots.forEach((d, i) => {
      q.setFromAxisAngle(new THREE.Vector3(0, 1, 0), d.yaw);
      m4.compose(v3.set(d.x, 0.08, d.z), q, s3.set(1, 1, 1));
      drains.setMatrixAt(i, m4);
    });
    drains.receiveShadow = true;
    group.add(drains);

    // Street furniture on the sidewalks.
    type Slot = { x: number; z: number; yaw: number; nx: number; nz: number; side: number };
    const keepClear = (x: number, z: number, r: number): boolean => {
      if (!canStand(x, z, r)) return false;
      if (Math.hypot(x - SPAWN.x, z - SPAWN.z) < 3.4) return false;
      for (const k of Object.values(LANDMARK_POS)) if (Math.hypot(x - k.x, z - k.z) < 4.0) return false;
      for (const k of Object.values(GATE_POS)) if (Math.hypot(x - k.x, z - k.z) < 3.6) return false;
      return true;
    };
    const slots: Slot[] = [];
    const propRng = makeRng(4409 + zone.length * 23);
    ROAD_STRIPS.forEach((s, si) => {
      const dx = s.x2 - s.x1;
      const dz = s.z2 - s.z1;
      const len = Math.hypot(dx, dz);
      const yaw = Math.atan2(dx, dz);
      const cx = (s.x1 + s.x2) / 2;
      const cz = (s.z1 + s.z2) / 2;
      const nx = Math.cos(yaw);
      const nz = -Math.sin(yaw);
      let side = si % 2 === 0 ? 1 : -1;
      for (let along = -len / 2 + 2.4; along <= len / 2 - 2.4; along += 5.2) {
        side = -side;
        if (propRng() < 0.32) continue;
        const off = side * (s.w / 2 + 0.33 + swW * 0.56);
        const x = cx + Math.sin(yaw) * along + nx * off;
        const z = cz + Math.cos(yaw) * along + nz * off;
        if (keepClear(x, z, 0.55)) slots.push({ x, z, yaw, nx, nz, side });
      }
    });
    for (const r of ROAD_RINGS) {
      const n = Math.round((2 * Math.PI * ((r.rx + r.rz) / 2)) / 8);
      for (let i = 0; i < n; i++) {
        const a = (i / n) * Math.PI * 2;
        const off = r.w / 2 + 0.33 + swW * 0.56;
        const x = r.cx + Math.cos(a) * (r.rx + off);
        const z = r.cz + Math.sin(a) * (r.rz + off);
        if (!keepClear(x, z, 0.55)) continue;
        const yaw = Math.atan2(-Math.sin(a), -Math.cos(a));
        slots.push({ x, z, yaw, nx: Math.cos(a), nz: Math.sin(a), side: 1 });
      }
    }
    // Four bollards at each crosswalk edge.
    const bollardExtra: Slot[] = [];
    for (const cz of [-13.2, 14.6]) {
      for (const sx of [-1, 1]) {
        for (const sz of [-1.15, 1.15]) {
          const x = -1.4 + sx * 1.38;
          const z = cz + sz;
          if (keepClear(x, z, 0.35)) bollardExtra.push({ x, z, yaw: 0, nx: 1, nz: 0, side: 1 });
        }
      }
    }
    const order =
      zone === 'modern'
        ? ['bench', 'planter', 'bin', 'bollard', 'hydrant', 'planter', 'bench', 'bin']
        : zone === 'scifi'
          ? ['kiosk', 'planter', 'bollard', 'crate', 'planter', 'bench', 'bollard', 'crate']
          : ['bench', 'barrel', 'planter', 'crate', 'barrel', 'bollard', 'planter', 'bench'];
    const byType = new Map<string, Slot[]>();
    const propTypeRng = makeRng(7319 + zone.length * 41);
    for (const slot of slots) {
      const t = order[Math.floor(propTypeRng() * order.length)];
      const list = byType.get(t);
      if (list) list.push(slot);
      else byType.set(t, [slot]);
    }
    byType.set('bollard', [...(byType.get('bollard') ?? []), ...bollardExtra]);

    const lq = new THREE.Quaternion();
    const lv = new THREE.Vector3();
    const ls = new THREE.Vector3();
    const lm = new THREE.Matrix4();
    const yUp = new THREE.Vector3(0, 1, 0);
    const placeAt = (
      mesh: THREE.InstancedMesh,
      idx: number,
      x: number,
      y: number,
      z: number,
      yaw: number,
      sx = 1,
      sy = 1,
      sz = 1,
    ): void => {
      lq.setFromAxisAngle(yUp, yaw);
      lm.compose(lv.set(x, y, z), lq, ls.set(sx, sy, sz));
      mesh.setMatrixAt(idx, lm);
    };
    const addInst = (geo: THREE.BufferGeometry, mat: THREE.Material, n: number, shadow = true): THREE.InstancedMesh => {
      const m = new THREE.InstancedMesh(geo, mat, Math.max(1, n));
      m.count = n;
      m.castShadow = shadow;
      m.receiveShadow = true;
      group.add(m);
      return m;
    };
    const matWood = new THREE.MeshStandardMaterial({ color: zone === 'modern' ? '#7a5a3a' : zone === 'scifi' ? '#39536b' : '#6d4a2c', roughness: 0.78, metalness: zone === 'scifi' ? 0.35 : 0.05 });
    const matDarkMetal = new THREE.MeshStandardMaterial({ color: zone === 'modern' ? '#2f353c' : zone === 'scifi' ? '#14263a' : '#3a3228', roughness: 0.55, metalness: 0.45 });
    const matStone = new THREE.MeshStandardMaterial({ color: zone === 'modern' ? '#8f8c84' : zone === 'scifi' ? '#25405a' : '#7d6f56', roughness: 0.9, metalness: zone === 'scifi' ? 0.25 : 0.03 });
    const matLeaf = new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.9 });
    const matFlower = new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.65 });
    const matGlowTrim = new THREE.MeshStandardMaterial({
      color: zone === 'modern' ? '#e9e2d2' : zone === 'scifi' ? '#43e3ff' : '#ffc46a',
      emissive: zone === 'modern' ? '#000000' : zone === 'scifi' ? '#43e3ff' : '#ffb347',
      emissiveIntensity: zone === 'scifi' ? 1.7 : zone === 'fantasy' ? 1.2 : 0,
      roughness: 0.35,
    });

    const benches = byType.get('bench') ?? [];
    if (benches.length > 0) {
      const seat = addInst(new THREE.BoxGeometry(0.5, 0.09, 1.75), matWood, benches.length);
      const back = addInst(new THREE.BoxGeometry(0.08, 0.46, 1.75), matWood, benches.length);
      const legs = addInst(new THREE.BoxGeometry(0.42, 0.4, 0.09), matDarkMetal, benches.length * 2);
      benches.forEach((s, i) => {
        placeAt(seat, i, s.x, 0.44, s.z, s.yaw);
        placeAt(back, i, s.x + s.nx * s.side * 0.23, 0.68, s.z + s.nz * s.side * 0.23, s.yaw);
        for (const k of [-0.65, 0.65]) {
          placeAt(legs, i * 2 + (k < 0 ? 0 : 1), s.x + Math.sin(s.yaw) * k, 0.22, s.z + Math.cos(s.yaw) * k, s.yaw);
        }
      });
    }
    const planters = byType.get('planter') ?? [];
    if (planters.length > 0) {
      const boxM = addInst(new THREE.BoxGeometry(0.92, 0.6, 1.55), matStone, planters.length);
      const soil = addInst(new THREE.BoxGeometry(0.76, 0.05, 1.38), new THREE.MeshStandardMaterial({ color: '#3a2b1d', roughness: 1 }), planters.length, false);
      const bush = addInst(new THREE.IcosahedronGeometry(0.34, 1), matLeaf, planters.length * 3);
      const flowers = addInst(new THREE.SphereGeometry(0.075, 6, 5), matFlower, planters.length * 6, false);
      const greens = zone === 'scifi' ? ['#1f9e86', '#27b596', '#178a7a'] : zone === 'fantasy' ? ['#3f7f3a', '#4f9440', '#2f6d3a'] : ['#4d8f48', '#5a9b4f', '#3f7f42'];
      const petals = zone === 'scifi' ? ['#ff4fd8', '#7fe8ff'] : zone === 'fantasy' ? ['#f0c96a', '#e07a5f', '#d8d8a0'] : ['#e56b8a', '#f0c756', '#d9e0e8'];
      planters.forEach((s, i) => {
        placeAt(boxM, i, s.x, 0.35, s.z, s.yaw);
        placeAt(soil, i, s.x, 0.66, s.z, s.yaw);
        for (let b = 0; b < 3; b++) {
          const along = (b - 1) * 0.47;
          const bx = s.x + Math.sin(s.yaw) * along;
          const bz = s.z + Math.cos(s.yaw) * along;
          const sc = 0.82 + ((i + b) % 3) * 0.12;
          placeAt(bush, i * 3 + b, bx, 0.92 + (b === 1 ? 0.1 : 0), bz, s.yaw + b, sc, sc, sc);
          bush.setColorAt(i * 3 + b, color.set(greens[(i + b) % greens.length]));
        }
        for (let f = 0; f < 6; f++) {
          const along = -0.58 + f * 0.23;
          const across = f % 2 === 0 ? 0.2 : -0.2;
          const fx = s.x + Math.sin(s.yaw) * along + s.nx * across;
          const fz = s.z + Math.cos(s.yaw) * along + s.nz * across;
          placeAt(flowers, i * 6 + f, fx, 1.06 + (f % 3) * 0.035, fz, s.yaw);
          flowers.setColorAt(i * 6 + f, color.set(petals[(i + f) % petals.length]));
        }
      });
      bush.instanceColor!.needsUpdate = true;
      flowers.instanceColor!.needsUpdate = true;
    }
    const bins = byType.get('bin') ?? [];
    if (bins.length > 0) {
      const body = addInst(new THREE.CylinderGeometry(0.3, 0.26, 0.82, 12), matDarkMetal, bins.length);
      const rim = addInst(new THREE.CylinderGeometry(0.33, 0.33, 0.07, 12), matStone, bins.length);
      bins.forEach((s, i) => {
        placeAt(body, i, s.x, 0.46, s.z, s.yaw);
        placeAt(rim, i, s.x, 0.9, s.z, s.yaw);
      });
    }
    const bollards = byType.get('bollard') ?? [];
    if (bollards.length > 0) {
      const post = addInst(new THREE.CylinderGeometry(0.085, 0.11, 0.78, 10), matDarkMetal, bollards.length);
      const band = addInst(new THREE.CylinderGeometry(0.105, 0.105, 0.09, 10), matGlowTrim, bollards.length, false);
      const cap = addInst(new THREE.SphereGeometry(0.1, 10, 8), matGlowTrim, bollards.length, false);
      bollards.forEach((s, i) => {
        placeAt(post, i, s.x, 0.44, s.z, s.yaw);
        placeAt(band, i, s.x, 0.7, s.z, s.yaw);
        placeAt(cap, i, s.x, 0.86, s.z, s.yaw);
      });
    }
    const hydrants = byType.get('hydrant') ?? [];
    if (hydrants.length > 0) {
      const matHyd = new THREE.MeshStandardMaterial({ color: '#b33f2e', roughness: 0.55, metalness: 0.3 });
      const body = addInst(new THREE.CylinderGeometry(0.13, 0.16, 0.58, 10), matHyd, hydrants.length);
      const cap = addInst(new THREE.SphereGeometry(0.14, 10, 8), matHyd, hydrants.length);
      const arms = addInst(new THREE.BoxGeometry(0.46, 0.11, 0.12), matHyd, hydrants.length);
      hydrants.forEach((s, i) => {
        placeAt(body, i, s.x, 0.34, s.z, s.yaw);
        placeAt(cap, i, s.x, 0.66, s.z, s.yaw);
        placeAt(arms, i, s.x, 0.48, s.z, s.yaw);
      });
    }
    const kiosks = byType.get('kiosk') ?? [];
    if (kiosks.length > 0) {
      const body = addInst(new THREE.BoxGeometry(0.52, 1.8, 0.36), matDarkMetal, kiosks.length);
      const panel = addInst(new THREE.BoxGeometry(0.4, 0.78, 0.42), matGlowTrim, kiosks.length, false);
      const roof = addInst(new THREE.BoxGeometry(0.68, 0.09, 0.5), matStone, kiosks.length);
      kiosks.forEach((s, i) => {
        placeAt(body, i, s.x, 0.95, s.z, s.yaw);
        placeAt(panel, i, s.x, 1.28, s.z, s.yaw);
        placeAt(roof, i, s.x, 1.9, s.z, s.yaw);
      });
    }
    const crates = byType.get('crate') ?? [];
    if (crates.length > 0) {
      const matCrate = new THREE.MeshStandardMaterial({ color: zone === 'scifi' ? '#2b4a63' : '#7c5b39', roughness: 0.78, metalness: zone === 'scifi' ? 0.35 : 0.05 });
      const box = addInst(new THREE.BoxGeometry(0.82, 0.82, 0.82), matCrate, crates.length);
      const trim = addInst(new THREE.BoxGeometry(0.9, 0.09, 0.9), matGlowTrim, crates.length, false);
      crates.forEach((s, i) => {
        placeAt(box, i, s.x, 0.48, s.z, s.yaw + 0.12);
        placeAt(trim, i, s.x, 0.88, s.z, s.yaw + 0.12);
      });
    }
    const barrels = byType.get('barrel') ?? [];
    if (barrels.length > 0) {
      const matBarrel = new THREE.MeshStandardMaterial({ color: '#6c4a2b', roughness: 0.82 });
      const body = addInst(new THREE.CylinderGeometry(0.33, 0.33, 0.9, 12), matBarrel, barrels.length);
      const band = addInst(new THREE.CylinderGeometry(0.355, 0.355, 0.075, 12), matDarkMetal, barrels.length * 2);
      barrels.forEach((s, i) => {
        placeAt(body, i, s.x, 0.5, s.z, s.yaw);
        placeAt(band, i * 2, s.x, 0.27, s.z, s.yaw);
        placeAt(band, i * 2 + 1, s.x, 0.74, s.z, s.yaw);
      });
    }
  }

  // ----- Buildings (same footprints in all zones), with per-style facade sheets -----
  const FACADE_VARIANTS = 3;
  const makeBodyMat = (cols: number, rows: number, variant: number): THREE.MeshStandardMaterial => {
    const tex = makeFacadeTextures(11 + variant * 37 + (rows > 7 ? 200 : 0), cols, rows, zone, variant);
    tex.map.anisotropy = 8;
    tex.emissiveMap.anisotropy = 8;
    tex.bump.anisotropy = 8;
    return new THREE.MeshStandardMaterial({
      map: tex.map,
      emissiveMap: tex.emissiveMap,
      emissive: new THREE.Color('#ffffff'),
      emissiveIntensity: cfg.windowLit,
      bumpMap: tex.bump,
      bumpScale: zone === 'scifi' ? 0.012 : 0.03,
      roughness: cfg.roughness,
      metalness: cfg.metalness,
    });
  };
  const lowMats = Array.from({ length: FACADE_VARIANTS }, (_, k) => makeBodyMat(3, 4, k));
  const tallMats = Array.from({ length: FACADE_VARIANTS }, (_, k) => makeBodyMat(4, 9, k));
  const bodyMats = [...lowMats, ...tallMats];
  const lowBuildings = BUILDINGS.filter((b) => b.h < 7);
  const tallBuildings = BUILDINGS.filter((b) => b.h >= 7);
  const bodies: THREE.InstancedMesh[] = [];

  const addBodies = (list: typeof BUILDINGS, mats: THREE.MeshStandardMaterial[]): void => {
    for (let v = 0; v < mats.length; v++) {
      const part = list.filter((_, i) => i % mats.length === v);
      if (part.length === 0) continue;
      const mesh = new THREE.InstancedMesh(unitBox, mats[v], part.length);
      part.forEach((b, i) => {
        m4.compose(v3.set(b.x, 0.05 + b.h / 2, b.z), q.identity(), s3.set(b.w, b.h, b.d));
        mesh.setMatrixAt(i, m4);
        color.set(cfg.body[Math.floor(rng() * cfg.body.length)]);
        mesh.setColorAt(i, color);
      });
      mesh.instanceColor!.needsUpdate = true;
      mesh.castShadow = true;
      mesh.receiveShadow = true;
      group.add(mesh);
      bodies.push(mesh);
    }
  };
  addBodies(lowBuildings, lowMats);
  addBodies(tallBuildings, tallMats);

  // ----- Pass 4: soft contact shadow under each building -----
  {
    const csGeo = new THREE.PlaneGeometry(1, 1);
    csGeo.rotateX(-Math.PI / 2);
    const csMat = new THREE.MeshBasicMaterial({
      color: '#000000',
      alphaMap: makeContactShadowTexture(),
      transparent: true,
      opacity: 0.36,
      depthWrite: false,
    });
    const cs = new THREE.InstancedMesh(csGeo, csMat, BUILDINGS.length);
    BUILDINGS.forEach((b, i) => {
      m4.compose(v3.set(b.x, 0.032, b.z), q.identity(), s3.set(b.w + 2.0, 1, b.d + 2.0));
      cs.setMatrixAt(i, m4);
    });
    group.add(cs);
  }

  // ----- Pass 2: facade relief, belt courses, corner piers, shop fronts, balconies and roof detail -----
  {
    const trimColor =
      zone === 'modern' ? new THREE.Color('#d9d1c2') : zone === 'scifi' ? new THREE.Color('#27486a') : new THREE.Color('#63492f');
    const trimMat = new THREE.MeshStandardMaterial({
      color: '#ffffff',
      roughness: zone === 'scifi' ? 0.42 : 0.78,
      metalness: zone === 'scifi' ? 0.55 : zone === 'modern' ? 0.12 : 0.04,
    });
    const addTrimInst = (geo: THREE.BufferGeometry, mat: THREE.Material, n: number): THREE.InstancedMesh => {
      const mesh = new THREE.InstancedMesh(geo, mat, Math.max(1, n));
      mesh.count = n;
      mesh.castShadow = true;
      mesh.receiveShadow = true;
      group.add(mesh);
      return mesh;
    };
    const tq = new THREE.Quaternion();
    const tv = new THREE.Vector3();
    const ts = new THREE.Vector3();
    const tm = new THREE.Matrix4();
    const tyUp = new THREE.Vector3(0, 1, 0);
    const trimRng = makeRng(3100 + zone.length * 71);

    // Belt courses at the top (and mid height of taller blocks) plus four corner piers.
    const beltData: Array<{ x: number; y: number; z: number; w: number; h: number; d: number; c: THREE.Color }> = [];
    const pierData: Array<{ x: number; y: number; z: number; h: number; c: THREE.Color }> = [];
    for (const b of BUILDINGS) {
      const shade = 0.9 + trimRng() * 0.16;
      const bc = trimColor.clone().multiplyScalar(shade);
      beltData.push({ x: b.x, y: 0.05 + b.h - 0.26, z: b.z, w: b.w + 0.16, h: 0.2, d: b.d + 0.16, c: bc });
      if (b.h >= 6.2) beltData.push({ x: b.x, y: 0.05 + b.h * 0.5, z: b.z, w: b.w + 0.1, h: 0.11, d: b.d + 0.1, c: bc.clone().multiplyScalar(0.96) });
      for (const sx of [-1, 1]) {
        for (const sz of [-1, 1]) {
          pierData.push({ x: b.x + sx * (b.w / 2), y: 0.05 + b.h / 2, z: b.z + sz * (b.d / 2), h: b.h, c: bc });
        }
      }
    }
    const belts = addTrimInst(unitBox, trimMat, beltData.length);
    beltData.forEach((e, i) => {
      tm.compose(tv.set(e.x, e.y, e.z), tq.identity(), ts.set(e.w, e.h, e.d));
      belts.setMatrixAt(i, tm);
      belts.setColorAt(i, e.c);
    });
    belts.instanceColor!.needsUpdate = true;
    const piers = addTrimInst(unitBox, trimMat, pierData.length);
    pierData.forEach((e, i) => {
      tm.compose(tv.set(e.x, e.y, e.z), tq.identity(), ts.set(0.24, e.h, 0.24));
      piers.setMatrixAt(i, tm);
      piers.setColorAt(i, e.c);
    });
    piers.instanceColor!.needsUpdate = true;

    // Sci-fi: glowing rim band around every roof line.
    if (zone === 'scifi') {
      const bandData: Array<{ x: number; y: number; z: number; w: number; h: number; d: number; c: THREE.Color }> = [];
      for (const b of BUILDINGS) {
        const y = 0.05 + b.h - 0.44;
        const c = new THREE.Color(NEON[Math.floor(trimRng() * NEON.length)]).multiplyScalar(1.5);
        bandData.push({ x: b.x, y, z: b.z + b.d / 2 + 0.02, w: b.w + 0.12, h: 0.07, d: 0.07, c });
        bandData.push({ x: b.x, y, z: b.z - b.d / 2 - 0.02, w: b.w + 0.12, h: 0.07, d: 0.07, c });
        bandData.push({ x: b.x + b.w / 2 + 0.02, y, z: b.z, w: 0.07, h: 0.07, d: b.d + 0.12, c });
        bandData.push({ x: b.x - b.w / 2 - 0.02, y, z: b.z, w: 0.07, h: 0.07, d: b.d + 0.12, c });
      }
      const bands = addTrimInst(unitBox, new THREE.MeshBasicMaterial({ color: '#ffffff' }), bandData.length);
      bands.castShadow = false;
      bandData.forEach((e, i) => {
        tm.compose(tv.set(e.x, e.y, e.z), tq.identity(), ts.set(e.w, e.h, e.d));
        bands.setMatrixAt(i, tm);
        bands.setColorAt(i, e.c);
      });
      bands.instanceColor!.needsUpdate = true;
    }

    // Which building faces look onto a road (strip or ring).
    interface RoadFace {
      yaw: number;
      nx: number;
      nz: number;
      width: number;
    }
    const ringFaceCache = new Map<number, RoadFace[]>();
    const facesOf = (b: (typeof BUILDINGS)[number], bi: number): RoadFace[] => {
      // Ring faces are computed once per building from the same inputs.
      const cached = ringFaceCache.get(bi);
      if (cached) return cached;
      const out: RoadFace[] = [];
      const faces: Array<{ nx: number; nz: number; yaw: number }> = [
        { nx: 0, nz: 1, yaw: 0 },
        { nx: 0, nz: -1, yaw: Math.PI },
        { nx: 1, nz: 0, yaw: Math.PI / 2 },
        { nx: -1, nz: 0, yaw: -Math.PI / 2 },
      ];
      for (const f of faces) {
        const halfOut = f.nx !== 0 ? b.w / 2 : b.d / 2;
        const fx = b.x + f.nx * halfOut;
        const fz = b.z + f.nz * halfOut;
        let near = false;
        for (const s of ROAD_STRIPS) {
          const alongX = Math.abs(s.x2 - s.x1) > Math.abs(s.z2 - s.z1);
          if (alongX) {
            if (Math.abs(f.nz) < 0.5) continue;
            const minX = Math.min(s.x1, s.x2) - s.w / 2 - 2.4;
            const maxX = Math.max(s.x1, s.x2) + s.w / 2 + 2.4;
            if (fx >= minX && fx <= maxX && Math.abs(fz - s.z1) <= s.w / 2 + 2.6) {
              near = true;
              break;
            }
          } else {
            if (Math.abs(f.nx) < 0.5) continue;
            const minZ = Math.min(s.z1, s.z2) - s.w / 2 - 2.4;
            const maxZ = Math.max(s.z1, s.z2) + s.w / 2 + 2.4;
            if (fz >= minZ && fz <= maxZ && Math.abs(fx - s.x1) <= s.w / 2 + 2.6) {
              near = true;
              break;
            }
          }
        }
        if (!near) {
          for (const r of ROAD_RINGS) {
            const rr = Math.hypot((b.x - r.cx) / r.rx, (b.z - r.cz) / r.rz);
            const dist = Math.abs(rr - 1) * ((r.rx + r.rz) / 2);
            if (dist > 4.6) continue;
            const gx = (b.x - r.cx) / (r.rx * r.rx);
            const gz = (b.z - r.cz) / (r.rz * r.rz);
            const toRoadX = rr > 1 ? -gx : gx;
            const toRoadZ = rr > 1 ? -gz : gz;
            if (Math.abs(toRoadX) >= Math.abs(toRoadZ) && f.nx * Math.sign(toRoadX) > 0.5) {
              near = true;
              break;
            }
            if (Math.abs(toRoadZ) > Math.abs(toRoadX) && f.nz * Math.sign(toRoadZ) > 0.5) {
              near = true;
              break;
            }
          }
        }
        if (near) out.push({ yaw: f.yaw, nx: f.nx, nz: f.nz, width: f.nx !== 0 ? b.d : b.w });
      }
      ringFaceCache.set(bi, out);
      return out;
    };

    // Shop fronts: striped awnings and lit sign boards on road-facing walls.
    const awningSlots: Array<{ x: number; y: number; z: number; yaw: number; width: number; mat: number }> = [];
    const signSlots: Array<{ x: number; y: number; z: number; yaw: number; mat: number }> = [];
    const balconySlots: Array<{ x: number; y: number; z: number; yaw: number; width: number }> = [];
    BUILDINGS.forEach((b, bi) => {
      if (b.h < 3.0) return;
      const halfOut = b.w / 2;
      void halfOut;
      for (const f of facesOf(b, bi)) {
        if (f.width < 2.0) continue;
        const off = f.nx !== 0 ? b.w / 2 : b.d / 2;
        const bx = b.x + f.nx * off;
        const bz = b.z + f.nz * off;
        if (trimRng() < 0.74) {
          const width = Math.min(2.3, Math.max(1.15, f.width - 0.95));
          const y = Math.min(2.66, 0.05 + b.h - 0.82);
          awningSlots.push({ x: bx + f.nx * 0.4, y, z: bz + f.nz * 0.4, yaw: f.yaw, width, mat: trimRng() < 0.5 ? 0 : 1 });
        }
        if (trimRng() < 0.8) {
          const y = Math.min(3.04, 0.05 + b.h - 0.38);
          signSlots.push({ x: bx + f.nx * 0.09, y, z: bz + f.nz * 0.09, yaw: f.yaw, mat: Math.floor(trimRng() * 3) });
        }
        if (b.h >= 6.0 && trimRng() < 0.65) {
          const width = Math.min(1.95, Math.max(1.2, f.width * 0.52));
          const levels = b.h >= 9.5 ? [b.h * 0.52, b.h * 0.76] : [b.h * 0.58];
          for (const ly of levels) {
            if (trimRng() < 0.7) {
              balconySlots.push({ x: bx + f.nx * 0.38, y: 0.05 + ly, z: bz + f.nz * 0.38, yaw: f.yaw, width });
            }
          }
        }
      }
    });
    if (awningSlots.length > 0) {
      const awningColors: Array<[string, string]> =
        zone === 'modern'
          ? [['#8a3f32', '#e6dcc8'], ['#2f5b76', '#e8e2d2']]
          : zone === 'scifi'
            ? [['#1f5f86', '#3fe6ff'], ['#5a2b88', '#ff4fd8']]
            : [['#8a3d2c', '#d8b06a'], ['#3f6a4a', '#d8c890']];
      for (let m = 0; m < 2; m++) {
        const list = awningSlots.filter((a) => a.mat === m);
        if (list.length === 0) continue;
        const mat = new THREE.MeshStandardMaterial({
          map: makeAwningTexture(awningColors[m][0], awningColors[m][1]),
          roughness: 0.85,
          metalness: 0.04,
          emissive: zone === 'scifi' ? awningColors[m][1] : '#000000',
          emissiveIntensity: zone === 'scifi' ? 0.16 : 0,
        });
        const mesh = addTrimInst(new THREE.BoxGeometry(1, 0.09, 0.78), mat, list.length);
        list.forEach((a, i) => {
          tq.setFromAxisAngle(tyUp, a.yaw);
          tm.compose(tv.set(a.x, a.y, a.z), tq, ts.set(a.width, 1, 1));
          mesh.setMatrixAt(i, tm);
        });
      }
    }
    if (signSlots.length > 0) {
      const signColors: Array<[string, string]> =
        zone === 'modern'
          ? [['#2b6b95', '#f0c756'], ['#8a4a2b', '#f0e4c8'], ['#3f6b4a', '#ffd27a']]
          : zone === 'scifi'
            ? [['#3fe6ff', '#ff4fd8'], ['#ffb347', '#3fe6ff'], ['#a56bff', '#36e6c8']]
            : [['#f0c96a', '#9fdf80'], ['#e08a4a', '#f0d27a'], ['#c9d68f', '#d8a04a']];
      for (let m = 0; m < 3; m++) {
        const list = signSlots.filter((s) => s.mat === m);
        if (list.length === 0) continue;
        const tex = makeShopSignTexture(5200 + m * 97 + zone.length * 13, zone, signColors[m][0], signColors[m][1]);
        const mat = new THREE.MeshStandardMaterial({
          map: tex,
          emissiveMap: tex,
          emissive: new THREE.Color('#ffffff'),
          emissiveIntensity: zone === 'scifi' ? 1.5 : 0.55,
          roughness: 0.55,
          metalness: 0.1,
        });
        const mesh = new THREE.InstancedMesh(new THREE.PlaneGeometry(1.72, 0.44), mat, list.length);
        mesh.count = list.length;
        list.forEach((s, i) => {
          tq.setFromAxisAngle(tyUp, s.yaw);
          tm.compose(tv.set(s.x, s.y, s.z), tq, ts.set(1, 1, 1));
          mesh.setMatrixAt(i, tm);
        });
        group.add(mesh);
      }
    }
    if (balconySlots.length > 0) {
      const slabMat = new THREE.MeshStandardMaterial({
        color: zone === 'modern' ? '#b9b2a4' : zone === 'scifi' ? '#2b4661' : '#755a3b',
        roughness: zone === 'scifi' ? 0.45 : 0.85,
        metalness: zone === 'scifi' ? 0.45 : 0.06,
      });
      const railMat = new THREE.MeshStandardMaterial({
        color: zone === 'modern' ? '#30363c' : zone === 'scifi' ? '#46d8f2' : '#3c2e20',
        emissive: zone === 'scifi' ? '#3fe6ff' : '#000000',
        emissiveIntensity: zone === 'scifi' ? 0.9 : 0,
        roughness: 0.5,
        metalness: zone === 'scifi' ? 0.3 : 0.35,
      });
      const slabs = addTrimInst(new THREE.BoxGeometry(1, 0.1, 0.78), slabMat, balconySlots.length);
      const rails = addTrimInst(new THREE.BoxGeometry(1, 0.42, 0.06), railMat, balconySlots.length);
      balconySlots.forEach((s, i) => {
        tq.setFromAxisAngle(tyUp, s.yaw);
        tm.compose(tv.set(s.x, s.y, s.z), tq, ts.set(s.width, 1, 1));
        slabs.setMatrixAt(i, tm);
        tm.compose(
          tv.set(s.x + Math.sin(s.yaw) * 0.36, s.y + 0.25, s.z + Math.cos(s.yaw) * 0.36),
          tq,
          ts.set(s.width, 1, 1),
        );
        rails.setMatrixAt(i, tm);
      });
    }

    // Modern: solar panels and roof access huts. Fantasy: ridge finials.
    if (zone === 'modern') {
      const panels: Array<{ b: (typeof BUILDINGS)[number]; sx: number }> = [];
      const huts: Array<{ b: (typeof BUILDINGS)[number]; c: THREE.Color }> = [];
      BUILDINGS.forEach((b, i) => {
        if (b.w >= 3.1 && b.d >= 3.1 && i % 2 === 0) panels.push({ b, sx: Math.min(1.45, b.w * 0.42) });
        if (i % 5 === 2 && b.h >= 5.5) huts.push({ b, c: new THREE.Color(cfg.body[Math.floor(trimRng() * cfg.body.length)]).multiplyScalar(0.92) });
      });
      if (panels.length > 0) {
        const pMat = new THREE.MeshStandardMaterial({ color: '#1c3a5c', roughness: 0.22, metalness: 0.65 });
        const pMesh = addTrimInst(new THREE.BoxGeometry(1, 0.06, 0.86), pMat, panels.length);
        const pq = new THREE.Quaternion().setFromEuler(new THREE.Euler(-0.34, 0, 0));
        panels.forEach((p, i) => {
          tm.compose(
            tv.set(p.b.x - p.b.w * 0.16, 0.05 + p.b.h + 0.5, p.b.z + p.b.d * 0.12),
            pq,
            ts.set(p.sx, 1, 1),
          );
          pMesh.setMatrixAt(i, tm);
        });
      }
      if (huts.length > 0) {
        const hMat = new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.82, metalness: 0.08 });
        const hMesh = addTrimInst(unitBox, hMat, huts.length);
        huts.forEach((h, i) => {
          tm.compose(tv.set(h.b.x + h.b.w * 0.2, 0.05 + h.b.h + 0.75, h.b.z + h.b.d * 0.18), tq.identity(), ts.set(1.05, 1.15, 1.05));
          hMesh.setMatrixAt(i, tm);
          hMesh.setColorAt(i, h.c);
        });
        hMesh.instanceColor!.needsUpdate = true;
      }
    }
    if (zone === 'fantasy') {
      const finB = BUILDINGS.filter((b) => b.kind !== 'shed');
      if (finB.length > 0) {
        const poleMat = new THREE.MeshStandardMaterial({ color: '#3a2c1d', roughness: 0.75, metalness: 0.25 });
        const ballMat = new THREE.MeshStandardMaterial({ color: '#e6b84a', emissive: '#ffb347', emissiveIntensity: 0.35, roughness: 0.35, metalness: 0.7 });
        const poles = addTrimInst(new THREE.CylinderGeometry(0.04, 0.055, 0.6, 6), poleMat, finB.length);
        const balls = addTrimInst(new THREE.SphereGeometry(0.13, 10, 8), ballMat, finB.length);
        finB.forEach((b, i) => {
          const rh = Math.min(b.w, b.d) * 0.62 + 0.7;
          const topY = 0.05 + b.h + 0.14 + rh;
          tm.compose(tv.set(b.x, topY + 0.18, b.z), tq.identity(), ts.set(1, 1, 1));
          poles.setMatrixAt(i, tm);
          tm.compose(tv.set(b.x, topY + 0.52, b.z), tq.identity(), ts.set(1, 1, 1));
          balls.setMatrixAt(i, tm);
        });
      }
    }
  }

  // ----- Plinths, roofs, parapets, and rooftop clutter -----
  const roofTex = makeRoofTexture(zone);
  roofTex.repeat.set(1, 1);
  const roofMat = new THREE.MeshStandardMaterial({
    map: roofTex,
    color: '#ffffff',
    roughness: 0.82,
    metalness: cfg.roofStyle === 'cone' ? 0.06 : 0.18,
  });
  {
    const plinths = new THREE.InstancedMesh(
      unitBox,
      new THREE.MeshStandardMaterial({ color: zone === 'modern' ? '#55565a' : zone === 'scifi' ? '#0b1728' : '#5f5644', roughness: 0.9, metalness: zone === 'scifi' ? 0.3 : 0.04 }),
      BUILDINGS.length,
    );
    BUILDINGS.forEach((b, i) => {
      m4.compose(v3.set(b.x, 0.1, b.z), q.identity(), s3.set(b.w + 0.22, 0.5, b.d + 0.22));
      plinths.setMatrixAt(i, m4);
    });
    plinths.castShadow = true;
    plinths.receiveShadow = true;
    group.add(plinths);
  }
  if (cfg.roofStyle === 'cone') {
    // Fantasy: overhanging eaves, steep roofs, chimneys.
    const eaves = new THREE.InstancedMesh(
      unitBox,
      new THREE.MeshStandardMaterial({ color: '#5a4630', roughness: 0.88 }),
      BUILDINGS.length,
    );
    BUILDINGS.forEach((b, i) => {
      m4.compose(v3.set(b.x, 0.05 + b.h + 0.06, b.z), q.identity(), s3.set(b.w + 0.5, 0.16, b.d + 0.5));
      eaves.setMatrixAt(i, m4);
    });
    eaves.castShadow = true;
    eaves.receiveShadow = true;
    group.add(eaves);
    const coneGeo = new THREE.ConeGeometry(1, 1, 4);
    coneGeo.rotateY(Math.PI / 4);
    const roofs = new THREE.InstancedMesh(coneGeo, roofMat, BUILDINGS.length);
    BUILDINGS.forEach((b, i) => {
      const rh = Math.min(b.w, b.d) * 0.62 + 0.7;
      m4.compose(v3.set(b.x, 0.05 + b.h + 0.14 + rh / 2, b.z), q.identity(), s3.set(b.w * 0.86, rh, b.d * 0.86));
      roofs.setMatrixAt(i, m4);
      color.set(cfg.roof[Math.floor(rng() * cfg.roof.length)]);
      roofs.setColorAt(i, color);
    });
    roofs.instanceColor!.needsUpdate = true;
    roofs.castShadow = true;
    roofs.receiveShadow = true;
    group.add(roofs);
    const chimneys = BUILDINGS.filter((b) => b.kind !== 'shed');
    if (chimneys.length > 0) {
      const chMesh = new THREE.InstancedMesh(
        unitBox,
        new THREE.MeshStandardMaterial({ color: '#7a6a5a', roughness: 0.9 }),
        chimneys.length,
      );
      chimneys.forEach((b, i) => {
        const rh = Math.min(b.w, b.d) * 0.62 + 0.7;
        m4.compose(v3.set(b.x + b.w * 0.2, 0.05 + b.h + rh * 0.72, b.z - b.d * 0.15), q.identity(), s3.set(0.42, 1.0, 0.42));
        chMesh.setMatrixAt(i, m4);
      });
      chMesh.castShadow = true;
      group.add(chMesh);
    }
  } else {
    // Modern / Sci-fi: flat roof slab, parapet walls, AC units, water tanks.
    const roofs = new THREE.InstancedMesh(unitBox, roofMat, BUILDINGS.length);
    BUILDINGS.forEach((b, i) => {
      m4.compose(v3.set(b.x, 0.05 + b.h + 0.11, b.z), q.identity(), s3.set(b.w + 0.16, 0.22, b.d + 0.16));
      roofs.setMatrixAt(i, m4);
      color.set(cfg.roof[Math.floor(rng() * cfg.roof.length)]);
      roofs.setColorAt(i, color);
    });
    roofs.instanceColor!.needsUpdate = true;
    roofs.castShadow = true;
    roofs.receiveShadow = true;
    group.add(roofs);

    // Parapets: four low walls around each roof edge, tinted like the walls.
    const rims: Array<{ x: number; z: number; w: number; d: number; y: number; c: THREE.Color }> = [];
    BUILDINGS.forEach((b) => {
      const topY = 0.05 + b.h + 0.22;
      const rc = new THREE.Color(cfg.body[Math.floor(rng() * cfg.body.length)]).multiplyScalar(0.82);
      const th = 0.16;
      rims.push({ x: b.x, z: b.z - b.d / 2, w: b.w + 0.16, d: th, y: topY + 0.14, c: rc });
      rims.push({ x: b.x, z: b.z + b.d / 2, w: b.w + 0.16, d: th, y: topY + 0.14, c: rc });
      rims.push({ x: b.x - b.w / 2, z: b.z, w: th, d: b.d + 0.16, y: topY + 0.14, c: rc });
      rims.push({ x: b.x + b.w / 2, z: b.z, w: th, d: b.d + 0.16, y: topY + 0.14, c: rc });
    });
    const parapets = new THREE.InstancedMesh(unitBox, new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.8, metalness: 0.12 }), rims.length);
    rims.forEach((r, i) => {
      m4.compose(v3.set(r.x, r.y, r.z), q.identity(), s3.set(r.w, 0.28, r.d));
      parapets.setMatrixAt(i, m4);
      parapets.setColorAt(i, r.c);
    });
    parapets.instanceColor!.needsUpdate = true;
    parapets.castShadow = true;
    group.add(parapets);

    // Rooftop AC boxes and round water tanks.
    const extras = BUILDINGS.filter((b) => b.kind !== 'shed' && b.h >= 4);
    if (extras.length > 0) {
      const units = new THREE.InstancedMesh(unitBox, roofMat, extras.length);
      extras.forEach((b, i) => {
        const uw = Math.min(1.25, b.w * 0.32);
        const ud = Math.min(1.25, b.d * 0.32);
        m4.compose(
          v3.set(b.x + b.w * 0.14, 0.05 + b.h + 0.22 + 0.3, b.z - b.d * 0.1),
          q.identity(),
          s3.set(uw, 0.6, ud),
        );
        units.setMatrixAt(i, m4);
        color.set(cfg.roof[Math.floor(rng() * cfg.roof.length)]).multiplyScalar(0.9);
        units.setColorAt(i, color);
      });
      units.instanceColor!.needsUpdate = true;
      units.castShadow = true;
      group.add(units);

      const tanks = extras.filter((_, i) => i % 4 === 1);
      if (tanks.length > 0) {
        const tankMesh = new THREE.InstancedMesh(
          new THREE.CylinderGeometry(0.42, 0.42, 0.95, 10),
          new THREE.MeshStandardMaterial({ color: zone === 'scifi' ? '#2a4560' : '#8a7f72', roughness: 0.7, metalness: 0.25 }),
          tanks.length,
        );
        tanks.forEach((b, i) => {
          m4.compose(v3.set(b.x - b.w * 0.18, 0.05 + b.h + 0.22 + 0.62, b.z + b.d * 0.14), q.identity(), s3.set(1, 1, 1));
          tankMesh.setMatrixAt(i, m4);
        });
        tankMesh.castShadow = true;
        group.add(tankMesh);
      }
    }
  }

  // ----- Trees (same spots in all zones) -----
  {
    const trunkGeo = new THREE.CylinderGeometry(0.1, 0.18, 1.5, 7);
    const trunkMat = new THREE.MeshStandardMaterial({ color: zone === 'scifi' ? '#1c3340' : '#5a412c', roughness: 0.9 });
    const trunk = new THREE.InstancedMesh(trunkGeo, trunkMat, TREES.length);
    TREES.forEach((t, i) => {
      m4.compose(v3.set(t.x, 0.045 + 0.75 * t.s, t.z), q.identity(), s3.set(t.s, t.s, t.s));
      trunk.setMatrixAt(i, m4);
    });
    trunk.castShadow = true;
    trunk.receiveShadow = true;
    group.add(trunk);

    if (zone === 'fantasy') {
      // Stacked pine layers.
      const layers: Array<{ y: number; r: number; h: number }> = [
        { y: 1.2, r: 1.08, h: 1.5 },
        { y: 2.05, r: 0.88, h: 1.35 },
        { y: 2.85, r: 0.64, h: 1.18 },
        { y: 3.52, r: 0.38, h: 0.98 },
      ];
      const coneMat = new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.92 });
      const cones = new THREE.InstancedMesh(new THREE.ConeGeometry(1, 1, 8), coneMat, TREES.length * layers.length);
      const greens = ['#2f6a3a', '#3a7a42', '#2a5f38', '#44854a'];
      let idx = 0;
      TREES.forEach((t) => {
        layers.forEach((L) => {
          m4.compose(v3.set(t.x, 0.045 + L.y * t.s, t.z), q.identity(), s3.set(L.r * t.s, L.h * t.s, L.r * t.s));
          cones.setMatrixAt(idx, m4);
          color.set(greens[Math.floor(rng() * greens.length)]);
          cones.setColorAt(idx, color);
          idx++;
        });
      });
      cones.instanceColor!.needsUpdate = true;
      cones.castShadow = true;
      cones.receiveShadow = true;
      group.add(cones);
    } else {
      // Leafy trees: three overlapping blobs per tree, with per-tree green variation.
      const crownMat = new THREE.MeshStandardMaterial({
        color: '#ffffff',
        roughness: 0.88,
        emissive: zone === 'scifi' ? cfg.foliage : '#000000',
        emissiveIntensity: zone === 'scifi' ? 0.22 : 0,
      });
      const blobs = new THREE.InstancedMesh(new THREE.IcosahedronGeometry(1, 1), crownMat, TREES.length * 5);
      const greens =
        zone === 'scifi' ? ['#1f9e86', '#26b394', '#178a7a', '#2bbfa0'] : ['#4d8f48', '#5a9b4f', '#69a55a', '#427d42'];
      let idx = 0;
      TREES.forEach((t) => {
        const parts: Array<[number, number, number, number]> = [
          [0, 2.05, 0, 1.02],
          [-0.62, 1.68, 0.32, 0.72],
          [0.58, 1.78, -0.34, 0.66],
          [0.12, 2.62, 0.1, 0.62],
          [-0.32, 2.32, -0.36, 0.58],
        ];
        parts.forEach(([ox, oy, oz, sc]) => {
          m4.compose(
            v3.set(t.x + ox * t.s, 0.045 + oy * t.s, t.z + oz * t.s),
            q.identity(),
            s3.set(sc * t.s, sc * t.s * 0.92, sc * t.s),
          );
          blobs.setMatrixAt(idx, m4);
          color.set(greens[Math.floor(rng() * greens.length)]);
          blobs.setColorAt(idx, color);
          idx++;
        });
      });
      blobs.instanceColor!.needsUpdate = true;
      blobs.castShadow = true;
      blobs.receiveShadow = true;
      group.add(blobs);
    }
  }

  // ----- Pass 3: park flowers, grass tufts, river reeds and bank rocks -----
  {
    const parkRng = makeRng(6120 + zone.length * 89);
    const parkRect = districtRect('glasshouse-green');
    const flowerSpots: Array<{ x: number; z: number; c: number }> = [];
    const grassSpots: Array<{ x: number; z: number; s: number; yaw: number }> = [];
    const petals =
      zone === 'scifi'
        ? ['#36e6c4', '#ff4fd8', '#ffb347', '#7fe8ff']
        : zone === 'fantasy'
          ? ['#f0c96a', '#e07a5f', '#d8d8a0', '#c9a0dc']
          : ['#e56b8a', '#f0c756', '#e8e4ff', '#f2a65a'];
    let tries = 0;
    while (flowerSpots.length < 64 && tries++ < 700) {
      const x = parkRect.x1 + 1.0 + parkRng() * (parkRect.x2 - parkRect.x1 - 2.0);
      const z = parkRect.z1 + 1.0 + parkRng() * (parkRect.z2 - parkRect.z1 - 2.0);
      if (!canStand(x, z, 0.2)) continue;
      if (Math.hypot(x - LANDMARK_POS.glasshouse.x, z - LANDMARK_POS.glasshouse.z) < 6.9) continue;
      flowerSpots.push({ x, z, c: Math.floor(parkRng() * 4) });
    }
    for (const [cx2, cz2, rad] of [
      [LANDMARK_POS.glasshouse.x, LANDMARK_POS.glasshouse.z, 11],
      [-40, 34, 5],
      [-30, -38, 4],
      [42, 38, 4],
    ] as Array<[number, number, number]>) {
      for (let k = 0; k < 28; k++) {
        const a = parkRng() * Math.PI * 2;
        const rr = Math.sqrt(parkRng()) * rad;
        const x = cx2 + Math.cos(a) * rr;
        const z = cz2 + Math.sin(a) * rr;
        if (!canStand(x, z, 0.2)) continue;
        if (Math.hypot(x - LANDMARK_POS.glasshouse.x, z - LANDMARK_POS.glasshouse.z) < 6.9) continue;
        grassSpots.push({ x, z, s: 0.7 + parkRng() * 0.8, yaw: parkRng() * Math.PI });
        if (parkRng() < 0.45) flowerSpots.push({ x: x + 0.15, z: z + 0.1, c: Math.floor(parkRng() * 4) });
      }
    }
    let guardSpots = 0;
    while (grassSpots.length < 130 && guardSpots++ < 900) {
      const x = parkRect.x1 + 1.0 + parkRng() * (parkRect.x2 - parkRect.x1 - 2.0);
      const z = parkRect.z1 + 1.0 + parkRng() * (parkRect.z2 - parkRect.z1 - 2.0);
      if (!canStand(x, z, 0.2)) continue;
      if (Math.hypot(x - LANDMARK_POS.glasshouse.x, z - LANDMARK_POS.glasshouse.z) < 6.9) continue;
      grassSpots.push({ x, z, s: 0.7 + parkRng() * 0.8, yaw: parkRng() * Math.PI });
    }
    if (grassSpots.length > 0) {
      const grassMat = new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.9 });
      const tufts = new THREE.InstancedMesh(new THREE.ConeGeometry(0.11, 0.5, 5), grassMat, grassSpots.length);
      const greens =
        zone === 'scifi'
          ? ['#1fae86', '#27b596', '#178a7a']
          : zone === 'fantasy'
            ? ['#3a7a40', '#4a8a44', '#2f6a3a']
            : ['#5a9b4f', '#4d8f48', '#6aa85c'];
      grassSpots.forEach((g, i) => {
        q.setFromAxisAngle(new THREE.Vector3(0, 1, 0), g.yaw);
        m4.compose(v3.set(g.x, 0.045 + 0.25 * g.s, g.z), q, s3.set(g.s, g.s, g.s));
        tufts.setMatrixAt(i, m4);
        tufts.setColorAt(i, color.set(greens[i % 3]));
      });
      tufts.instanceColor!.needsUpdate = true;
      tufts.receiveShadow = true;
      group.add(tufts);
    }
    if (flowerSpots.length > 0) {
      const stemMat = new THREE.MeshStandardMaterial({ color: zone === 'scifi' ? '#1c7a6a' : '#417a3c', roughness: 0.9 });
      const petalMat = new THREE.MeshStandardMaterial({
        color: '#ffffff',
        emissive: '#ffffff',
        emissiveIntensity: zone === 'scifi' ? 0.35 : 0.04,
        roughness: 0.7,
      });
      const stems = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.014, 0.02, 0.36, 4), stemMat, flowerSpots.length);
      const heads = new THREE.InstancedMesh(new THREE.SphereGeometry(0.085, 6, 5), petalMat, flowerSpots.length);
      flowerSpots.forEach((f, i) => {
        m4.compose(v3.set(f.x, 0.21, f.z), q.identity(), s3.set(1, 1, 1));
        stems.setMatrixAt(i, m4);
        m4.compose(v3.set(f.x, 0.42, f.z), q.identity(), s3.set(1, 0.8, 1));
        heads.setMatrixAt(i, m4);
        heads.setColorAt(i, color.set(petals[f.c]));
      });
      heads.instanceColor!.needsUpdate = true;
      stems.receiveShadow = true;
      group.add(stems, heads);
    }
    const reedSpots: Array<{ x: number; z: number; h: number; c: number }> = [];
    for (let i = 0; i < 72; i++) {
      const x = -46 + parkRng() * 92;
      if (x > -4.2 && x < 1.4) continue;
      const north = parkRng() < 0.5;
      const z = north ? -2.35 - parkRng() * 0.4 : 8.75 + parkRng() * 0.4;
      reedSpots.push({ x, z, h: 0.7 + parkRng() * 0.9, c: i % 3 });
    }
    if (reedSpots.length > 0) {
      const reedMat = new THREE.MeshStandardMaterial({ color: '#ffffff', roughness: 0.9 });
      const reeds = new THREE.InstancedMesh(new THREE.ConeGeometry(0.06, 1, 4), reedMat, reedSpots.length);
      const reedCols =
        zone === 'scifi'
          ? ['#1fae86', '#27b596', '#147a72']
          : zone === 'fantasy'
            ? ['#5a7a3a', '#6f8f44', '#4a6a32']
            : ['#5a8f48', '#6fa058', '#4a7d40'];
      reedSpots.forEach((r, i) => {
        m4.compose(v3.set(r.x, 0.08 + 0.5 * r.h, r.z), q.identity(), s3.set(1, r.h, 1));
        reeds.setMatrixAt(i, m4);
        reeds.setColorAt(i, color.set(reedCols[r.c]));
      });
      reeds.instanceColor!.needsUpdate = true;
      group.add(reeds);
    }
  }

  // ----- Street lamps / lantern posts: pole, lamp head, glow sprite, and a light pool on the ground -----
  let lampGlowMat: THREE.SpriteMaterial | null = null;
  let poolMat: THREE.MeshBasicMaterial | null = null;
  {
    const postMat = new THREE.MeshStandardMaterial({
      color: zone === 'modern' ? '#2f353d' : zone === 'scifi' ? '#15233a' : '#4a3823',
      roughness: 0.58,
      metalness: zone === 'modern' ? 0.55 : 0.18,
    });
    const glowTex = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)');
    const glowColor = zone === 'modern' ? '#ffd9a0' : zone === 'scifi' ? '#7fe8ff' : '#ffb45c';
    const bulbHdr =
      zone === 'modern'
        ? new THREE.Color(1.25, 1.02, 0.66)
        : zone === 'scifi'
          ? new THREE.Color(0.32, 0.95, 1.15)
          : new THREE.Color(1.35, 0.88, 0.42);
    const poles = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.045, 0.085, 2.9, 8), postMat, LAMP_POSTS.length);
    const heads = new THREE.InstancedMesh(new THREE.BoxGeometry(1, 1, 1), postMat, LAMP_POSTS.length);
    const bands = new THREE.InstancedMesh(new THREE.BoxGeometry(1, 1, 1), postMat, LAMP_POSTS.length);
    const bulbs = new THREE.InstancedMesh(
      new THREE.SphereGeometry(0.11, 10, 8),
      new THREE.MeshBasicMaterial({ color: 0xffffff }),
      LAMP_POSTS.length,
    );
    lampGlowMat = new THREE.SpriteMaterial({
      map: glowTex,
      color: glowColor,
      transparent: true,
      opacity: 0.7,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
    });
    poolMat = new THREE.MeshBasicMaterial({
      map: glowTex,
      color: glowColor,
      transparent: true,
      opacity: 0.4,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
    });
    const poolGeo = new THREE.PlaneGeometry(1, 1);
    LAMP_POSTS.forEach(([x, z], i) => {
      const towardRoad = Math.abs(x + 1.4) < 2.6 ? (x < -1.4 ? 1 : -1) : 1;
      const lx = x + (zone === 'scifi' ? 0 : towardRoad * 0.36);
      const ly = zone === 'scifi' ? 2.92 : zone === 'fantasy' ? 2.5 : 2.72;
      m4.compose(v3.set(x, 0.045 + 1.45, z), q.identity(), s3.set(1, 1, 1));
      poles.setMatrixAt(i, m4);
      if (zone === 'modern') {
        m4.compose(v3.set(x + towardRoad * 0.2, 2.86, z), q.identity(), s3.set(0.44, 0.06, 0.06));
        heads.setMatrixAt(i, m4);
        m4.compose(v3.set(lx, 2.8, z), q.identity(), s3.set(0.26, 0.09, 0.2));
        bands.setMatrixAt(i, m4);
      } else if (zone === 'scifi') {
        m4.compose(v3.set(x, 2.95, z), q.identity(), s3.set(0.07, 0.5, 0.07));
        heads.setMatrixAt(i, m4);
        m4.compose(v3.set(x, 2.7, z), q.identity(), s3.set(0.16, 0.05, 0.16));
        bands.setMatrixAt(i, m4);
      } else {
        m4.compose(v3.set(x + towardRoad * 0.16, 2.78, z), q.identity(), s3.set(0.42, 0.06, 0.06));
        heads.setMatrixAt(i, m4);
        m4.compose(v3.set(lx, 2.66, z), q.identity(), s3.set(0.19, 0.1, 0.19));
        bands.setMatrixAt(i, m4);
      }
      m4.compose(v3.set(lx, ly, z), q.identity(), s3.set(1, 1, 1));
      bulbs.setMatrixAt(i, m4);
      bulbs.setColorAt(i, bulbHdr);
      const sp = new THREE.Sprite(lampGlowMat);
      sp.position.set(lx, ly, z);
      const sc = zone === 'scifi' ? 1.35 : zone === 'fantasy' ? 1.9 : 1.8;
      sp.scale.set(sc, sc, 1);
      group.add(sp);
      const pool = new THREE.Mesh(poolGeo, poolMat);
      pool.rotation.x = -Math.PI / 2;
      pool.position.set(lx, 0.095, z);
      const ps = zone === 'scifi' ? 4.0 : 4.6;
      pool.scale.set(ps, ps, 1);
      pool.renderOrder = 1;
      group.add(pool);
    });
    bulbs.instanceColor!.needsUpdate = true;
    poles.castShadow = true;
    heads.castShadow = true;
    bands.castShadow = true;
    group.add(poles, heads, bulbs, bands);
  }

  // ----- Zone extras -----
  let rainUpdate: ((dt: number) => void) | null = null;
  let rainObject: THREE.LineSegments | null = null;
  let rainMaterial: THREE.LineBasicMaterial | null = null;
  let moteUpdate: ((t: number) => void) | null = null;
  const animUpdaters: Array<(t: number, dt: number, dark: boolean) => void> = [];
  const torches: THREE.PointLight[] = [];

  if (zone === 'scifi') {
    // Rooftop neon strips and antennas
    const neonMat = new THREE.MeshBasicMaterial({ color: 0xffffff });
    const stripsMesh = new THREE.InstancedMesh(unitBox, neonMat, BUILDINGS.length);
    const antennas = BUILDINGS.filter((b) => b.h >= 8);
    const antennaMesh = new THREE.InstancedMesh(unitBox, neonMat, Math.max(1, antennas.length));
    BUILDINGS.forEach((b, i) => {
      m4.compose(v3.set(b.x, 0.05 + b.h + 0.23, b.z + b.d / 2 - 0.12), q.identity(), s3.set(b.w * 0.82, 0.06, 0.08));
      stripsMesh.setMatrixAt(i, m4);
      color.set(NEON[Math.floor(rng() * NEON.length)]).multiplyScalar(1.7);
      stripsMesh.setColorAt(i, color);
    });
    stripsMesh.instanceColor!.needsUpdate = true;
    group.add(stripsMesh);
    antennas.forEach((b, i) => {
      const ah = 1.6 + rng() * 2.2;
      m4.compose(v3.set(b.x - b.w * 0.22, 0.05 + b.h + 0.2 + ah / 2, b.z + b.d * 0.18), q.identity(), s3.set(0.06, ah, 0.06));
      antennaMesh.setMatrixAt(i, m4);
      color.set(NEON[Math.floor(rng() * NEON.length)]).multiplyScalar(1.7);
      antennaMesh.setColorAt(i, color);
    });
    if (antennas.length > 0) {
      antennaMesh.count = antennas.length;
      antennaMesh.instanceColor!.needsUpdate = true;
      group.add(antennaMesh);
    }

    // Neon signs on facades
    const signCandidates = BUILDINGS.filter((b) => b.h >= 4.2);
    signCandidates.forEach((b, i) => {
      if (i % 5 !== 2) return;
      const ca = NEON[Math.floor(rng() * NEON.length)];
      const cb = NEON[Math.floor(rng() * NEON.length)];
      const tex = makeSignTexture(500 + i * 17, ca, cb);
      const sign = new THREE.Mesh(
        new THREE.PlaneGeometry(1.9, 3.2),
        new THREE.MeshBasicMaterial({ map: tex, color: new THREE.Color(1.35, 1.35, 1.35), side: THREE.DoubleSide }),
      );
      const face = i % 3;
      if (face === 0) {
        sign.position.set(b.x + (i % 2 ? 0.7 : -0.7), Math.min(2.4, b.h * 0.62), b.z + b.d / 2 + 0.07);
      } else if (face === 1) {
        sign.position.set(b.x + b.w / 2 + 0.07, Math.min(2.6, b.h * 0.62), b.z + (i % 2 ? 0.6 : -0.6));
        sign.rotation.y = Math.PI / 2;
      } else {
        sign.position.set(b.x + (i % 2 ? 0.7 : -0.7), Math.min(2.4, b.h * 0.62), b.z - b.d / 2 - 0.07);
        sign.rotation.y = Math.PI;
      }
      group.add(sign);
    });

    // Rain
    const drops = 1800;
    const positions = new Float32Array(drops * 6);
    const meta: Array<{ x: number; y: number; z: number; len: number; speed: number }> = [];
    for (let i = 0; i < drops; i++) {
      meta.push({
        x: -88 + rng() * 176,
        y: rng() * 34,
        z: -56 + rng() * 112,
        len: 0.55 + rng() * 0.65,
        speed: 24 + rng() * 16,
      });
    }
    const rainGeo = new THREE.BufferGeometry();
    rainGeo.setAttribute('position', new THREE.BufferAttribute(positions, 3));
    const rainMat = new THREE.LineBasicMaterial({ color: 0xaadfff, transparent: true, opacity: 0.3, depthWrite: false });
    const rain = new THREE.LineSegments(rainGeo, rainMat);
    rain.frustumCulled = false;
    group.add(rain);
    rainObject = rain;
    rainMaterial = rainMat;
    rainUpdate = (dt: number) => {
      for (let i = 0; i < drops; i++) {
        const d = meta[i];
        d.y -= d.speed * dt;
        d.x -= d.speed * 0.16 * dt;
        if (d.y < 0) {
          d.y += 34;
          d.x = -88 + Math.random() * 176;
          d.z = -56 + Math.random() * 112;
        }
        const o = i * 6;
        positions[o] = d.x;
        positions[o + 1] = d.y;
        positions[o + 2] = d.z;
        positions[o + 3] = d.x - 0.12;
        positions[o + 4] = d.y - d.len;
        positions[o + 5] = d.z;
      }
      rainGeo.attributes.position.needsUpdate = true;
    };

    // Cold glow at the Glasshouse and the Tower plaza
    const green = new THREE.PointLight('#37f0c0', 35, 18, 2);
    green.position.set(LANDMARK_POS.glasshouse.x, 2.2, LANDMARK_POS.glasshouse.z);
    group.add(green);
  }

  if (zone === 'fantasy') {
    const spots: Array<[number, number, number]> = [
      [LANDMARK_POS.market.x, 2.6, LANDMARK_POS.market.z + 1.6],
      [LANDMARK_POS.shop.x, 2.6, LANDMARK_POS.shop.z - 2.2],
      [LANDMARK_POS.bridge.x, 2.4, LANDMARK_POS.bridge.z],
      [LANDMARK_POS.glasshouse.x, 2.0, LANDMARK_POS.glasshouse.z - 4.2],
      [LANDMARK_POS.docks.x, 2.4, LANDMARK_POS.docks.z],
      [LANDMARK_POS.harbor.x, 6.5, LANDMARK_POS.harbor.z],
      [LANDMARK_POS.vault.x, 2.4, LANDMARK_POS.vault.z + 3.4],
      [LANDMARK_POS.tower.x, 2.2, LANDMARK_POS.tower.z + 5.6],
    ];
    for (const [x, y, z] of spots) {
      const l = new THREE.PointLight('#ffb45c', 48, 20, 2);
      l.position.set(x, y, z);
      group.add(l);
      torches.push(l);
    }
  }

  // Storm rain for the layers that are dry most of the day (Modern, Fantasy). It stays hidden
  // until the layer's storm window opens (13-evil-lab, 15-solo-tune-capers-1-3).
  if (zone !== 'scifi') {
    const drops = 1700;
    const positions = new Float32Array(drops * 6);
    const meta: Array<{ x: number; y: number; z: number; len: number; speed: number }> = [];
    for (let i = 0; i < drops; i++) {
      meta.push({
        x: -88 + rng() * 176,
        y: rng() * 34,
        z: -56 + rng() * 112,
        len: 0.6 + rng() * 0.7,
        speed: 26 + rng() * 16,
      });
    }
    const rainGeo = new THREE.BufferGeometry();
    rainGeo.setAttribute('position', new THREE.BufferAttribute(positions, 3));
    const rainMat = new THREE.LineBasicMaterial({ color: 0xd7e2f2, transparent: true, opacity: 0.42, depthWrite: false });
    const rain = new THREE.LineSegments(rainGeo, rainMat);
    rain.frustumCulled = false;
    rain.visible = false;
    group.add(rain);
    rainObject = rain;
    rainMaterial = rainMat;
    rainUpdate = (dt: number) => {
      for (let i = 0; i < drops; i++) {
        const d = meta[i];
        d.y -= d.speed * dt;
        d.x -= d.speed * 0.2 * dt;
        if (d.y < 0) {
          d.y += 34;
          d.x = -88 + Math.random() * 176;
          d.z = -56 + Math.random() * 112;
        }
        const o = i * 6;
        positions[o] = d.x;
        positions[o + 1] = d.y;
        positions[o + 2] = d.z;
        positions[o + 3] = d.x - 0.18;
        positions[o + 4] = d.y - d.len;
        positions[o + 5] = d.z;
      }
      rainGeo.attributes.position.needsUpdate = true;
    };
  }

  // ----- Floating motes: fireflies in Fantasy, pollen in Modern -----
  if (zone === 'fantasy' || zone === 'modern') {
    const isFirefly = zone === 'fantasy';
    const count = isFirefly ? 150 : 90;
    const base = new Float32Array(count * 3);
    const phase = new Float32Array(count);
    const pos = new Float32Array(count * 3);
    const centers: Array<[number, number, number, number]> = isFirefly
      ? [
          [LANDMARK_POS.glasshouse.x, LANDMARK_POS.glasshouse.z, 11, 2.4],
          [LANDMARK_POS.market.x, LANDMARK_POS.market.z, 9, 2.2],
          [LANDMARK_POS.docks.x, LANDMARK_POS.docks.z, 8, 2.0],
        ]
      : [
          [LANDMARK_POS.glasshouse.x, LANDMARK_POS.glasshouse.z, 10, 1.8],
          [-1.4, -14, 14, 2.2],
        ];
    const totalW = centers.reduce((a, c) => a + c[2], 0);
    for (let i = 0; i < count; i++) {
      let pick = rng() * totalW;
      let c = centers[0];
      for (const k of centers) {
        if (pick < k[2]) {
          c = k;
          break;
        }
        pick -= k[2];
      }
      const a = rng() * Math.PI * 2;
      const rr = Math.sqrt(rng()) * c[2];
      base[i * 3] = c[0] + Math.cos(a) * rr;
      base[i * 3 + 1] = 0.5 + rng() * c[3];
      base[i * 3 + 2] = c[1] + Math.sin(a) * rr;
      phase[i] = rng() * Math.PI * 2;
    }
    const geo = new THREE.BufferGeometry();
    geo.setAttribute('position', new THREE.BufferAttribute(pos, 3));
    const moteTex = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.35)');
    const mat = new THREE.PointsMaterial({
      map: moteTex,
      color: isFirefly ? '#ffd27a' : '#fff1d6',
      size: isFirefly ? 0.55 : 0.22,
      transparent: true,
      opacity: isFirefly ? 0.9 : 0.35,
      blending: THREE.AdditiveBlending,
      depthWrite: false,
      sizeAttenuation: true,
    });
    const pts = new THREE.Points(geo, mat);
    pts.frustumCulled = false;
    group.add(pts);
    moteUpdate = (t: number) => {
      for (let i = 0; i < count; i++) {
        const ph = phase[i];
        pos[i * 3] = base[i * 3] + Math.sin(t * 0.4 + ph) * 0.9;
        pos[i * 3 + 1] = base[i * 3 + 1] + Math.sin(t * (isFirefly ? 0.9 : 0.5) + ph * 1.7) * (isFirefly ? 0.45 : 0.35);
        pos[i * 3 + 2] = base[i * 3 + 2] + Math.cos(t * 0.33 + ph * 1.3) * 0.9;
      }
      geo.attributes.position.needsUpdate = true;
      if (isFirefly) mat.opacity = 0.72 + Math.sin(t * 1.7) * 0.16;
    };
  }

  // ----- Pass 4: birds, drifting leaves, embers and hover traffic -----
  {
    const lifeRng = makeRng(9500 + zone.length * 67);
    if (zone === 'modern' || zone === 'fantasy') {
      const isFantasy = zone === 'fantasy';
      const count = isFantasy ? 100 : 110;
      const leafTex = makeLeafTexture();
      const leafA = isFantasy ? '#f0c96a' : '#c58a3a';
      const leafB = isFantasy ? '#e07a5f' : '#7fa04a';
      const basePos: Array<{ x: number; y: number; z: number; ph: number; sp: number; sway: number }> = [];
      for (let i = 0; i < count; i++) {
        basePos.push({
          x: -60 + lifeRng() * 120,
          y: 0.6 + lifeRng() * 10,
          z: -45 + lifeRng() * 90,
          ph: lifeRng() * Math.PI * 2,
          sp: 0.45 + lifeRng() * 0.65,
          sway: 1.2 + lifeRng() * 2.2,
        });
      }
      const idxA = basePos.map((_, i) => i).filter((i) => i % 2 === 0);
      const idxB = basePos.map((_, i) => i).filter((i) => i % 2 === 1);
      const makeLeafSet = (color: string, idxs: number[]): THREE.Points => {
        const geo = new THREE.BufferGeometry();
        geo.setAttribute('position', new THREE.BufferAttribute(new Float32Array(idxs.length * 3), 3));
        const mat = new THREE.PointsMaterial({
          map: leafTex,
          color,
          size: 0.36,
          transparent: true,
          opacity: 0.85,
          alphaTest: 0.25,
          depthWrite: false,
          sizeAttenuation: true,
        });
        const pts = new THREE.Points(geo, mat);
        pts.frustumCulled = false;
        group.add(pts);
        return pts;
      };
      const ptsA = makeLeafSet(leafA, idxA);
      const ptsB = makeLeafSet(leafB, idxB);
      animUpdaters.push((t) => {
        const arrA = ptsA.geometry.attributes.position.array as Float32Array;
        const arrB = ptsB.geometry.attributes.position.array as Float32Array;
        for (let k = 0; k < idxA.length; k++) {
          const p0 = basePos[idxA[k]];
          const fall = (t * p0.sp + p0.ph * 2) % 10;
          arrA[k * 3] = p0.x + Math.sin(t * 0.6 + p0.ph) * p0.sway;
          arrA[k * 3 + 1] = 0.4 + ((((p0.y - fall) % 10) + 10) % 10) * 0.85;
          arrA[k * 3 + 2] = p0.z + Math.cos(t * 0.5 + p0.ph) * p0.sway;
        }
        for (let k = 0; k < idxB.length; k++) {
          const p0 = basePos[idxB[k]];
          const fall = (t * p0.sp + p0.ph * 2) % 10;
          arrB[k * 3] = p0.x + Math.sin(t * 0.6 + p0.ph) * p0.sway;
          arrB[k * 3 + 1] = 0.4 + ((((p0.y - fall) % 10) + 10) % 10) * 0.85;
          arrB[k * 3 + 2] = p0.z + Math.cos(t * 0.5 + p0.ph) * p0.sway;
        }
        ptsA.geometry.attributes.position.needsUpdate = true;
        ptsB.geometry.attributes.position.needsUpdate = true;
      });

      // Birds: small flocks circling above the city.
      const isCrow = zone === 'fantasy';
      const birdMat = new THREE.MeshBasicMaterial({ color: isCrow ? '#1c1a18' : '#2a2f36', side: THREE.DoubleSide });
      const wingGeo = new THREE.PlaneGeometry(isCrow ? 0.75 : 0.62, 0.22);
      wingGeo.rotateX(-Math.PI / 2);
      const bodyGeo = new THREE.ConeGeometry(0.08, 0.5, 5);
      bodyGeo.rotateX(Math.PI / 2);
      const nBirds = isCrow ? 6 : 9;
      const birds: Array<{
        g: THREE.Group;
        wl: THREE.Mesh;
        wr: THREE.Mesh;
        cx: number;
        cz: number;
        rx: number;
        rz: number;
        y: number;
        sp: number;
        ph: number;
        flap: number;
      }> = [];
      for (let i = 0; i < nBirds; i++) {
        const g = new THREE.Group();
        const body = new THREE.Mesh(bodyGeo, birdMat);
        const wl = new THREE.Mesh(wingGeo, birdMat);
        const wr = new THREE.Mesh(wingGeo, birdMat);
        wl.position.x = isCrow ? -0.38 : -0.31;
        wr.position.x = isCrow ? 0.38 : 0.31;
        g.add(body, wl, wr);
        birds.push({
          g,
          wl,
          wr,
          cx: -8 + lifeRng() * 22,
          cz: -14 + lifeRng() * 26,
          rx: 16 + lifeRng() * 16,
          rz: 10 + lifeRng() * 10,
          y: (isCrow ? 16 : 20) + lifeRng() * 12,
          sp: (isCrow ? 0.16 : 0.2) + lifeRng() * 0.12,
          ph: lifeRng() * Math.PI * 2,
          flap: 5 + lifeRng() * 4,
        });
        group.add(g);
      }
      animUpdaters.push((t) => {
        for (const b of birds) {
          const a = t * b.sp + b.ph;
          const x = b.cx + Math.cos(a) * b.rx;
          const z = b.cz + Math.sin(a) * b.rz;
          b.g.position.set(x, b.y + Math.sin(t * 0.7 + b.ph) * 1.1, z);
          b.g.rotation.y = Math.atan2(-Math.sin(a) * b.rx, Math.cos(a) * b.rz);
          const f = Math.sin(t * b.flap + b.ph);
          b.wl.rotation.z = 0.25 + f * 0.65;
          b.wr.rotation.z = -0.25 - f * 0.65;
        }
      });
    }
    if (zone === 'fantasy') {
      const emberTex = makeGlowTexture('rgba(255,235,180,1)', 'rgba(255,150,60,0.5)');
      const spots: Array<[number, number, number]> = [
        [LANDMARK_POS.market.x, 2.2, LANDMARK_POS.market.z],
        [LANDMARK_POS.shop.x, 2.4, LANDMARK_POS.shop.z],
        [LANDMARK_POS.docks.x, 2.2, LANDMARK_POS.docks.z],
        [LANDMARK_POS.harbor.x, 6.2, LANDMARK_POS.harbor.z],
        [LANDMARK_POS.vault.x, 2.2, LANDMARK_POS.vault.z + 2.9],
        [LANDMARK_POS.tower.x, 2.2, LANDMARK_POS.tower.z + 2.5],
      ];
      const per = 14;
      const pos = new Float32Array(spots.length * per * 3);
      const seeds: Array<{ x: number; z: number; y0: number; ph: number; sp: number; rad: number }> = [];
      for (const [sx, sy, sz] of spots) {
        for (let k = 0; k < per; k++) {
          seeds.push({
            x: sx + (lifeRng() - 0.5) * 2.2,
            z: sz + (lifeRng() - 0.5) * 2.2,
            y0: sy + lifeRng() * 0.8,
            ph: lifeRng() * Math.PI * 2,
            sp: 0.5 + lifeRng() * 0.9,
            rad: 0.25 + lifeRng() * 0.6,
          });
        }
      }
      const geo = new THREE.BufferGeometry();
      geo.setAttribute('position', new THREE.BufferAttribute(pos, 3));
      const mat = new THREE.PointsMaterial({
        map: emberTex,
        color: '#ffb45c',
        size: 0.32,
        transparent: true,
        opacity: 0.85,
        blending: THREE.AdditiveBlending,
        depthWrite: false,
        sizeAttenuation: true,
      });
      const pts = new THREE.Points(geo, mat);
      pts.frustumCulled = false;
      group.add(pts);
      animUpdaters.push((t) => {
        for (let i = 0; i < seeds.length; i++) {
          const s = seeds[i];
          const rise = ((t * s.sp + s.ph) % 4.5) / 4.5;
          pos[i * 3] = s.x + Math.sin(t * 1.3 + s.ph) * s.rad * (0.4 + rise);
          pos[i * 3 + 1] = s.y0 + rise * 4.2;
          pos[i * 3 + 2] = s.z + Math.cos(t * 1.1 + s.ph) * s.rad * (0.4 + rise);
        }
        geo.attributes.position.needsUpdate = true;
        mat.opacity = 0.72 + Math.sin(t * 2.3) * 0.12;
      });
    }
    if (zone === 'scifi') {
      const hullMat = new THREE.MeshStandardMaterial({
        color: '#1a2f47',
        roughness: 0.35,
        metalness: 0.6,
        emissive: '#112233',
        emissiveIntensity: 0.4,
      });
      const glowTex2 = makeGlowTexture('rgba(255,255,255,1)', 'rgba(255,255,255,0.4)');
      const cars: Array<{ g: THREE.Group; cx: number; cz: number; rx: number; rz: number; y: number; sp: number; ph: number }> = [];
      for (let k = 0; k < 6; k++) {
        const r = ROAD_RINGS[k % 2];
        const g = new THREE.Group();
        const body = new THREE.Mesh(new THREE.CapsuleGeometry(0.16, 0.9, 3, 8), hullMat);
        body.rotation.x = Math.PI / 2;
        const stripe = new THREE.Mesh(
          new THREE.BoxGeometry(0.12, 0.06, 1.15),
          new THREE.MeshBasicMaterial({ color: k % 2 === 0 ? '#3fe6ff' : '#ff4fd8' }),
        );
        const trail = new THREE.Sprite(
          new THREE.SpriteMaterial({
            map: glowTex2,
            color: k % 2 === 0 ? '#3fe6ff' : '#ff4fd8',
            transparent: true,
            opacity: 0.7,
            blending: THREE.AdditiveBlending,
            depthWrite: false,
          }),
        );
        trail.position.z = -0.75;
        trail.scale.set(0.9, 0.7, 1);
        const head = new THREE.Sprite(
          new THREE.SpriteMaterial({
            map: glowTex2,
            color: '#ffffff',
            transparent: true,
            opacity: 0.8,
            blending: THREE.AdditiveBlending,
            depthWrite: false,
          }),
        );
        head.position.z = 0.62;
        head.scale.set(0.45, 0.35, 1);
        g.add(body, stripe, trail, head);
        g.scale.setScalar(1.0 + (k % 3) * 0.15);
        cars.push({
          g,
          cx: r.cx,
          cz: r.cz,
          rx: r.rx + 0.5 + (k % 2) * 0.5,
          rz: r.rz + 0.5 + (k % 2) * 0.3,
          y: 10.5 + (k % 3) * 2.2,
          sp: 0.32 + (k % 3) * 0.06,
          ph: (k / 6) * Math.PI * 2,
        });
        group.add(g);
      }
      animUpdaters.push((t) => {
        for (const c of cars) {
          const a = t * c.sp + c.ph;
          const x = c.cx + Math.cos(a) * c.rx;
          const z = c.cz + Math.sin(a) * c.rz;
          c.g.position.set(x, c.y + Math.sin(t * 1.6 + c.ph) * 0.35, z);
          c.g.rotation.y = Math.atan2(-Math.sin(a) * c.rx, Math.cos(a) * c.rz);
        }
      });
    }
  }

  const landmarks = buildLandmarks(zone);
  group.add(landmarks.group);
  // The Hinge front (clinic / Ward Nine / hospice) at Foundry Row: one footprint, three skins.
  group.add(buildHingeFront(zone));

  // Lamp heads for the puddle mirrors: street lamps plus the fantasy torches.
  {
    const lampVecs = puddleU.uLamps.value;
    let li = 0;
    for (const [x, z] of LAMP_POSTS) {
      if (li >= lampVecs.length) break;
      const towardRoad = Math.abs(x + 1.4) < 2.6 ? (x < -1.4 ? 1 : -1) : 1;
      const lx = x + (zone === 'scifi' ? 0 : towardRoad * 0.36);
      const ly = zone === 'scifi' ? 2.92 : zone === 'fantasy' ? 2.5 : 2.72;
      lampVecs[li++].set(lx, ly, z);
    }
    for (const tch of torches) {
      if (li >= lampVecs.length) break;
      lampVecs[li++].copy(tch.position);
    }
    puddleU.uLampCount.value = li;
    puddleU.uSunDir.value.set(cfg.sunPos[0], cfg.sunPos[1], cfg.sunPos[2]).normalize();
  }

  const atmosphere: ZoneAtmosphere = {
    background: cfg.background,
    fogColor: cfg.fogColor,
    fogDensity: cfg.fogDensity,
    nightBackground: cfg.nightBackground,
    nightFogColor: cfg.nightFogColor,
    exposure: cfg.exposure,
    bloomStrength: cfg.bloomStrength,
    bloomRadius: cfg.bloomRadius,
    bloomThreshold: cfg.bloomThreshold,
    nightExposure: cfg.nightExposure,
    saturation: cfg.saturation,
    contrast: cfg.contrast,
    nightSaturation: cfg.nightSaturation,
    nightContrast: cfg.nightContrast,
    gradeTint: cfg.gradeTint,
    nightGradeTint: cfg.nightGradeTint,
    vignette: cfg.vignette,
    envDay: makeEnvTexture(cfg.skyDay, cfg.sunPos, cfg.ground),
    envNight: makeEnvTexture(cfg.skyNight, cfg.sunPos, cfg.ground),
    envIntensity: cfg.envIntensity,
    nightEnvIntensity: cfg.nightEnvIntensity,
  };

  const tmpColor = new THREE.Color();
  return {
    zone,
    group,
    atmosphere,
    update(timeSec: number, dt: number, dark: boolean, storm = false): void {
      landmarks.update(timeSec);
      const lit = zone === 'scifi' ? cfg.windowLit : dark ? cfg.windowNight : cfg.windowLit;
      for (const m of bodyMats) m.emissiveIntensity = lit;
      const nightSky = dark && zone !== 'scifi';
      const look = nightSky ? cfg.skyNight : cfg.skyDay;
      skyU.uTop.value.set(look.top);
      skyU.uHorizon.value.set(look.horizon);
      skyU.uGlowColor.value.set(look.glowColor);
      skyU.uGlow.value = look.glow;
      skyU.uDiskColor.value.set(look.diskColor);
      skyU.uDiskGlow.value = look.diskGlow;
      skyU.uCloudColor.value.set(look.cloudColor);
      skyU.uCloud.value = look.cloud;
      skyU.uStars.value = look.stars;
      skyU.uTime.value = timeSec;
      // Water: waves, sky reflection, sun glint.
      waterU.uTime.value = timeSec;
      waterU.uSky.value.set(look.horizon).lerp(tmpColor.set(look.top), 0.35);
      waterU.uSunColor.value.set(look.diskColor).multiplyScalar(0.45 + 0.55 * look.diskGlow);
      waterU.uFog.value.setHex(nightSky ? cfg.nightFogColor : cfg.fogColor);
      const wf = nightSky ? 0.45 : 1;
      waterU.uDeep.value.copy(waterBase.deep).multiplyScalar(wf);
      waterU.uShallow.value.copy(waterBase.shallow).multiplyScalar(wf);
      waterU.uGlow.value.copy(waterBase.glow).multiplyScalar(nightSky ? 0.4 : 1);
      // Puddles mirror the same sky look as the dome, plus the lamp heads.
      puddleU.uTime.value = timeSec;
      puddleU.uSkyTop.value.set(look.top);
      puddleU.uSkyHorizon.value.set(look.horizon);
      puddleU.uGlowColor.value.set(look.glowColor);
      puddleU.uGlow.value = look.glow;
      puddleU.uDiskColor.value.set(look.diskColor);
      puddleU.uDiskGlow.value = look.diskGlow;
      puddleU.uStars.value = look.stars;
      puddleU.uFogColor.value.setHex(nightSky ? cfg.nightFogColor : cfg.fogColor);
      puddleU.uFogDensity.value = cfg.fogDensity;
      puddleU.uTint.value.copy(puddleBase).multiplyScalar(nightSky ? 0.5 : 1);
      puddleU.uLampLevel.value = zone === 'scifi' ? 1 : dark ? 1 : zone === 'fantasy' ? 0.22 : 0.1;
      puddleU.uRain.value = zone === 'scifi' ? 1 : storm ? 0.6 : 0;
      // Lamps: bright sprites and ground pools at night (Sci-fi always on).
      if (lampGlowMat && poolMat) {
        const lampLevel = zone === 'scifi' ? 1 : dark ? 1 : zone === 'fantasy' ? 0.22 : 0.1;
        lampGlowMat.opacity = 0.72 * lampLevel;
        poolMat.opacity = 0.46 * lampLevel;
      }
      if (zone === 'modern') {
        sun.intensity = dark ? 0.66 : cfg.sunIntensity;
        sun.color.set(dark ? '#8fa6d8' : cfg.sun);
        hemi.intensity = dark ? 0.82 : cfg.hemiIntensity;
        hemi.color.set(dark ? '#5266a0' : cfg.hemiSky);
      } else if (zone === 'fantasy') {
        sun.intensity = dark ? 0.85 : cfg.sunIntensity;
        sun.color.set(dark ? '#9fb8ff' : cfg.sun);
        hemi.intensity = dark ? 1.0 : cfg.hemiIntensity;
        hemi.color.set(dark ? '#6a7fb4' : cfg.hemiSky);
        for (let i = 0; i < torches.length; i++) {
          const flick = 0.86 + 0.11 * Math.sin(timeSec * 7 + i * 1.9) + 0.05 * Math.sin(timeSec * 13.7 + i * 0.7);
          torches[i].intensity = (dark ? 95 : 50) * flick;
        }
      }
      // Sci-fi has steady rain; a storm window makes any layer's rain heavier.
      if (rainObject) {
        const showRain = zone === 'scifi' || storm;
        rainObject.visible = showRain;
        if (rainMaterial) {
          if (zone === 'scifi') {
            rainMaterial.color.setHex(storm ? 0xcfe6ff : 0xaadfff);
            rainMaterial.opacity = storm ? 0.52 : 0.3;
          } else {
            rainMaterial.opacity = 0.42;
          }
        }
        if (showRain && rainUpdate) rainUpdate(dt);
      }
      if (moteUpdate) moteUpdate(timeSec);
      for (const fn of animUpdaters) fn(timeSec, dt, dark);
    },
  };
}
