// The drive out. One full-screen scene, no sheets: the crawler runs, dust goes
// past, and the clock in the corner is the only thing the player has to watch.
// Once per drive the road offers a choice. It costs no time: the clock keeps
// running, so the crew still arrives on schedule.
import { useEffect, useMemo, useRef, useState } from 'react';
import { World } from './World';
import { mechSpecFor } from '../three/mechSpec';
import { formatClock, tripRemaining, distanceKm, type Trip } from '../engine/travel';
import { dealRoad, roadAt } from '../engine/road';
import type { Conditions } from '../world/conditions';
import { audio, resumeAudio } from './sound';

interface Props {
  trip: Trip;
  conditions: Conditions;
  /** The frame riding in the bay, for the figure on the crawler. */
  mechName: string;
  /** The way through the road dilemma, saved on the trip. */
  onRoad: (optionId: string) => void;
  /** The crawler has arrived: the job can start. */
  onArrive: () => void;
}

export default function Travel({ trip, conditions, mechName, onRoad, onArrive }: Props) {
  const [left, setLeft] = useState(() => tripRemaining(trip));
  const fired = useRef(false);
  const arrive = useRef(onArrive);
  arrive.current = onArrive;

  useEffect(() => {
    const tick = () => {
      const rest = tripRemaining(trip);
      setLeft(rest);
      if (rest <= 0 && !fired.current) {
        fired.current = true;
        arrive.current();
      }
    };
    tick();
    const id = window.setInterval(tick, 250);
    return () => window.clearInterval(id);
  }, [trip]);

  const done = Math.min(1, 1 - left / trip.seconds);
  const road = useMemo(() => dealRoad(trip.seed, trip.encounterId), [trip.seed, trip.encounterId]);
  const elapsed = trip.seconds - left;
  const onRoadTime = left > 0 && elapsed >= roadAt(trip.seconds);
  const chosen = trip.roadOption ? road.options.find((o) => o.id === trip.roadOption) : undefined;

  const pick = (optionId: string) => {
    resumeAudio();
    audio.click();
    onRoad(optionId);
  };

  return (
    <main className="travel">
      <World
        mode="crawler"
        className="travel-world"
        quality="low"
        view="exterior"
        conditions={conditions}
        spec={mechSpecFor(mechName)}
      />
      <div className="travel-grade" aria-hidden="true" />
      <div className="travel-dust" aria-hidden="true" />

      <header className="travel-top">
        <span className="brief-kicker">En route &middot; Crawler #279</span>
        <h1>Driving to {trip.to}</h1>
        <p className="travel-line">
          The job starts when the crawler gets there. The drive keeps its own clock, so you can leave the page and come
          back.
        </p>
      </header>

      <section className="travel-clock" aria-live="polite">
        <span className="travel-label">Arriving in</span>
        <strong>{formatClock(left)}</strong>
        <span className="travel-km">{distanceKm(trip.seconds)} km of dead road</span>
      </section>

      {onRoadTime && (
        <section className={`road-card${chosen ? ' taken' : ''}`} aria-live="polite">
          <span className="brief-kicker">On the road</span>
          <h2>{road.name}</h2>
          <p className="road-line">{road.line}</p>

          {chosen ? (
            <p className="road-taken">
              <b>{chosen.name}</b>
              <span>{chosen.effect}</span>
            </p>
          ) : (
            <div className="road-options">
              {road.options.map((option) => (
                <button key={option.id} onClick={() => pick(option.id)}>
                  <b>{option.name}</b>
                  <span>{option.line}</span>
                  <em>{option.effect}</em>
                </button>
              ))}
            </div>
          )}

          <p className="road-note">The clock keeps running. You arrive on time either way.</p>
        </section>
      )}

      <footer className="travel-foot">
        <div className="travel-bar" role="progressbar" aria-valuenow={Math.round(done * 100)} aria-valuemin={0} aria-valuemax={100}>
          <i style={{ width: `${done * 100}%` }} />
        </div>
        <span>{mechName} is strapped down in the bay. The crew is watching the horizon.</span>
      </footer>
    </main>
  );
}
