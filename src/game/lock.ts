// Room Dial Lock rules (planning/13-evil-lab.md, prompt 12). Engine-free.

import { LOCK_SOCKETS } from '../data/lab';
import type { Zone } from '../data/town';

export interface DialLockState {
  elapsed: number; // game minutes
  lockSolved: boolean;
  lockCooldownUntil: number; // game minutes
  lockSockets: Record<Zone, boolean>;
  lockKeys: Record<Zone, boolean>;
}

export function lockCooldownLeft(s: DialLockState): number {
  return Math.max(0, s.lockCooldownUntil - s.elapsed);
}

export function socketsFilled(s: DialLockState): number {
  return LOCK_SOCKETS.filter((sock) => s.lockSockets[sock.zone]).length;
}

export function socketsLoaded(s: DialLockState): boolean {
  return socketsFilled(s) === LOCK_SOCKETS.length;
}

export function keysTurned(s: DialLockState): number {
  return (['modern', 'scifi', 'fantasy'] as Zone[]).filter((z) => s.lockKeys[z]).length;
}
