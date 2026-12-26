import * as THREE from 'three';
import './style.css';

// Sable-Wake reference scene (Three.js). A dusk service bay in a scrapyard:
// a box mech on a hazard pad, salvage towers around it, warm key sun and cool fill.
// Procedural art only: geometry, canvas textures, no downloads.

const app = document.querySelector<HTMLDivElement>('#app');
if (!app) throw new Error('Missing #app element');

// ---------------------------------------------------------------- renderer

const renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: 'high-performance' });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.setSize(window.innerWidth, window.innerHeight);
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.12;
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
app.appendChild(renderer.domElement);

const scene = new THREE.Scene();
scene.fog = new THREE.FogExp2(0x5e6c80, 0.012);
scene.background = new THREE.Color(0x18263d);

const camera = new THREE.PerspectiveCamera(46, window.innerWidth / window.innerHeight, 0.1, 400);

// ---------------------------------------------------------------- sky

const skyMat = new THREE.ShaderMaterial({
  side: THREE.BackSide,
  depthWrite: false,
  fog: false,
  uniforms: {
    topColor: { value: new THREE.Color(0x14213a) },
    horizonColor: { value: new THREE.Color(0xc2895a) },
    groundColor: { value: new THREE.Color(0x14171c) },
    sunColor: { value: new THREE.Color(0xffd9a0) },
    sunDir: { value: new THREE.Vector3(0.42, 0.28, -0.86).normalize() },
  },
  vertexShader: /* glsl */ `
    varying vec3 vDir;
    void main() {
      vDir = normalize(position);
      gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0);
    }
  `,
  fragmentShader: /* glsl */ `
    uniform vec3 topColor;
    uniform vec3 horizonColor;
    uniform vec3 groundColor;
    uniform vec3 sunColor;
    uniform vec3 sunDir;
    varying vec3 vDir;

    float hash(vec2 p) {
      p = fract(p * vec2(123.34, 456.21));
      p += dot(p, p + 45.32);
      return fract(p.x * p.y);
    }
    float noise(vec2 p) {
      vec2 i = floor(p);
      vec2 f = fract(p);
      f = f * f * (3.0 - 2.0 * f);
      float a = hash(i);
      float b = hash(i + vec2(1.0, 0.0));
      float c = hash(i + vec2(0.0, 1.0));
      float d = hash(i + vec2(1.0, 1.0));
      return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
    }
    void main() {
      vec3 d = normalize(vDir);
      float up = clamp(d.y, 0.0, 1.0);
      vec3 col = mix(horizonColor, topColor, pow(up, 0.45));
      col = mix(col, groundColor, clamp(-d.y * 4.0, 0.0, 1.0));

      float s = clamp(dot(d, normalize(sunDir)), 0.0, 1.0);
      col += sunColor * pow(s, 1200.0) * 5.0;
      col += sunColor * pow(s, 64.0) * 0.55;
      col += sunColor * pow(s, 8.0) * 0.24;

      // High cloud bands.
      if (d.y > 0.02) {
        vec2 cp = d.xz / (d.y + 0.18) * 1.6 + vec2(1.7, 0.4);
        float clouds = smoothstep(0.48, 0.86, noise(cp * vec2(1.0, 2.6)) * 0.7 + noise(cp * vec2(2.1, 5.2)) * 0.3);
        vec3 cloudCol = mix(topColor * 1.5, sunColor * 1.25, pow(s, 2.0) * 0.85);
        col = mix(col, cloudCol, clouds * smoothstep(0.02, 0.28, d.y) * 0.5);
      }
      // Sparse stars.
      if (d.y > 0.12) {
        vec3 cell = floor(d * 170.0);
        float h = fract(sin(dot(cell, vec3(12.9898, 78.233, 37.719))) * 43758.5453);
        float star = step(0.9975, h);
        col += star * smoothstep(0.12, 0.55, d.y) * vec3(0.85, 0.92, 1.0) * 0.8;
      }
      gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
    }
  `,
});
scene.add(new THREE.Mesh(new THREE.SphereGeometry(260, 32, 16), skyMat));

