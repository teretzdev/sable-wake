// What makes one Mech look like itself: the legs it walks on, the arms and
// cockpit it has, where its gun hangs, and how it is painted. The six pregens
// each have a spec, and every other Mech gets one from its name, so no two
// frames on the table are the same shape.
import { hashText } from '../engine/core';

export type LegKind = 'biped' | 'reverse' | 'stilt' | 'heavy' | 'quad';
export type ArmKind = 'pair' | 'heavy' | 'single' | 'claw' | 'none';
export type HeadKind = 'visor' | 'dome' | 'box' | 'twin' | 'none';
export type MountKind = 'shoulder' | 'forearm' | 'back' | 'nose' | 'handheld' | 'none';
export type LiveryKind = 'stripe' | 'chevron' | 'hazard' | 'band' | 'none';

export interface MechSpec {
  /** Stable name for the picture cache. */
  id: string;
  legs: LegKind;
  arms: ArmKind;
  head: HeadKind;
  mount: MountKind;
  livery: LiveryKind;
  /** Painted plate, in hex. */
  hull: number;
  accent: number;
  trim: number;
  /** Cockpit light. */
  glow: number;
  /** Body width: 0.8 for a scout, 1.25 for a hauler. */
  build: number;
  /** Body height: 0.95 for a low frame, 1.1 for a tall one. */
  height: number;
  /** A cargo rack on the back. */
  cargo?: boolean;
  /** A whip antenna. */
  antenna?: boolean;
}

/** A plain frame, used when nothing better is known. */
export const DEFAULT_SPEC: MechSpec = {
  id: 'plain',
  legs: 'biped',
  arms: 'pair',
  head: 'visor',
  mount: 'shoulder',
  livery: 'stripe',
  hull: 0x8d9387,
  accent: 0xd2601c,
  trim: 0x2e3531,
  glow: 0x63e0b4,
  build: 1,
  height: 1,
};

/** The six frames in the hangar, each a different machine. */
export const MECH_SPECS: Record<string, MechSpec> = {
  // Atlas: a broad hauler, dome cockpit, one rigging claw, cargo on its back.
  hauler: {
    id: 'atlas',
    legs: 'heavy',
    arms: 'pair',
    head: 'dome',
    mount: 'shoulder',
    livery: 'band',
    hull: 0x8d9387,
    accent: 0xd2601c,
    trim: 0x2e3531,
    glow: 0xffb066,
    build: 1.22,
    height: 1.08,
    cargo: true,
    antenna: true,
  },
  // Gopher: a small scout on reversed knees, one gun arm, a slit visor.
  scout: {
    id: 'gopher',
    legs: 'reverse',
    arms: 'single',
    head: 'visor',
    mount: 'forearm',
    livery: 'chevron',
    hull: 0x9aa79a,
    accent: 0xc2521f,
    trim: 0x333b34,
    glow: 0x63e0b4,
    build: 0.82,
    height: 0.92,
    antenna: true,
  },
  // Brawler: a square brawler with heavy arms, forearm autocannons, hazard paint.
  soldier: {
    id: 'brawler',
    legs: 'biped',
    arms: 'heavy',
    head: 'box',
    mount: 'forearm',
    livery: 'hazard',
    hull: 0x8a8f8c,
    accent: 0xd8401c,
    trim: 0x2b2f2d,
    glow: 0xffc46b,
    build: 1.08,
    height: 1,
  },
  // Mantis: tall and thin, stilt legs, claw hands, twin eyes, a shoulder laser.
  hacker: {
    id: 'mantis',
    legs: 'stilt',
    arms: 'claw',
    head: 'twin',
    mount: 'shoulder',
    livery: 'stripe',
    hull: 0x9fb3bd,
    accent: 0x2fa8c9,
    trim: 0x27333a,
    glow: 0x9be8ff,
    build: 0.86,
    height: 1.14,
    antenna: true,
  },
  // Magpie: a hunched engineer with a mortar over its back and a cream band.
  engineer: {
    id: 'magpie',
    legs: 'biped',
    arms: 'pair',
    head: 'dome',
    mount: 'back',
    livery: 'band',
    hull: 0xb0a087,
    accent: 0xb5346b,
    trim: 0x3a302a,
    glow: 0xffd39a,
    build: 0.98,
    height: 0.96,
    cargo: true,
  },
  // Jackhammer: a low, wide salvager with a mining rig held in both claw arms.
  salvager: {
    id: 'jackhammer',
    legs: 'heavy',
    arms: 'claw',
    head: 'none',
    mount: 'handheld',
    livery: 'chevron',
    hull: 0xb8a04a,
    accent: 0x2c2a26,
    trim: 0x3b352a,
    glow: 0xffd166,
    build: 1.26,
    height: 0.94,
    cargo: true,
  },
};

