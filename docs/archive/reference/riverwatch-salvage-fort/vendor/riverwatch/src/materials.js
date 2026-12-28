import * as THREE from "three";
import { metalTexture, gritTexture, chainlinkTexture } from "./textures.js";

export function makeMaterials() {
  return {
    // baled car shells: instance colour tints the scrap map
    bale: new THREE.MeshStandardMaterial({
      map: metalTexture(7),
      color: 0xffffff,
      metalness: 0.52,
      roughness: 0.62,
    }),
    // glass, tyres, bumpers, roof ribs
    trim: new THREE.MeshStandardMaterial({
      color: 0x24282b,
      metalness: 0.4,
      roughness: 0.42,
    }),
    ground: new THREE.MeshStandardMaterial({
      map: gritTexture(31, 380),
      color: 0xffffff,
      vertexColors: true,
      roughness: 0.97,
      metalness: 0.04,
    }),
    yard: new THREE.MeshStandardMaterial({
      map: gritTexture(53, 0.3),
      color: 0x7b715e,
      roughness: 0.92,
      metalness: 0.06,
    }),
    // compacted hard standing: the muster yard, the ring road and the gate spurs
    track: new THREE.MeshStandardMaterial({
      map: gritTexture(67, 0.5),
      color: 0x474138,
      roughness: 0.96,
      metalness: 0.03,
    }),
    scrap: new THREE.MeshStandardMaterial({
      color: 0x50463a,
      metalness: 0.74,
      roughness: 0.7,
      flatShading: true,
    }),
    tire: new THREE.MeshStandardMaterial({
      color: 0x15161a,
      roughness: 0.92,
      metalness: 0.05,
    }),
    drum: new THREE.MeshStandardMaterial({
      color: 0xffffff,
      map: metalTexture(19),
      metalness: 0.55,
      roughness: 0.66,
    }),
    water: new THREE.MeshStandardMaterial({
      color: 0x232b26,
      roughness: 0.62,
      metalness: 0.02,
      envMapIntensity: 0.16,
    }),
    // bridges, catwalks, crane lattice, lintels
    steel: new THREE.MeshStandardMaterial({
      map: metalTexture(23),
      color: 0x767a7c,
      metalness: 0.62,
      roughness: 0.55,
    }),
    // bunkers, barrier blocks and fence kerbs
    concrete: new THREE.MeshStandardMaterial({
      map: gritTexture(97, 0.7),
      color: 0x86816f,
      roughness: 0.94,
      metalness: 0.03,
    }),
    // chain-link panels: the map is open mesh, so the yard shows through
    chainlink: new THREE.MeshStandardMaterial({
      map: chainlinkTexture(),
      color: 0x8b928e,
      metalness: 0.45,
      roughness: 0.7,
      alphaTest: 0.5,
      side: THREE.DoubleSide,
    }),
    // moat banks and the spoil mounds
    dirt: new THREE.MeshStandardMaterial({
      map: gritTexture(71),
      color: 0x6d6250,
      roughness: 0.98,
      metalness: 0.02,
    }),
    // scrap-and-dirt mounds inside the yard
    mound: new THREE.MeshStandardMaterial({
      map: gritTexture(83),
      color: 0x4a4337,
      roughness: 0.93,
      metalness: 0.28,
      flatShading: true,
    }),
    // box trucks and crane machinery, recoloured per vehicle
    paint: new THREE.MeshStandardMaterial({
      map: metalTexture(11),
      color: 0xffffff,
      metalness: 0.38,
      roughness: 0.66,
    }),
    // flamethrower jets and pilot flames: unlit and additive, so a jet reads as
    // light rather than as a painted cone
    flame: new THREE.MeshBasicMaterial({
      color: 0x832f05,
      blending: THREE.AdditiveBlending,
      transparent: true,
      opacity: 0.42,
      depthWrite: false,
      side: THREE.DoubleSide,
    }),
    flameHot: new THREE.MeshBasicMaterial({
      color: 0xc46a14,
      blending: THREE.AdditiveBlending,
      transparent: true,
      opacity: 0.5,
      depthWrite: false,
      side: THREE.DoubleSide,
    }),
  };
}
