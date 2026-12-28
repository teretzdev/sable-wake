// A rival crew that remembers you. It takes the jobs you turn down, grows on
// your bad days, and once it is far enough ahead it turns up on the field as an
// extra hostile with its own line. Pure and seeded, like the rest of the rules.
import { hashText, type Unit } from './core';
import { makeNpcUnit } from '../data/npcs';

export interface Rival {
  crew: string;
  boss: string;
  /** The NPC profile the rival fields when it shows up. */
  frame: string;
  /** What the boss says when they step onto the field. */
  taunt: string;
  /** Board jobs the rival took that the crew turned down. */
  jobs: number;
  /** Times the rival has profited from a crew failure. */
  scores: number;
  /** Times the rival has turned up on the field. */
  fights: number;
}

/** Jobs ahead of the crew before the rival comes looking for them. */
export const RIVAL_EVERY = 6;

const CREWS: Omit<Rival, 'jobs' | 'scores' | 'fights'>[] = [
  {
    crew: 'The Ratline',
    boss: 'Sable Ratline',
    frame: 'scab-looter',
    taunt: 'You left the good scrap on the table. I picked it up.',
  },
  {
    crew: 'Cold Water Salvage',
    boss: 'Mercer Vane',
    frame: 'mule-ram',
    taunt: 'Every job you walk away from pays my wages.',
  },
  {
    crew: 'The Second Cut',
    boss: 'Dree Halloran',
    frame: 'mazonas-buzzard',
    taunt: 'I have been cleaning up behind you for weeks. Today I take the rest.',
  },
  {
    crew: 'Dust & Debt',
    boss: 'Ona Pike',
    frame: 'mule-leaky',
    taunt: 'Your losses bought my fuel. I am here to say thank you.',
  },
  {
    crew: 'The Gutter Kings',
    boss: 'Rook Tallow',
    frame: 'ironbreaker',
    taunt: 'Word is you do not finish what you start. I do.',
  },
];

/** The rival crew this pilot will keep running into. Dealt from the pilot, so it never changes. */
export function newRival(pilotId: string): Rival {
  const pick = CREWS[hashText(pilotId) % CREWS.length];
  return { ...pick, jobs: 0, scores: 0, fights: 0 };
}

/**
 * Whether the rival turns up on this job. It comes looking once it is a full
 * job ahead of the fights it has already paid back, so every visit takes
 * RIVAL_EVERY more work to earn.
 */
export const rivalDue = (r: Rival): boolean => r.jobs + r.scores >= (r.fights + 1) * RIVAL_EVERY;

/** Folds one finished week into the rival: refused jobs, a loss, and a visit. */
export function rivalAfterFight(
  r: Rival,
  args: { refused: number; won: boolean; appeared: boolean },
): Rival {
  return {
    ...r,
    jobs: r.jobs + Math.max(0, args.refused),
    scores: r.scores + (args.won ? 0 : 1),
    fights: r.fights + (args.appeared ? 1 : 0),
  };
}

/** What the rival did this week, in one line for the crawler log. */
export function rivalNote(r: Rival, args: { refused: number; won: boolean; appeared: boolean }): string | null {
  if (args.appeared) {
    return args.won
      ? `${r.boss} of ${r.crew} was driven off the field.`
      : `${r.boss} of ${r.crew} holds the field and takes what was left.`;
  }
  if (!args.won) return `${r.boss} of ${r.crew} hears about the loss and moves in on the next job.`;
  if (args.refused > 0) {
    return `${r.boss} of ${r.crew} takes ${args.refused === 1 ? 'a job' : `${args.refused} jobs`} the crew turned down.`;
  }
  return null;
}

/** The extra hostile the rival fields: a worn frame with the boss's name on it. */
export function rivalUnit(r: Rival): Unit {
  const unit = makeNpcUnit(r.frame, 'R', 'Medium');
  return { ...unit, id: `npc-rival-${r.frame}-R`, name: `${r.boss} of ${r.crew}` };
}

/** The line on the brief card when the rival turns up. */
export interface RivalIntro {
  crew: string;
  boss: string;
  line: string;
}

export const rivalIntro = (r: Rival): RivalIntro => ({ crew: r.crew, boss: r.boss, line: r.taunt });