// ---------------------------------------------------------------- textures

function canvasTexture(size: number, draw: (ctx: CanvasRenderingContext2D, s: number) => void, repeat = 1): THREE.CanvasTexture {
  const canvas = document.createElement('canvas');
  canvas.width = size;
  canvas.height = size;
  const ctx = canvas.getContext('2d');
  if (!ctx) throw new Error('Missing 2D canvas context');
  draw(ctx, size);
  const tex = new THREE.CanvasTexture(canvas);
  tex.colorSpace = THREE.SRGBColorSpace;
  tex.wrapS = THREE.RepeatWrapping;
  tex.wrapT = THREE.RepeatWrapping;
  tex.repeat.set(repeat, repeat);
  tex.anisotropy = 4;
  return tex;
}

function mulberry32(seed: number): () => number {
  let a = seed >>> 0;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

const groundTex = canvasTexture(512, (ctx, s) => {
  const rnd = mulberry32(7);
  ctx.fillStyle = '#232a33';
  ctx.fillRect(0, 0, s, s);
  // Plate seams.
  const cells = 4;
  const step = s / cells;
  for (let y = 0; y < cells; y++) {
    for (let x = 0; x < cells; x++) {
      const tone = 30 + Math.floor(rnd() * 14);
      ctx.fillStyle = `rgb(${tone + 4}, ${tone + 9}, ${tone + 16})`;
      ctx.fillRect(x * step + 3, y * step + 3, step - 6, step - 6);
    }
  }
  // Grime and rust patches.
  for (let i = 0; i < 140; i++) {
    const x = rnd() * s;
    const y = rnd() * s;
    const r = 6 + rnd() * 34;
    const g = ctx.createRadialGradient(x, y, 0, x, y, r);
    const rust = rnd() > 0.7;
    g.addColorStop(0, rust ? 'rgba(122, 74, 42, 0.28)' : 'rgba(10, 12, 15, 0.30)');
    g.addColorStop(1, 'rgba(0, 0, 0, 0)');
    ctx.fillStyle = g;
    ctx.fillRect(x - r, y - r, r * 2, r * 2);
  }
  // Scratches.
  ctx.strokeStyle = 'rgba(190, 200, 210, 0.14)';
  ctx.lineWidth = 1;
  for (let i = 0; i < 60; i++) {
    const x = rnd() * s;
    const y = rnd() * s;
    const len = 8 + rnd() * 30;
    const a = rnd() * Math.PI;
    ctx.beginPath();
    ctx.moveTo(x, y);
    ctx.lineTo(x + Math.cos(a) * len, y + Math.sin(a) * len);
    ctx.stroke();
  }
}, 16);

const hazardTex = canvasTexture(256, (ctx, s) => {
  ctx.fillStyle = '#f2a01a';
  ctx.fillRect(0, 0, s, s);
  ctx.fillStyle = '#191c20';
  const stripe = s / 4;
  for (let i = -4; i < 8; i++) {
    ctx.beginPath();
    ctx.moveTo(i * stripe, 0);
    ctx.lineTo(i * stripe + stripe * 0.5, 0);
    ctx.lineTo(i * stripe + stripe * 0.5 + s, s);
    ctx.lineTo(i * stripe + s, s);
    ctx.closePath();
    ctx.fill();
  }
}, 6);

const windowTex = canvasTexture(256, (ctx, s) => {
  const rnd = mulberry32(21);
  ctx.fillStyle = '#0b0e12';
  ctx.fillRect(0, 0, s, s);
  const cols = 8;
  const rows = 12;
  const cw = s / cols;
  const ch = s / rows;
  for (let y = 0; y < rows; y++) {
    for (let x = 0; x < cols; x++) {
      const lit = rnd();
      if (lit > 0.62) {
        const warm = rnd() > 0.35;
        ctx.fillStyle = warm
          ? `rgba(255, ${170 + Math.floor(rnd() * 50)}, ${80 + Math.floor(rnd() * 40)}, ${0.55 + rnd() * 0.45})`
          : `rgba(120, ${200 + Math.floor(rnd() * 30)}, 255, ${0.35 + rnd() * 0.35})`;
        ctx.fillRect(x * cw + cw * 0.2, y * ch + ch * 0.22, cw * 0.6, ch * 0.5);
      }
    }
  }
});

// ---------------------------------------------------------------- materials

const M = {
  deck: new THREE.MeshStandardMaterial({ map: groundTex, color: 0xb8c2cc, roughness: 0.82, metalness: 0.25 }),
  pad: new THREE.MeshStandardMaterial({ color: 0x2b323b, roughness: 0.6, metalness: 0.45 }),
  hazard: new THREE.MeshStandardMaterial({ map: hazardTex, color: 0xffffff, roughness: 0.5, metalness: 0.2, emissive: 0x2a1400, emissiveIntensity: 0.8 }),
  hull: new THREE.MeshStandardMaterial({ color: 0x8a949e, roughness: 0.48, metalness: 0.55 }),
  hullDark: new THREE.MeshStandardMaterial({ color: 0x3a434d, roughness: 0.55, metalness: 0.6 }),
  frame: new THREE.MeshStandardMaterial({ color: 0x272e36, roughness: 0.5, metalness: 0.7 }),
  rust: new THREE.MeshStandardMaterial({ color: 0x8a522c, roughness: 0.72, metalness: 0.35 }),
  tire: new THREE.MeshStandardMaterial({ color: 0x121417, roughness: 0.9, metalness: 0.05 }),
  amber: new THREE.MeshStandardMaterial({ color: 0xffb347, emissive: 0xff9a1a, emissiveIntensity: 2.4, roughness: 0.4 }),
  teal: new THREE.MeshStandardMaterial({ color: 0x4fc3d9, emissive: 0x1e9fc4, emissiveIntensity: 2.2, roughness: 0.35 }),
  glass: new THREE.MeshStandardMaterial({ color: 0x5ec8ff, emissive: 0x2f9fe0, emissiveIntensity: 2.0, roughness: 0.15, metalness: 0.2 }),
  tower: new THREE.MeshStandardMaterial({ color: 0x1a2028, roughness: 0.85, metalness: 0.2 }),
  windows: new THREE.MeshBasicMaterial({ map: windowTex, color: 0xffffff }),
};

// ---------------------------------------------------------------- lights

const sun = new THREE.DirectionalLight(0xffe6c4, 3.0);
sun.position.set(16, 13, -20);
sun.castShadow = true;
sun.shadow.mapSize.set(2048, 2048);
sun.shadow.camera.near = 1;
sun.shadow.camera.far = 70;
sun.shadow.camera.left = -22;
sun.shadow.camera.right = 22;
sun.shadow.camera.top = 22;
sun.shadow.camera.bottom = -22;
sun.shadow.bias = -0.0005;
sun.shadow.normalBias = 0.03;
sun.target.position.set(0, 2, 0);
scene.add(sun, sun.target);

scene.add(new THREE.HemisphereLight(0x9fbfe6, 0x2e241a, 1.05));

const rim = new THREE.DirectionalLight(0x6fc8ff, 1.1);
rim.position.set(-14, 9, 12);
scene.add(rim);

function pointLight(x: number, y: number, z: number, color: number, intensity: number, distance: number): THREE.PointLight {
  const light = new THREE.PointLight(color, intensity, distance, 1.8);
  light.position.set(x, y, z);
  scene.add(light);
  return light;
}

pointLight(0, 5.0, -2.5, 0xffb45a, 55, 22);
pointLight(5.8, 3.4, 4.6, 0x8fd4ff, 28, 16);
pointLight(-6.4, 3.4, 4.8, 0xffb45a, 34, 18);

// ---------------------------------------------------------------- helpers

function box(w: number, h: number, d: number, mat: THREE.Material, x: number, y: number, z: number, ry = 0, rx = 0): THREE.Mesh {
  const mesh = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat);
  mesh.position.set(x, y, z);
  mesh.rotation.set(rx, ry, 0);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  return mesh;
}

