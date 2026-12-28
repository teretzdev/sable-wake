import * as THREE from "three";
import {
  metalTexture,
  dirtTexture,
  gritTexture,
  awningTexture,
  plankTexture,
  blacklightTexture,
  circusTexture,
  harlequinTexture,
  clownFaceTexture,
  spookyTexture,
  klownTexture,
  klownSuitTexture,
  cocoonTexture,
  darkHarlequinTexture,
  neonTentTexture,
  signTexture,
  facadeTexture,
  rustTexture,
  armourTexture,
  posterTexture,
  ragTexture,
  sawdustTexture,
  cartoonCityTexture,
  doodleTexture,
  checkerTexture,
  cartoonPanelTexture,
  vortexTexture,
  psycheTexture,
} from "./textures.js";

/**
 * Bare bulbs on a slow chase: a shared clock moves a brightness wave through
 * every bulb by where it sits in the yard, so the strings light in turn.
 */
function chaseLamp(material, clock) {
  material.onBeforeCompile = (shader) => {
    shader.uniforms.uChaseTime = clock;
    shader.vertexShader = shader.vertexShader
      .replace("#include <common>", "#include <common>\nvarying vec3 vChaseWorld;")
      .replace(
        "#include <project_vertex>",
        "#include <project_vertex>\n\tvChaseWorld = (modelMatrix * vec4(transformed, 1.0)).xyz;",
      );
    shader.fragmentShader = shader.fragmentShader
      .replace(
        "#include <common>",
        "#include <common>\nuniform float uChaseTime;\nvarying vec3 vChaseWorld;",
      )
      .replace(
        "#include <color_fragment>",
        `#include <color_fragment>
	{
		float wave = sin(uChaseTime - dot(vChaseWorld, vec3(1.7, 0.7, 2.1)));
		float pulse = mix(0.3, 1.0, smoothstep(-0.15, 0.55, wave));
		diffuseColor.rgb *= pulse;
	}`,
      );
  };
  material.customProgramCacheKey = () => "chase-lamp";
  return material;
}

/** The Grand Top roof: the vortex print tiled six times round the cone. */
function grandRoofMaterial() {
  const map = vortexTexture(131);
  map.repeat.set(6, 1);
  return new THREE.MeshStandardMaterial({
    map,
    roughness: 0.84,
    metalness: 0.02,
    side: THREE.DoubleSide,
  });
}

