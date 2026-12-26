import { describe, expect, it } from 'vitest';
import { dailyDate, dailyJob } from './daily';
import { ENCOUNTERS } from '../data/npcs';
import { PREGENS } from '../data/pregens';
import { buildEncounter } from '../data/npcs';
import { newScene } from './scene';
import { record, serialise, shareFight, startRecording } from './recorder';
import { readSharedFight, parseRecording } from './recorder';

describe('the daily job', () => {
  it('gives everyone the same encounter and seed on the same UTC day', () => {
    const morning = Date.UTC(2026, 11, 15, 6, 0, 0);
    const night = Date.UTC(2026, 11, 15, 23, 59, 0);
    expect(dailyDate(morning)).toBe('2026-12-15');
    expect(dailyJob(morning)).toEqual(dailyJob(night));
    expect(dailyJob(morning).date).toBe('2026-12-15');
  });

  it('changes the job the next day, and stays inside the encounters', () => {
    const a = dailyJob(Date.UTC(2026, 11, 15, 12));
    const b = dailyJob(Date.UTC(2026, 11, 16, 12));
    expect(a).not.toEqual(b);
    for (const job of [a, b]) {
      expect(ENCOUNTERS.some((e) => e.id === job.encounterId)).toBe(true);
      expect(job.seed).toBeGreaterThanOrEqual(10000);
      expect(job.seed).toBeLessThan(100000);
    }
  });
});

describe('sharing a fight', () => {
  const recording = () => {
    const pregen = PREGENS.find((p) => p.id === 'soldier')!;
    const scene = newScene(pregen, 'Raider Sweep', buildEncounter('raider-sweep'), 11);
    const target = scene.units.find((u) => u.side === 'npc')!;
    let rec = startRecording(scene);
    rec = record(rec, 0, { kind: 'fire', target: target.id, weapon: 'autocannon', push: false });
    rec = record(rec, 4400, { kind: 'volley' });
    rec = record(rec, 5800, { kind: 'move', direction: 'closer' });
    return rec;
  };

  it('writes a link fragment that carries the seed and every input', () => {
    const rec = recording();
    const hash = shareFight(rec);
    expect(hash.startsWith('#fight=')).toBe(true);
    expect(hash.slice('#fight='.length)).not.toMatch(/[+/=]/);
    const back = readSharedFight(hash);
    expect(back).not.toBeNull();
    expect(back!.start.seed).toBe(11);
    expect(back!.events).toEqual(rec.events);
    // The replay runs from the link exactly as it does from a saved file.
    expect(serialise(back!)).toBe(serialise(parseRecording(serialise(back!))!));
  });

  it('reads a link inside a full URL as well as a bare fragment', () => {
    const hash = shareFight(recording());
    expect(readSharedFight(`https://example.test/table${hash}`)?.events.length).toBe(3);
  });

  it('refuses anything that is not a shared fight', () => {
    expect(readSharedFight('')).toBeNull();
    expect(readSharedFight('#something-else')).toBeNull();
    expect(readSharedFight('#fight=not-base64!!')).toBeNull();
    expect(readSharedFight('#fight=AAAA')).toBeNull();
  });
});
