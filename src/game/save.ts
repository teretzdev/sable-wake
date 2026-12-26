// Save file shape for Breachline (and later the Unity build). Plain JSON, versioned.
// A save with a missing or unknown saveVersion is rejected; the caller starts a new game.

export const SAVE_VERSION = 1;

export interface SaveFile {
  saveVersion: number;
  savedAt: string; // ISO date
  state: Record<string, unknown>;
}

export function createSave(state: object, now: Date = new Date()): SaveFile {
  const copy = JSON.parse(JSON.stringify(state)) as Record<string, unknown>;
  return { saveVersion: SAVE_VERSION, savedAt: now.toISOString(), state: copy };
}

export function parseSave(raw: string): SaveFile | null {
  let parsed: unknown;
  try {
    parsed = JSON.parse(raw);
  } catch {
    return null;
  }
  if (!parsed || typeof parsed !== 'object' || Array.isArray(parsed)) return null;
  const file = parsed as { saveVersion?: unknown; state?: unknown };
  if (file.saveVersion !== SAVE_VERSION) return null;
  if (!file.state || typeof file.state !== 'object' || Array.isArray(file.state)) return null;
  return parsed as SaveFile;
}

export function saveToText(state: object, now: Date = new Date()): string {
  return JSON.stringify(createSave(state, now), null, 2);
}