function cyl(radius: number, height: number, mat: THREE.Material, x: number, y: number, z: number, sides = 16): THREE.Mesh {
  const mesh = new THREE.Mesh(new THREE.CylinderGeometry(radius, radius, height, sides), mat);
  mesh.position.set(x, y, z);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  return mesh;
}

// ---------------------------------------------------------------- ground and bay

const ground = new THREE.Mesh(new THREE.PlaneGeometry(160, 160), M.deck);
ground.rotation.x = -Math.PI / 2;
ground.receiveShadow = true;
scene.add(ground);

scene.add(box(11, 0.12, 11, M.pad, 0, 0.06, 0));
const ring = 5.5;
scene.add(box(11.2, 0.14, 0.26, M.hazard, 0, 0.08, ring));
scene.add(box(11.2, 0.14, 0.26, M.hazard, 0, 0.08, -ring));
scene.add(box(0.26, 0.14, 11.2, M.hazard, ring, 0.08, 0));
scene.add(box(0.26, 0.14, 11.2, M.hazard, -ring, 0.08, 0));

// ---------------------------------------------------------------- hero mech

const mech = new THREE.Group();
mech.position.set(0, 0.12, 0);
mech.rotation.y = 0.35;
scene.add(mech);

// Legs and feet.
for (const s of [-1, 1]) {
  mech.add(box(0.78, 2.25, 0.86, M.frame, s * 0.82, 1.25, 0, 0, 0));
  mech.add(box(0.96, 0.42, 1.5, M.hullDark, s * 0.82, 0.23, 0.2));
  mech.add(box(0.84, 0.5, 1.02, M.hull, s * 0.82, 1.42, 0.06));
  mech.add(box(0.94, 0.3, 1.12, M.rust, s * 0.82, 0.72, 0.06));
  // Hydraulic struts.
  mech.add(cyl(0.1, 1.1, M.hull, s * 1.26, 1.15, -0.16, 10));
}
// Hip block.
mech.add(box(2.1, 0.55, 1.15, M.frame, 0, 2.5, 0));
// Chassis and layered chest armor.
mech.add(box(2.9, 1.85, 1.7, M.hull, 0, 3.6, 0));
mech.add(box(2.2, 1.25, 0.24, M.hullDark, 0, 3.6, 0.94));
mech.add(box(1.65, 0.24, 0.3, M.rust, 0, 4.16, 0.92));
mech.add(box(0.5, 0.5, 0.16, M.amber, 0.62, 3.38, 1.04));
mech.add(box(0.5, 0.5, 0.16, M.amber, -0.62, 3.38, 1.04));
// Side vents.
for (let i = 0; i < 3; i++) {
  mech.add(box(0.16, 0.7, 0.9, M.frame, 1.52, 3.15 + i * 0.24, 0));
  mech.add(box(0.16, 0.7, 0.9, M.frame, -1.52, 3.15 + i * 0.24, 0));
}
// Core / cockpit tower.
mech.add(box(1.05, 0.9, 1.05, M.hullDark, 0, 4.75, 0));
mech.add(box(0.72, 0.2, 0.72, M.frame, 0, 5.28, 0));
const visor = box(0.8, 0.2, 0.1, M.glass, 0, 4.8, 0.56);
mech.add(visor);
// Antenna.
mech.add(cyl(0.035, 1.15, M.frame, -0.38, 5.85, -0.1, 6));
mech.add(box(0.16, 0.16, 0.16, M.amber, -0.38, 6.46, -0.1));
// Shoulder pauldrons.
for (const s of [-1, 1]) {
  mech.add(box(0.95, 0.95, 1.35, M.rust, s * 1.95, 4.06, 0));
  mech.add(box(0.9, 0.22, 1.4, M.hullDark, s * 1.95, 4.58, 0));
  mech.add(box(0.16, 0.4, 0.5, M.amber, s * 2.44, 4.05, 0.35));
  // Upper arm and forearm.
  mech.add(box(0.56, 1.15, 0.62, M.frame, s * 2.02, 3.15, 0.1));
  mech.add(box(0.66, 0.55, 0.72, M.hull, s * 2.02, 2.55, 0.1));
  // Weapon: body, barrel and glow muzzle.
  const gun = box(0.42, 0.42, 2.3, M.frame, s * 2.02, 2.42, 1.15);
  mech.add(gun);
  mech.add(box(0.5, 0.5, 0.5, M.hullDark, s * 2.02, 2.42, 0.55));
  const barrel = cyl(0.12, 1.15, M.hullDark, s * 2.02, 2.42, 2.35, 10);
  barrel.rotation.x = Math.PI / 2;
  mech.add(barrel);
  mech.add(box(0.24, 0.24, 0.08, M.amber, s * 2.02, 2.42, 2.96));
}
// Back pack and thruster glow.
mech.add(box(1.7, 1.35, 0.62, M.frame, 0, 3.72, -1.12));
mech.add(box(0.4, 0.4, 0.14, M.teal, -0.5, 3.4, -1.46));
mech.add(box(0.4, 0.4, 0.14, M.teal, 0.5, 3.4, -1.46));

