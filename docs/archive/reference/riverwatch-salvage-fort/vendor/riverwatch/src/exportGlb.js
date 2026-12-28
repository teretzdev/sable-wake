import * as THREE from "three";
import { GLTFExporter } from "three/addons/exporters/GLTFExporter.js";
import { buildSite } from "./buildScene.js";
import { buildLevelData } from "./levelData.js";

const status = document.getElementById("status");
const log = document.getElementById("log");

function say(text) {
  if (status) status.textContent = text;
}

function note(text) {
  if (log) log.textContent += (log.textContent ? "\n" : "") + text;
}

/**
 * EXT_mesh_gpu_instancing has no per-instance colour, so a bale wall exported
 * straight from the live scene would lose its paint. Re-pack every coloured
 * InstancedMesh into one mesh per colour, with the colour on the material.
 */
export function splitInstanceColours(root) {
  const coloured = [];
  root.traverse((o) => {
    if (o.isInstancedMesh && o.instanceColor) coloured.push(o);
  });

  const matrix = new THREE.Matrix4();
  for (const mesh of coloured) {
    const groups = new Map();
    for (let i = 0; i < mesh.count; i++) {
      const colour = new THREE.Color().fromBufferAttribute(mesh.instanceColor, i);
      const key = colour.getHexString();
      if (!groups.has(key)) groups.set(key, []);
      groups.get(key).push(i);
    }
    for (const [hex, indices] of groups) {
      const material = mesh.material.clone();
      material.color = new THREE.Color(`#${hex}`);
      const group = new THREE.InstancedMesh(mesh.geometry, material, indices.length);
      indices.forEach((index, k) => {
        mesh.getMatrixAt(index, matrix);
        group.setMatrixAt(k, matrix);
      });
      group.instanceMatrix.needsUpdate = true;
      group.name = `${mesh.name}-${hex}`;
      group.castShadow = true;
      group.receiveShadow = true;
      mesh.parent.add(group);
    }
    mesh.parent.remove(mesh);
  }
  return coloured.length;
}

/** Build the yard, bake the instance colours and download a GLB. */
export function exportSiteGlb({
  groundSize = 240,
  filename = "riverwatch-junkyard.glb",
  variant = "base",
} = {}) {
  return new Promise((resolve, reject) => {
    const { root, field, motion } = buildSite({ groundSize, variant });
    const split = splitInstanceColours(root);
    // bake the same loop the live scene plays, so the GLB animates anywhere
    const clip = motion.loopClip();
    const animations = clip ? [clip] : [];

    // a GLB is often opened without an environment map, and a metallic
    // material with nothing to reflect renders black: keep the scrap only
    // lightly metallic so it reads anywhere
    root.traverse((o) => {
      if (!o.material) return;
      const list = Array.isArray(o.material) ? o.material : [o.material];
      for (const material of list) {
        if (material.metalness > 0.3) {
          material.metalness = 0.22;
          material.roughness = Math.max(material.roughness, 0.7);
        }
      }
    });
    note(
      `${field.count} bales · ${split} instanced meshes re-packed by colour · ` +
        `${animations.length ? animations[0].tracks.length : 0} animated channels`,
    );
    say("exporting…");

    new GLTFExporter().parse(
      root,
      (result) => {
        const blob = new Blob([result], { type: "model/gltf-binary" });
        const url = URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        link.remove();
        const size = blob.size;
        say(`exported ${(size / 1048576).toFixed(2)} MB`);
        note("ready");
        resolve({ size, blob });
      },
      (error) => {
        say("export failed");
        note(String(error && error.message ? error.message : error));
        reject(error);
      },
      { binary: true, animations },
    );
  });
}

/** Write the level data out as a JSON file, next to the GLBs. */
function exportLevelJson(variant) {
  const { root } = buildSite({ variant });
  const data = buildLevelData(root, { variant });
  const blob = new Blob([JSON.stringify(data, null, 2)], { type: "application/json" });
  const url = URL.createObjectURL(blob);
  const link = document.createElement("a");
  const filename = variant === "war" ? "riverwatch-warparty-level.json" : "riverwatch-level.json";
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  link.remove();
  say(`wrote ${filename} (${(blob.size / 1024).toFixed(1)} kB)`);
  note(`${data.objects.length} placements · ${data.wall.corners.length} corners`);
}

if (status) {
  const params = new URLSearchParams(location.search);
  const WAR = params.get("variant") === "war";
  if (params.has("level")) {
    try {
      exportLevelJson(WAR ? "war" : "base");
      window.__exportDone = true;
    } catch (error) {
      window.__exportError = String(error);
    }
  } else {
    exportSiteGlb({
      variant: WAR ? "war" : "base",
      filename: WAR ? "riverwatch-warparty.glb" : "riverwatch-junkyard.glb",
    })
      .then(() => {
        window.__exportDone = true;
      })
      .catch((error) => {
        window.__exportError = String(error);
      });
  }
}
