import { clamp, clampToBounds, vec3, yawTo } from './math.js';

/**
 * Spawns a group of people and optionally brings each one back at the same
 * spot after a delay. Works with the world's seeded RNG, so scenes reproduce.
 */
export class Spawner {
  constructor(world, options = {}) {
    this.world = world;
    this.options = options;
    this.profile = options.profile ?? 'guard';
    this.count = Math.max(0, options.count ?? 1);
    this.positions = options.positions ?? [];
    this.yaws = options.yaws ?? [];
    this.routes = options.routes ?? [];
    this.names = options.names ?? [];
    this.faction = options.faction ?? null;
    this.leader = options.leader ?? null;
    this.respawnDelay = Math.max(0, options.respawnDelay ?? 0);
    this.center = options.center ?? { x: 0, y: 0, z: 0 };
    this.radius = options.radius ?? 3;
    this.idPrefix = options.idPrefix ?? 'folk';
    this.namePrefix = options.namePrefix ?? this.idPrefix;
    this.profileOverrides = options.profileOverrides ?? null;

    this.entries = new Map();
    this._byIndex = [];
    this._started = false;
    this._stopped = false;

    this._offDied = world.on('died', ({ agent }) => {
      if (this._stopped) return;
      const entry = this.entries.get(agent.id);
      if (entry && this.respawnDelay > 0) entry.respawnAt = world.time + this.respawnDelay;
    });

    if (options.autoStart !== false) this.spawnAll();
  }

  spawnAll() {
    if (this._started || this._stopped) return this._byIndex.slice();
    this._started = true;
    const created = [];
    for (let i = 0; i < this.count; i++) {
      const fallback = this._randomAroundCenter();
      const spawnPosition = this.positions[i] ?? fallback;
      const bounded = this.world.bounds ? clampToBounds(spawnPosition, this.world.bounds) : spawnPosition;
      const position = vec3(bounded.x, bounded.y ?? 0, bounded.z);
      let yaw = this.yaws[i];
      if (yaw == null) yaw = yawTo(position, this.center);

      const spawnOptions = {
        position,
        yaw,
        faction: this.faction ?? undefined,
        name: this.names[i] ?? undefined,
        leader: this.leader,
        idPrefix: this.idPrefix,
        profileOverrides: this.profileOverrides ?? undefined
      };
      if (this.routes[i] !== undefined && this.routes[i] !== null) spawnOptions.patrolRoute = this.routes[i];

      const agent = this.world.spawn(this.profile, spawnOptions);
      if (this.names[i] == null) {
        agent.name = `${this.namePrefix} ${i + 1}`;
      }
      const entry = {
        agent,
        index: i,
        spawnPosition: { x: position.x, y: position.y, z: position.z },
        spawnYaw: yaw,
        respawnAt: null
      };
      this.entries.set(agent.id, entry);
      this._byIndex[i] = agent;
      created.push(agent);
    }
    return created;
  }

  _randomAroundCenter() {
    const rng = this.world.random;
    const angle = rng() * Math.PI * 2;
    const r = Math.sqrt(rng()) * this.radius;
    return {
      x: this.center.x + Math.cos(angle) * r,
      y: this.center.y ?? 0,
      z: this.center.z + Math.sin(angle) * r
    };
  }

  /** Agents created by this spawner, in index order. */
  get agents() {
    return this._byIndex.filter(Boolean);
  }

  update() {
    if (this._stopped || this.respawnDelay <= 0) return;
    const now = this.world.time;
    for (const entry of this.entries.values()) {
      if (entry.respawnAt == null) continue;
      const { agent } = entry;
      if (agent.isAlive) {
        entry.respawnAt = null;
        continue;
      }
      if (now < entry.respawnAt) continue;
      entry.respawnAt = null;
      agent.resetAt(entry.spawnPosition, entry.spawnYaw);
      this.world.emit('respawned', {
        agent,
        spawner: this,
        position: { x: agent.position.x, y: agent.position.y, z: agent.position.z },
        time: now
      });
    }
  }

  stop() {
    this._stopped = true;
    this._offDied?.();
    this._offDied = null;
  }
}

export function clampSpawnPoint(point, bounds, inset = 1) {
  if (!bounds) return point;
  return {
    x: clamp(point.x, bounds.minX + inset, bounds.maxX - inset),
    y: point.y ?? 0,
    z: clamp(point.z, bounds.minZ + inset, bounds.maxZ - inset)
  };
}
