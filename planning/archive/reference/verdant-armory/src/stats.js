import { EventBus } from './events.js';
import { clamp } from './math.js';

/**
 * Health, armour, regeneration and damage events.
 * Used by agents and by external targets such as a player.
 */
export class Stats {
  constructor({ maxHealth = 100, armor = 0, regenPerSecond = 0, regenDelay = 5 } = {}) {
    if (!(maxHealth > 0)) throw new Error('maxHealth must be greater than 0');
    this.maxHealth = maxHealth;
    this.health = maxHealth;
    this.armor = Math.max(0, armor);
    this.regenPerSecond = Math.max(0, regenPerSecond);
    this.regenDelay = Math.max(0, regenDelay);
    this.invulnerable = false;
    this._timeSinceDamage = Infinity;
    this._events = new EventBus();
  }

  get events() {
    return this._events;
  }

  get isAlive() {
    return this.health > 0;
  }

  get healthRatio() {
    return clamp(this.health / this.maxHealth, 0, 1);
  }

  on(type, handler) {
    return this._events.on(type, handler);
  }

  /**
   * Apply damage. Returns the health actually removed (never more than the
   * health that was left). info: { source, critical, mode, ignoreArmor } plus
   * any extra fields you want passed to listeners.
   */
  damage(amount, info = {}) {
    if (!this.isAlive || !(amount > 0) || this.invulnerable) return 0;
    const requested = amount;
    const afterArmor = info.ignoreArmor ? amount : Math.max(0, amount - this.armor);
    const before = this.health;
    this._timeSinceDamage = 0;
    this.health = Math.max(0, before - afterArmor);
    const removed = before - this.health;

    const payload = {
      ...info,
      amount: removed,
      requested,
      blocked: afterArmor - removed,
      source: info.source ?? null,
      critical: !!info.critical,
      mode: info.mode ?? 'direct',
      remaining: this.health,
      healthRatio: this.healthRatio,
      stats: this
    };
    this._events.emit('damaged', payload);
    if (removed > 0) this._events.emit('healthChanged', { health: this.health, maxHealth: this.maxHealth, stats: this });
    if (this.health <= 0) {
      this._events.emit('died', { source: info.source ?? null, mode: info.mode ?? 'direct', stats: this });
    }
    return removed;
  }

  heal(amount, source = null, { silent = false } = {}) {
    if (!this.isAlive || !(amount > 0)) return 0;
    const healed = Math.min(amount, this.maxHealth - this.health);
    if (healed <= 0) return 0;
    this.health += healed;
    if (!silent) {
      this._events.emit('healed', {
        amount: healed,
        source,
        remaining: this.health,
        healthRatio: this.healthRatio,
        stats: this
      });
    }
    this._events.emit('healthChanged', { health: this.health, maxHealth: this.maxHealth, stats: this });
    return healed;
  }

  /** Instantly kill the target. Emits `died` and `healthChanged`. */
  kill(source = null) {
    if (!this.isAlive) return;
    this.health = 0;
    this._timeSinceDamage = 0;
    this._events.emit('healthChanged', { health: 0, maxHealth: this.maxHealth, stats: this });
    this._events.emit('died', { source, mode: 'kill', stats: this });
  }

  /** Bring the target back at full (or a chosen) health. */
  revive({ health = this.maxHealth } = {}) {
    const wasAlive = this.isAlive;
    this.health = clamp(health, 1, this.maxHealth);
    this._timeSinceDamage = Infinity;
    if (!wasAlive) this._events.emit('revived', { health: this.health, stats: this });
    this._events.emit('healthChanged', { health: this.health, maxHealth: this.maxHealth, stats: this });
    return this;
  }

  /** Called by the agent every frame. Handles out-of-combat regeneration. */
  update(dt) {
    if (!this.isAlive) return;
    this._timeSinceDamage += dt;
    if (this.regenPerSecond <= 0 || this._timeSinceDamage < this.regenDelay) return;
    if (this.health >= this.maxHealth) return;
    const before = this.health;
    this.health = Math.min(this.maxHealth, this.health + this.regenPerSecond * dt);
    this._events.emit('regen', {
      amount: this.health - before,
      remaining: this.health,
      healthRatio: this.healthRatio,
      stats: this
    });
  }

  toJSON() {
    return {
      health: this.health,
      maxHealth: this.maxHealth,
      armor: this.armor,
      regenPerSecond: this.regenPerSecond,
      regenDelay: this.regenDelay,
      alive: this.isAlive
    };
  }
}
