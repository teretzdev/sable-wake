function pairKey(a, b) {
  return a < b ? `${a}\u0000${b}` : `${b}\u0000${a}`;
}

function titleCase(id) {
  return String(id)
    .replace(/[_-]+/g, ' ')
    .replace(/\b\w/g, (c) => c.toUpperCase());
}

/**
 * Faction definitions and a symmetric relationship matrix.
 * Unknown factions are neutral. Agents never treat their own faction as hostile.
 */
export class FactionRegistry {
  constructor() {
    this.factions = new Map();
    this._hostile = new Set();
    this._friendly = new Set();
  }

  define(id, { name, color = '#9ca3af' } = {}) {
    if (!id) throw new Error('Faction id is required');
    this.factions.set(id, { id, name: name ?? titleCase(id), color });
    return this;
  }

  get(id) {
    return this.factions.get(id) ?? { id, name: titleCase(id ?? 'none'), color: '#9ca3af' };
  }

  colorOf(id) {
    return this.get(id).color;
  }

  setHostile(a, b, hostile = true) {
    if (!a || !b || a === b) return this;
    const key = pairKey(a, b);
    if (hostile) {
      this._hostile.add(key);
      this._friendly.delete(key);
    } else {
      this._hostile.delete(key);
    }
    return this;
  }

  setFriendly(a, b, friendly = true) {
    if (!a || !b || a === b) return this;
    const key = pairKey(a, b);
    if (friendly) {
      this._friendly.add(key);
      this._hostile.delete(key);
    } else {
      this._friendly.delete(key);
    }
    return this;
  }

  areHostile(a, b) {
    if (!a || !b || a === b) return false;
    return this._hostile.has(pairKey(a, b));
  }

  areFriendly(a, b) {
    if (!a || !b) return false;
    if (a === b) return true;
    return this._friendly.has(pairKey(a, b));
  }

  isNeutral(a, b) {
    return !this.areHostile(a, b) && !this.areFriendly(a, b);
  }

  toJSON() {
    const pairs = (set) => [...set].map((key) => key.split('\u0000'));
    return {
      factions: [...this.factions.values()],
      hostile: pairs(this._hostile),
      friendly: pairs(this._friendly)
    };
  }

  static fromJSON(data) {
    const registry = new FactionRegistry();
    for (const faction of data.factions ?? []) registry.define(faction.id, faction);
    for (const [a, b] of data.hostile ?? []) registry.setHostile(a, b, true);
    for (const [a, b] of data.friendly ?? []) registry.setFriendly(a, b, true);
    return registry;
  }
}