/** Frames the wastes send against the crew: worn paint, mismatched parts. */
const NPC_SPECS: MechSpec[] = [
  {
    id: 'npc-rust',
    legs: 'biped',
    arms: 'pair',
    head: 'box',
    mount: 'forearm',
    livery: 'hazard',
    hull: 0x8b7764,
    accent: 0xa8311b,
    trim: 0x3a3028,
    glow: 0xe8b53f,
    build: 1.04,
    height: 1,
  },
  {
    id: 'npc-ash',
    legs: 'reverse',
    arms: 'heavy',
    head: 'visor',
    mount: 'shoulder',
    livery: 'chevron',
    hull: 0x7d7a72,
    accent: 0x8f5a22,
    trim: 0x2c2a26,
    glow: 0xe8b53f,
    build: 1.1,
    height: 1.06,
  },
  {
    id: 'npc-tarp',
    legs: 'heavy',
    arms: 'single',
    head: 'twin',
    mount: 'nose',
    livery: 'none',
    hull: 0x6f7466,
    accent: 0x9c4a1e,
    trim: 0x2a2f28,
    glow: 0xff7a3c,
    build: 1.18,
    height: 0.96,
  },
  {
    id: 'npc-scrap',
    legs: 'stilt',
    arms: 'claw',
    head: 'none',
    mount: 'back',
    livery: 'stripe',
    hull: 0x857a63,
    accent: 0x7d2f1c,
    trim: 0x302b22,
    glow: 0xe8b53f,
    build: 0.88,
    height: 1.02,
  },
];

/** The spec for a pregen, by its pilot id. */
export function specForPregen(id: string): MechSpec {
  return MECH_SPECS[id] ?? DEFAULT_SPEC;
}

/** The spec for any Mech name: the six crew frames, or a seeded hostile frame. */
export function mechSpecFor(name: string): MechSpec {
  const n = name.toLowerCase();
  if (/atlas|hauler|mule/.test(n)) return pick(n, 'hauler');
  if (/gopher|scout|runner|scab/.test(n)) return pick(n, 'scout');
  if (/brawler|trooper|soldier/.test(n)) return pick(n, 'soldier');
  if (/mantis|hacker|looter/.test(n)) return pick(n, 'hacker');
  if (/magpie|engineer|wastelander/.test(n)) return pick(n, 'engineer');
  if (/jackhammer|salvager|mining|sentinel|mirrorball/.test(n)) return pick(n, 'salvager');
  return NPC_SPECS[hashText(n) % NPC_SPECS.length];
}

/** A crew frame keeps its paint; a hostile wears the same shape in its own. */
function pick(name: string, id: keyof typeof MECH_SPECS): MechSpec {
  const base = MECH_SPECS[id];
  if (/union|atlas|brawler|gopher|mantis|magpie|jackhammer/.test(name)) return base;
  const worn = NPC_SPECS[hashText(name) % NPC_SPECS.length];
  return { ...worn, legs: base.legs, arms: base.arms, head: base.head, mount: base.mount, build: base.build, height: base.height };
}