// Contact shadow blob under the mech (cheap grounding).
const blob = new THREE.Mesh(
  new THREE.CircleGeometry(2.4, 32),
  new THREE.MeshBasicMaterial({ color: 0x000000, transparent: true, opacity: 0.32, depthWrite: false }),
);
blob.rotation.x = -Math.PI / 2;
blob.position.y = 0.135;
scene.add(blob);

// ---------------------------------------------------------------- yard props

// Lamp posts around the pad.
for (const [lx, lz] of [[-7.2, -5.2], [7.2, -5.2], [-7.2, 5.6], [7.2, 5.6]] as Array<[number, number]>) {
  scene.add(box(0.26, 4.6, 0.26, M.frame, lx, 2.3, lz));
  scene.add(box(1.0, 0.22, 0.6, M.hullDark, lx, 4.62, lz));
  scene.add(box(0.8, 0.14, 0.42, M.amber, lx, 4.47, lz));
}

// Crates and containers around the bay.
const crates: Array<[number, number, number, number, number, boolean]> = [
  [-6.8, 0.85, 2.6, 1.7, 0.3, true],
  [-7.0, 2.3, 2.6, 1.2, -0.2, false],
  [6.4, 0.8, 3.2, 1.6, 0.5, false],
  [7.6, 0.65, 1.4, 1.3, 0.1, true],
  [-5.2, 0.6, -2.8, 1.2, 0.6, false],
  [6.2, 0.7, -3.1, 1.4, -0.4, true],
  [-9.4, 1.6, -1.6, 3.2, 0.05, false],
  [9.6, 1.35, 4.6, 2.7, -0.1, false],
];
for (const [x, y, z, size, ry, rust] of crates) {
  scene.add(box(size, size, size, rust ? M.rust : M.hullDark, x, y, z, ry));
  scene.add(box(size * 1.04, size * 0.12, size * 1.04, M.frame, x, y + size * 0.32, z, ry));
}

