import { describe, expect, it } from 'vitest';
import { RIVAL_EVERY, newRival, rivalAfterFight, rivalDue, rivalNote, rivalUnit } from './rival';

describe('the rival crew', () => {
  it('is dealt from the pilot and starts even', () => {
    expect(newRival('soldier')).toEqual(newRival('soldier'));
    expect(newRival('soldier').jobs).toBe(0);
    expect(newRival('soldier').scores).toBe(0);
  });

  it('takes the jobs the crew refuses and gains on a loss', () => {
    const r = rivalAfterFight(newRival('soldier'), { refused: 3, won: true, appeared: false });
    expect(r.jobs).toBe(3);
    expect(r.scores).toBe(0);

    const lost = rivalAfterFight(r, { refused: 0, won: false, appeared: false });
    expect(lost.scores).toBe(1);
  });

  it('comes looking only once it is a full job ahead of its payback fights', () => {
    const r = newRival('soldier');
    expect(rivalDue({ ...r, jobs: RIVAL_EVERY - 1 })).toBe(false);
    expect(rivalDue({ ...r, jobs: RIVAL_EVERY })).toBe(true);

    const paid = rivalAfterFight({ ...r, jobs: RIVAL_EVERY }, { refused: 0, won: true, appeared: true });
    expect(paid.fights).toBe(1);
    expect(rivalDue(paid)).toBe(false);
    expect(rivalDue({ ...paid, jobs: RIVAL_EVERY * 2 })).toBe(true);
  });

  it('fields a named hostile with a line of its own', () => {
    const r = newRival('soldier');
    const unit = rivalUnit(r);
    expect(unit.side).toBe('npc');
    expect(unit.name).toBe(`${r.boss} of ${r.crew}`);
    expect(unit.sp).toBeGreaterThan(0);
    expect(rivalNote(r, { refused: 0, won: true, appeared: true })).toContain(r.boss);
    expect(rivalNote(r, { refused: 2, won: true, appeared: false })).toContain('2 jobs');
    expect(rivalNote(r, { refused: 0, won: true, appeared: false })).toBeNull();
  });
});
