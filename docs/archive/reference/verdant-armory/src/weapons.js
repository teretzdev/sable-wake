// Weapon rules for the AI combat core.
//
// Each weapon fills a profile's combat block with real melee or ranged rules.
// Melee weapons hit in reach after a windup. Ranged weapons need line of sight,
// make noise on every shot, and some lose damage over distance (shotgun).
//
// Setting `combat: { weapon: 'sword' }` on a profile (or in profile overrides)
// replaces the whole combat block: the weapon owns melee/ranged numbers, reach,
// accuracy, crit and preferred range. Build the profile, then edit it, to
// fine-tune those numbers for one person.

function freeze(value) {
  if (value && typeof value === 'object' && !Object.isFrozen(value)) {
    Object.freeze(value);
    for (const child of Object.values(value)) freeze(child);
  }
  return value;
}

export const WEAPONS = freeze({
  sword: {
    label: 'Sword', kind: 'melee',
    melee: { damage: 14, range: 1.95, cooldown: 0.8, windup: 0.22, accuracy: 1, noiseLoudness: 0.4 },
    critChance: 0.1, critMultiplier: 1.6
  },
  hatchet: {
    label: 'Hatchet', kind: 'melee',
    melee: { damage: 12, range: 1.65, cooldown: 0.68, windup: 0.18, accuracy: 1, noiseLoudness: 0.38 },
    critChance: 0.1, critMultiplier: 1.6
  },
  maul: {
    label: 'Maul', kind: 'melee',
    melee: { damage: 23, range: 2.1, cooldown: 1.4, windup: 0.42, accuracy: 1, noiseLoudness: 0.55 },
    critChance: 0.16, critMultiplier: 1.7
  },
  shotgun: {
    label: 'Shotgun', kind: 'ranged',
    // Hits hardest up close and fades to 30% damage at the end of its range.
    ranged: {
      damage: 26, range: 6.5, falloffStart: 2.0, minDamageScale: 0.3,
      cooldown: 1.5, windup: 0.3, accuracy: 0.94, noiseLoudness: 1.6
    },
    preferredRange: 2.8, attackTolerance: 0.7,
    critChance: 0.08, critMultiplier: 1.6
  },
  throwAxe: {
    label: 'Throwing Axes', kind: 'ranged',
    ranged: {
      // The hit lands 0.3 s after the throw, when the axe reaches the target.
      damage: 16, range: 9.5, cooldown: 1.05, windup: 0.26, travelTime: 0.3, accuracy: 0.86, noiseLoudness: 0.55
    },
    preferredRange: 6.2, attackTolerance: 0.9,
    critChance: 0.12, critMultiplier: 1.6
  }
});

/**
 * Combat block for a weapon. The unused mode is switched off. Fields can be
 * missing; callers merge them over an existing combat config.
 */
export function weaponCombat(name) {
  const weapon = WEAPONS[name];
  if (!weapon) throw new Error(`Unknown weapon: ${name}`);
  const out = {
    weapon: name,
    melee: { enabled: weapon.kind === 'melee', ...(weapon.melee ?? {}) },
    ranged: { enabled: weapon.kind === 'ranged', ...(weapon.ranged ?? {}) }
  };
  if (weapon.preferredRange !== undefined) out.preferredRange = weapon.preferredRange;
  if (weapon.attackTolerance !== undefined) out.attackTolerance = weapon.attackTolerance;
  if (weapon.critChance !== undefined) out.critChance = weapon.critChance;
  if (weapon.critMultiplier !== undefined) out.critMultiplier = weapon.critMultiplier;
  return out;
}