// Oil drums.
for (const [x, z] of [[-8.6, 3.8], [-9.2, 4.7], [8.8, -0.6], [9.6, 0.2]] as Array<[number, number]>) {
  scene.add(cyl(0.46, 1.05, M.rust, x, 0.53, z, 14));
  scene.add(cyl(0.48, 0.1, M.frame, x, 0.95, z, 14));
  scene.add(cyl(0.48, 0.1, M.frame, x, 0.3, z, 14));
}

// Tyre stacks.
for (const [x, z, n] of [[-3.6, 7.4, 3], [4.4, 7.8, 2], [7.8, -6.6, 3]] as Array<[number, number, number]>) {
  for (let i = 0; i < n; i++) scene.add(cyl(0.62, 0.34, M.tire, x, 0.17 + i * 0.34, z, 18));
}

// ---------------------------------------------------------------- skyline towers

const towerRnd = mulberry32(99);
for (let i = 0; i < 18; i++) {
  const a = (i / 18) * Math.PI * 2 + towerRnd() * 0.2;
  const r = 27 + towerRnd() * 22;
  const w = 5 + towerRnd() * 5;
  const d = 5 + towerRnd() * 5;
  const h = 11 + towerRnd() * 26;
  const x = Math.cos(a) * r;
  const z = Math.sin(a) * r;
  const tower = box(w, h, d, M.tower, x, h * 0.5 - 0.2, z, -a);
  scene.add(tower);
  // Lit window strip facing the bay.
  const strip = new THREE.Mesh(new THREE.PlaneGeometry(w * 0.72, h * 0.5), M.windows);
  strip.position.set(x - Math.cos(a) * (d * 0.5 + 0.06) * 0, h * 0.62, z);
  strip.lookAt(0, h * 0.62, 0);
  strip.position.addScaledVector(strip.position.clone().setY(0).normalize(), d * 0.5 + 0.08);
  scene.add(strip);
  // Roof beacon.
  if (i % 3 === 0) scene.add(box(0.5, 0.5, 0.5, M.amber, x, h + 0.3, z));
}

