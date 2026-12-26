// The way in: no cards. The hub of the start screen is a hangar you walk with
// the pointer. Hover lights a frame, a click steps in close and powers it up,
// and only then do the numbers for that Mech come up.
import { useEffect, useState } from 'react';
import { PREGENS } from '../data/pregens';
import type { RunRecord } from '../engine/record';
import { GearIcon, gearIcon } from './Glyphs';
import Hangar from './Hangar';
import { audio } from './sound';

interface Props {
  onSignOn: (pregenId: string) => void;
  /** The record kept across runs, shown under the hangar heading. */
  record?: RunRecord;
}

export default function Setup({ onSignOn, record }: Props) {
  const [focused, setFocused] = useState<string | null>(null);
  const [hovered, setHovered] = useState<string | null>(null);
  const chosen = PREGENS.find((p) => p.id === focused) ?? null;
  const under = PREGENS.find((p) => p.id === hovered) ?? null;

  // A servo answers the pointer, so the hangar feels alive before a click.
  useEffect(() => {
    if (hovered) audio.servo();
  }, [hovered]);

  useEffect(() => {
    const onKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setFocused(null);
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);

  const stepIn = (id: string) => {
    audio.powerUp();
    setFocused(id);
    setHovered(null);
  };

  const stepBack = () => {
    audio.click();
    setFocused(null);
  };

  const confirm = (id: string) => {
    audio.confirm();
    onSignOn(id);
  };

  return (
    <main className="setup-hangar">
      <Hangar focused={focused} onHover={setHovered} onPick={stepIn} />

      <header className="hangar-head">
        <span className="brief-kicker">Crawler #279 &middot; Mech hangar</span>
        <h1>Pick your Mech</h1>
        <p className="hangar-hint">
          {focused
            ? 'Step in, or step back and look along the row again.'
            : 'Move the pointer over a frame. Click one to step in close.'}
        </p>
        {record && record.runs > 0 && (
          <p className="hangar-record">
            Record: best week {record.bestWeek} &middot; best haul {record.bestHaul} scrap &middot; {record.wins} jobs won
            in {record.runs} {record.runs === 1 ? 'crew' : 'crews'}
          </p>
        )}
      </header>

      {!focused && (
        <>
          <p className="hangar-hover" aria-live="polite">
            {under ? `${under.mech.name} · ${under.callsign}` : 'Six frames under the lamps.'}
          </p>
          {/* A plain list of names, so the hangar also works by keyboard and touch. */}
          <nav className="hangar-names" aria-label="Mechs in the hangar">
            {PREGENS.map((pregen) => (
              <button key={pregen.id} className="hangar-name" onClick={() => stepIn(pregen.id)}>
                {pregen.mech.name}
              </button>
            ))}
          </nav>
        </>
      )}

      {chosen && (
        <section className="hangar-panel" aria-live="polite">
          <span className="brief-kicker">
            {chosen.role} &middot; Tech {chosen.mech.tech}
          </span>
          <h2>{chosen.mech.name}</h2>
          <p className="hangar-callsign">
            {chosen.callsign} &middot; &ldquo;{chosen.pilot.motto}&rdquo;
          </p>
          <dl className="hangar-stats">
            <div>
              <dt>Structure</dt>
              <dd>{chosen.mech.maxSp}</dd>
            </div>
            <div>
              <dt>Energy</dt>
              <dd>{chosen.mech.maxEp}</dd>
            </div>
            <div>
              <dt>Heat</dt>
              <dd>{chosen.mech.heatCap}</dd>
            </div>
            <div>
              <dt>Cargo</dt>
              <dd>{chosen.mech.cargo}</dd>
            </div>
          </dl>
          <ul className="hangar-weapons">
            {chosen.mech.weapons.map((weapon) => (
              <li key={weapon.id}>
                <span>
                  <GearIcon name={gearIcon(weapon.name)} size={13} /> {weapon.name}
                </span>
                <em>
                  {weapon.damage} {weapon.damageType} · {weapon.range}
                  {weapon.heat ? ` · +${weapon.heat}H` : ''}
                </em>
              </li>
            ))}
          </ul>
          <p className="hangar-hint">{chosen.mech.chassisAbility}</p>
          <div className="hangar-actions">
            <button className="ghost" onClick={stepBack}>
              Step back
            </button>
            <button className="primary" onClick={() => confirm(chosen.id)}>
              Confirm
            </button>
          </div>
        </section>
      )}
    </main>
  );
}
