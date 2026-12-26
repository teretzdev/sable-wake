import { describe, expect, it } from 'vitest';
import {
  TRAVEL_KEY,
  TRAVEL_MIN,
  TRAVEL_SPAN,
  clearTrip,
  distanceKm,
  formatClock,
  loadTrip,
  planTrip,
  saveTrip,
  travelSeconds,
  tripArrived,
  tripRemaining,
} from './travel';

const fakeStore = () => {
  const map = new Map<string, string>();
  return {
    getItem: (key: string) => map.get(key) ?? null,
    setItem: (key: string, value: string) => void map.set(key, value),
    removeItem: (key: string) => void map.delete(key),
  };
};

const trip = () =>
  planTrip({
    encounterId: 'raider-sweep',
    seed: 42,
    missionId: 'w1-0',
    from: 'exterior',
    to: 'Rust Chapel',
    siteId: 'rust-chapel',
    week: 1,
    now: 1_000_000,
  });

describe('the drive out', () => {
  it('gives every site a fixed drive, inside the short range', () => {
    const first = travelSeconds('rust-chapel', 1);
    expect(first).toBe(travelSeconds('rust-chapel', 1));
    expect(first).toBeGreaterThanOrEqual(TRAVEL_MIN);
    expect(first).toBeLessThan(TRAVEL_MIN + TRAVEL_SPAN);
  });

  it('starts the clock when it is planned and counts down', () => {
    const plan = trip();
    expect(plan.deadline).toBe(1_000_000 + plan.seconds * 1000);
    expect(tripRemaining(plan, 1_000_000)).toBe(plan.seconds);
    expect(tripRemaining(plan, plan.deadline)).toBe(0);
    expect(tripRemaining(plan, plan.deadline + 5000)).toBe(0);
    expect(tripArrived(plan, plan.deadline - 1)).toBe(false);
    expect(tripArrived(plan, plan.deadline)).toBe(true);
  });

  it('prints a clock and a distance for the HUD', () => {
    expect(formatClock(42)).toBe('0:42');
    expect(formatClock(65)).toBe('1:05');
    expect(formatClock(0)).toBe('0:00');
    expect(distanceKm(30)).toBe(10);
  });
});

describe('a saved trip', () => {
  it('comes back after a reload, so the crawler keeps driving', () => {
    const store = fakeStore();
    const plan = trip();
    expect(saveTrip(plan, store)).toBe(true);
    expect(loadTrip(store)).toEqual(plan);
  });

  it('is dropped when it is cleared or unreadable', () => {
    const store = fakeStore();
    saveTrip(trip(), store);
    clearTrip(store);
    expect(loadTrip(store)).toBeNull();

    store.setItem(TRAVEL_KEY, '{"encounterId":7}');
    expect(loadTrip(store)).toBeNull();
  });
});