// Gantry crane arm in the distance.
scene.add(box(1.6, 30, 1.6, M.tower, -24, 15, -22));
scene.add(box(24, 1.1, 1.1, M.tower, -14, 27, -22, 0, 0.12));
scene.add(box(0.8, 0.8, 0.8, M.amber, -3, 29.0, -22));

// ---------------------------------------------------------------- dust particles

const dustCount = 420;
const dustPos = new Float32Array(dustCount * 3);
const dustRnd = mulberry32(42);
for (let i = 0; i < dustCount; i++) {
  dustPos[i * 3] = (dustRnd() - 0.5) * 36;
  dustPos[i * 3 + 1] = dustRnd() * 12;
  dustPos[i * 3 + 2] = (dustRnd() - 0.5) * 36;
}
const dustGeo = new THREE.BufferGeometry();
dustGeo.setAttribute('position', new THREE.BufferAttribute(dustPos, 3));
const dust = new THREE.Points(
  dustGeo,
  new THREE.PointsMaterial({ color: 0xffd9a0, size: 0.06, transparent: true, opacity: 0.42, depthWrite: false, blending: THREE.AdditiveBlending }),
);
scene.add(dust);

// ---------------------------------------------------------------- loop

function fitCamera(): void {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
}
window.addEventListener('resize', fitCamera);
fitCamera();

const clock = new THREE.Clock();
const basePos = new THREE.Vector3(0, 2.6, 0);
const amberBase = 2.4;

renderer.setAnimationLoop(() => {
  const dt = Math.min(clock.getDelta(), 0.05);
  const t = clock.elapsedTime;

  const angle = t * 0.11 + 0.5;
  const radius = 11.5 + Math.sin(t * 0.17) * 0.8;
  camera.position.set(Math.sin(angle) * radius, 4.4 + Math.sin(t * 0.23) * 0.35, Math.cos(angle) * radius);
  camera.lookAt(basePos);

  // Visor and muzzle pulse, dust drift.
  const pulse = amberBase + Math.sin(t * 2.2) * 0.5;
  M.amber.emissiveIntensity = pulse;
  (visor.material as THREE.MeshStandardMaterial).emissiveIntensity = 1.8 + Math.sin(t * 1.7) * 0.35;
  dust.rotation.y += dt * 0.012;
  dust.position.y = Math.sin(t * 0.2) * 0.25;

  renderer.render(scene, camera);
});
