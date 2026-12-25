import * as THREE from 'three';
import './style.css';

// Starter scene for the Breachline repo. It shows the one-town, three-layer idea and nothing more.
// Replace it with the real town in TASKS.md (T10–T15).

const app = document.querySelector<HTMLDivElement>('#app');
if (!app) throw new Error('Missing #app element');

const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.setSize(window.innerWidth, window.innerHeight);
app.appendChild(renderer.domElement);

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x10151c);
scene.fog = new THREE.Fog(0x10151c, 24, 52);

const camera = new THREE.PerspectiveCamera(50, window.innerWidth / window.innerHeight, 0.1, 120);
camera.position.set(0, 9, 16);
camera.lookAt(0, 2, 0);

const sun = new THREE.DirectionalLight(0xffe8c2, 2);
sun.position.set(6, 14, 5);
scene.add(sun, new THREE.HemisphereLight(0x9fb6d0, 0x1c1a18, 0.9));

const ground = new THREE.Mesh(
  new THREE.PlaneGeometry(60, 60),
  new THREE.MeshStandardMaterial({ color: 0x262d36, roughness: 0.95 }),
);
ground.rotation.x = -Math.PI / 2;
scene.add(ground);
scene.add(new THREE.GridHelper(60, 30, 0x3d4754, 0x222932));

// One town, three layer skins: Grayhaven (Modern), Neon Grid (Sci-fi), Marrowhold (Fantasy).
const layers = [
  { color: 0x8fa3b8, x: -7, height: 3.2 },
  { color: 0x27d3f5, x: 0, height: 5.4 },
  { color: 0xd8a24a, x: 7, height: 4.2 },
];
for (const layer of layers) {
  const block = new THREE.Mesh(
    new THREE.BoxGeometry(2.6, layer.height, 2.6),
    new THREE.MeshStandardMaterial({ color: layer.color, roughness: 0.55, metalness: 0.1 }),
  );
  block.position.set(layer.x, layer.height / 2, 0);
  scene.add(block);
}

window.addEventListener('resize', () => {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
});

const clock = new THREE.Clock();
renderer.setAnimationLoop(() => {
  const t = clock.getElapsedTime() * 0.12;
  camera.position.set(Math.sin(t) * 16, 9, Math.cos(t) * 16);
  camera.lookAt(0, 2, 0);
  renderer.render(scene, camera);
});