export function makeMaterials() {
  const chaseClock = { value: 0 };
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
    // striped awning canvas over the stalls and the crooked midway
    canvas: new THREE.MeshStandardMaterial({
      map: awningTexture(5),
      color: 0xffffff,
      roughness: 0.9,
      metalness: 0.0,
      side: THREE.DoubleSide,
    }),
    // rough sawn boards: counters, stalls, floors, sign posts
    wood: new THREE.MeshStandardMaterial({
      map: plankTexture(17),
      color: 0xcbb99c,
      roughness: 0.95,
      metalness: 0.02,
    }),
    // candy stripes for the Crooked House walls and the standing tents
    candy: new THREE.MeshStandardMaterial({
      map: circusTexture(13),
      roughness: 0.84,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    // harlequin diamonds: the house floor, the tower and its sign plates
    harlequin: new THREE.MeshStandardMaterial({
      map: harlequinTexture(17),
      roughness: 0.8,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    // gloss paint for the trim, the slide and the clown face, tinted per part
    satin: new THREE.MeshStandardMaterial({
      color: 0xffffff,
      roughness: 0.46,
      metalness: 0.06,
    }),
    // chalked and painted boards for the odds wall and the sign plates
    board: new THREE.MeshStandardMaterial({
      color: 0xa89a80,
      roughness: 0.9,
      metalness: 0.03,
    }),
    // funhouse mirrors: polished steel, no image, but it catches the sky
    mirror: new THREE.MeshStandardMaterial({
      color: 0xbcc6c9,
      metalness: 1.0,
      roughness: 0.07,
      envMapIntensity: 2.0,
    }),
    // bare bulbs on the midway strings and the stall lamps, on the chase
    lamp: chaseLamp(new THREE.MeshBasicMaterial({ color: 0xffb066 }), chaseClock),
    // UV paint on board: the funhouse murals stay bright in any light
    blacklight: new THREE.MeshBasicMaterial({
      map: blacklightTexture(9),
      color: 0xffffff,
      side: THREE.DoubleSide,
    }),
    // neon tube colours for the big top door, the tunnel rings and the bridge
    neonPink: new THREE.MeshBasicMaterial({ color: 0xff2fb4 }),
    neonCyan: new THREE.MeshBasicMaterial({ color: 0x2ee6ff }),
    // spooky blacklight boards: a blacklit clown face, and bone on black
    uvFace: new THREE.MeshBasicMaterial({ map: clownFaceTexture(21), side: THREE.DoubleSide }),
    uvSpook: new THREE.MeshBasicMaterial({ map: spookyTexture(23), side: THREE.DoubleSide }),
    // UV paint bought by the tin: the clowns, the drips and the brows
    uvPink: new THREE.MeshBasicMaterial({ color: 0xff3ec8 }),
    uvCyan: new THREE.MeshBasicMaterial({ color: 0x3ef2ff }),
    uvLime: new THREE.MeshBasicMaterial({ color: 0xa6ff3d }),
    uvViolet: new THREE.MeshBasicMaterial({ color: 0x9b5bff }),
    uvOrange: new THREE.MeshBasicMaterial({ color: 0xff9a2e }),
    uvBone: new THREE.MeshBasicMaterial({ color: 0xf3eaff }),
    // the suit of a clown: near black, so only the paint on it glows
    uvDark: new THREE.MeshBasicMaterial({ color: 0x241039 }),
    // klown posters and suits: the pale face on black, and striped cloth
    klownBoard: new THREE.MeshBasicMaterial({ map: klownTexture(29), side: THREE.DoubleSide }),
    klownSuit: new THREE.MeshStandardMaterial({
      map: klownSuitTexture(31),
      roughness: 0.92,
      metalness: 0.02,
    }),
    // spun-sugar cocoons, unlit so they glow in the dark
    cocoon: new THREE.MeshBasicMaterial({ map: cocoonTexture(37) }),
    // the Crooked House front, repainted black with neon checks
    darkHarlequin: new THREE.MeshStandardMaterial({
      map: darkHarlequinTexture(41),
      roughness: 0.86,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    // night stripes on the Crooked House roof: the candy cloth in the dark
    nightStripe: new THREE.MeshStandardMaterial({
      map: circusTexture(13),
      color: 0x4b3563,
      roughness: 0.9,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    nightStripePale: new THREE.MeshStandardMaterial({
      map: circusTexture(13),
      color: 0x8a7d9c,
      roughness: 0.9,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    // the big carnival tents: neon stripes on black, one bright and one dim
    neonTent: new THREE.MeshStandardMaterial({
      map: neonTentTexture(43),
      roughness: 0.88,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    neonTentDim: new THREE.MeshStandardMaterial({
      map: neonTentTexture(43),
      color: 0x9a86c0,
      roughness: 0.9,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    // the Grand Top over the bowl: vortex cloth outside, a blacklit neon
    // lining inside with an eye at the peak, and a name board on its rim
    grandRoof: grandRoofMaterial(),
    psyche: new THREE.MeshBasicMaterial({
      map: psycheTexture(133),
      side: THREE.BackSide,
    }),
    signGrand: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "THE GRAND TOP", sub: "ALL UNDER ONE ROOF", colour: "#ff2fb4", icon: "eye", seed: 135 }),
      side: THREE.DoubleSide,
    }),
    // blacklight signs: painted words on black, unlit so they glow
    signCarnival: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "DARK CARNIVAL", sub: "NO REFUNDS", colour: "#ff2fb4", icon: "skull", seed: 61 }),
      side: THREE.DoubleSide,
    }),
    signFunhouse: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "FUNHOUSE", sub: "KLOWNS INSIDE", colour: "#22e6ff", icon: "arrow", seed: 62 }),
      side: THREE.DoubleSide,
    }),
    signFreaks: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "FREAKS", sub: "ONE TICKET", colour: "#9dff3d", icon: "eye", seed: 63 }),
      side: THREE.DoubleSide,
    }),
    signHatchet: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "HATCHET", sub: "RIDE IT", colour: "#ffb02e", icon: "hatchet", seed: 64 }),
      side: THREE.DoubleSide,
    }),
    // the cartoon corner: flat paint, heavy black line, doodle cards and a
    // checkerboard floor, in the bright ink of Cool World
    cartoonCity: new THREE.MeshStandardMaterial({
      map: cartoonCityTexture(91),
      roughness: 0.92,
      metalness: 0.0,
      side: THREE.DoubleSide,
    }),
    doodle: new THREE.MeshBasicMaterial({ map: doodleTexture(93), side: THREE.DoubleSide }),
    doodleB: new THREE.MeshBasicMaterial({ map: doodleTexture(94), side: THREE.DoubleSide }),
    doodleC: new THREE.MeshBasicMaterial({ map: doodleTexture(95), side: THREE.DoubleSide }),
    checker: new THREE.MeshStandardMaterial({
      map: checkerTexture(95),
      roughness: 0.9,
      metalness: 0.0,
    }),
    cartoonPanel: new THREE.MeshStandardMaterial({
      map: cartoonPanelTexture(97),
      roughness: 0.85,
      metalness: 0.0,
      side: THREE.DoubleSide,
    }),
    signCool: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "COOL WORLD", sub: "DOODLES ONLY", colour: "#ff2fa0", icon: "eye", seed: 68 }),
      side: THREE.DoubleSide,
    }),
    // the three big rides shout their names in paint
    signWheel: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "BIG WHEEL", sub: "RIDE IT", colour: "#22e6ff", icon: "arrow", seed: 65 }),
      side: THREE.DoubleSide,
    }),
    signHelter: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "HELTER SKELTER", sub: "ONE WAY DOWN", colour: "#ff2fb4", icon: "arrow", seed: 66 }),
      side: THREE.DoubleSide,
    }),
    signLocal: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "LOCAL SERVICE", sub: "ALL ROUND THE RING", colour: "#22e6ff", icon: "arrow", seed: 69 }),
      side: THREE.DoubleSide,
    }),
    // the walkway is shut, and this says why: take the line instead
    signShut: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "NO WAY ROUND", sub: "TAKE THE SLIDE", colour: "#ffb02e", icon: "hatchet", seed: 75 }),
      side: THREE.DoubleSide,
    }),
    // one board for each stop on the line, so the service calls by name
    signStops: [
      { title: "CARNIVAL", sub: "SLIDE STOP", colour: "#9dff3d" },
      { title: "FAIR", sub: "SLIDE STOP", colour: "#22e6ff" },
      { title: "FUNHOUSE", sub: "SLIDE STOP", colour: "#ff2fb4" },
      { title: "GATE", sub: "SLIDE STOP", colour: "#ffb02e" },
    ].map(
      (s, i) =>
        new THREE.MeshBasicMaterial({
          map: signTexture({ ...s, icon: "arrow", seed: 70 + i, wide: false }),
          side: THREE.DoubleSide,
        }),
    ),
    signWall: new THREE.MeshBasicMaterial({
      map: signTexture({ title: "WALL OF DEATH", sub: "NO BRAKES", colour: "#ffb02e", icon: "skull", seed: 67 }),
      side: THREE.DoubleSide,
    }),
    // fake fronts: painted board with neon windows
    facade: new THREE.MeshStandardMaterial({
      map: facadeTexture(57),
      roughness: 0.92,
      metalness: 0.03,
      side: THREE.DoubleSide,
    }),
    // rusted hulls for the wreck belt, and bolted plate for what still drives
    rustPlate: new THREE.MeshStandardMaterial({
      map: rustTexture(71),
      color: 0xffffff,
      metalness: 0.4,
      roughness: 0.86,
    }),
    armourPlate: new THREE.MeshStandardMaterial({
      map: armourTexture(73),
      color: 0xffffff,
      metalness: 0.62,
      roughness: 0.62,
    }),
    // walls of pasted show bills, and dyed rag for pennants and bunting
    poster: new THREE.MeshStandardMaterial({
      map: posterTexture(77),
      roughness: 0.9,
      metalness: 0.02,
      side: THREE.DoubleSide,
    }),
    rag: new THREE.MeshStandardMaterial({
      map: ragTexture(79),
      roughness: 0.97,
      metalness: 0.0,
      side: THREE.DoubleSide,
    }),
    // the sawdust floor under the tents
    sawdust: new THREE.MeshStandardMaterial({
      map: sawdustTexture(83),
      roughness: 1.0,
      metalness: 0.0,
    }),
    // the blacklight canopy: near-black canvas and a near-black floor, so the
    // UV paint on them is the only bright thing in the shade
    nightCanvas: new THREE.MeshStandardMaterial({
      color: 0x0d0718,
      roughness: 0.97,
      metalness: 0.0,
      side: THREE.DoubleSide,
    }),
    nightFloor: new THREE.MeshStandardMaterial({
      color: 0x090512,
      roughness: 1.0,
      metalness: 0.0,
    }),
    // the violet tube in a blacklight hood, and the haze under it
    uvLamp: chaseLamp(new THREE.MeshBasicMaterial({ color: 0xc79bff }), chaseClock),
    uvGlow: new THREE.MeshBasicMaterial({
      color: 0x8a3cff,
      blending: THREE.AdditiveBlending,
      transparent: true,
      opacity: 0.24,
      depthWrite: false,
      side: THREE.DoubleSide,
    }),
    // tarps, banners and loose cloth
    cloth: new THREE.MeshStandardMaterial({
      color: 0x8a7d64,
      roughness: 0.95,
      metalness: 0.0,
      side: THREE.DoubleSide,
    }),
    // flamethrower jets and pilot flames: unlit colour so they glow in any viewer
    // unlit and additive, so a jet reads as light rather than as a painted cone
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
    // the clock the lamp materials read for their chase, driven by Motion
    chase: chaseClock,
  };
}
