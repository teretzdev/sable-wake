import { describe, expect, it } from 'vitest';
import { conditionLabel, conditionsFor, darkPenalty, isDark } from './conditions';

describe('the sky over the wastes', () => {
  it('turns with the week, starting at the painted dusk', () => {
    expect(conditionsFor(1)).toEqual({ time: 'dusk', weather: 'clear' });
    expect(conditionsFor(2)).toEqual({ time: 'night', weather: 'clear' });
    expect(conditionsFor(3)).toEqual({ time: 'day', weather: 'clear' });
    expect(conditionsFor(4)).toEqual({ time: 'dusk', weather: 'dust' });
    expect(conditionsFor(5)).toEqual({ time: 'night', weather: 'clear' });
  });

  it('reads a bad week as week one, not as nothing', () => {
    expect(conditionsFor(0)).toEqual(conditionsFor(1));
    expect(conditionsFor(-3)).toEqual(conditionsFor(1));
  });

  it('is dark at night and in the dust', () => {
    expect(isDark({ time: 'day', weather: 'clear' })).toBe(false);
    expect(isDark({ time: 'night', weather: 'clear' })).toBe(true);
    expect(isDark({ time: 'day', weather: 'dust' })).toBe(true);
  });

  it('costs two on the die when the field is dark and unlit', () => {
    const night = { time: 'night', weather: 'clear' } as const;
    expect(darkPenalty(night, [])).toBe(2);
    expect(darkPenalty(night, ['Floodlights'])).toBe(0);
    expect(darkPenalty(night, [], ['Survey Scanner'])).toBe(0);
    expect(darkPenalty({ time: 'day', weather: 'clear' }, [])).toBe(0);
  });

  it('names the conditions for the HUD', () => {
    expect(conditionLabel({ time: 'night', weather: 'clear' })).toBe('Night');
    expect(conditionLabel({ time: 'dusk', weather: 'dust' })).toBe('Dusk · dust storm');
  });
});
