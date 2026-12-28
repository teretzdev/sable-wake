import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { RANGE_BANDS, rangeIndex } from '../engine/core';
import {
  DEFAULT_OBJECTIVE,
  FOOT_COST,
  dismount,
  footAction,
  objectiveLabel,
  player,
  remount,
  useAbility,
  useGear,
  type FootAction,
  type SceneState,
} from '../engine/scene';
import { fireNow, hazards, moveNow, npcVolley, reboot, threatFor, vent, type Shot } from '../engine/realtime';
import { COVER_SAVE, coverAt, hazardAt } from '../engine/terrain';
import { NPC_EVERY, TICK_MS, canFire, npcTick, rearmVolley, retarget, weaponCharge } from '../engine/pacing';
import { record, serialise, shareFight, startRecording, type FightRecording } from '../engine/recorder';
import { PREGENS } from '../data/pregens';
import { GEAR } from '../data/catalogue';
import { OUTROS } from '../data/frames';
import { applyIntro, introById, introsFor, outroById, outroFlat, outroSalvage, type IntroId, type OutroId } from '../engine/framing';
import { answerEvent, squallAim, tickEvents } from '../engine/events';
import { roadLabel } from '../engine/road';
import { beatFor, beatLabel, type Beat } from '../engine/drama';
import { conditionsFor, darkPenalty, darkWord, isDark, LAMPS, type Conditions } from '../world/conditions';
import { BAND_LABEL, Gauge } from './Instruments';
import { World } from './World';
import Sheets from './Sheets';
import { audio, isMuted, resumeAudio, setMuted } from './sound';

interface Props {
  state: SceneState;
  setState: (updater: (s: SceneState) => SceneState) => void;
  /** Folds the scene into the crawler sheet and goes back to the workbench. */
  onReturn: () => void;
  /** True when this fight was picked up from a reload rather than just deployed. */
  resume?: boolean;
  /** The light and the weather this job is played in. */
  conditions?: Conditions;
  /** True on the crew's first job: shows the short cadence coach line. */
  coach?: boolean;
}

/** Simulation step, and how often the opposition gets to act: both live in the rules. */
/** How long the HUD announces an incoming activation before it resolves. */
const TELEGRAPH_MS = 1200;

/** How long a roll card stays on screen, and the pace of a band move. */
const ROLL_CARD_MS = 2600;
const MOVE_COOLDOWN_MS = 1400;
/**
 * The longest step one frame may take, in seconds. The fight clock follows the
 * wall clock, so a slow frame still counts as real time; the cap only stops a
 * suspended tab from jumping the whole fight at once.
 */
const MAX_STEP_SECONDS = 5;

/** Honour the OS motion setting: the HUD stops pulsing and the battlefield stops moving. */
function useReducedMotion(): boolean {
  const [reduced, setReduced] = useState(
    () => typeof window !== 'undefined' && !!window.matchMedia?.('(prefers-reduced-motion: reduce)').matches,
  );
  useEffect(() => {
    const query = window.matchMedia?.('(prefers-reduced-motion: reduce)');
    if (!query) return;
    const update = () => setReduced(query.matches);
    query.addEventListener('change', update);
    return () => query.removeEventListener('change', update);
  }, []);
  return reduced;
}

export default function Play({ state, setState, onReturn, resume = false, conditions, coach = false }: Props) {
  const sky = conditions ?? conditionsFor(1);
  const [target, setTarget] = useState<string | null>(null);
  /** The first-job cadence hint, until the first shot or the Got it button. */
  const [coachOpen, setCoachOpen] = useState(coach);
  const [pushArmed, setPushArmed] = useState(false);
  const [sheetsOpen, setSheetsOpen] = useState(false);
  /** The shot most recently resolved: drives the 3D effect and the roll card. */
  const [fx, setFx] = useState<(Shot & { n: number }) | null>(null);
  /** The clock only runs once the table has rolled out, and stops when paused. */
  const [started, setStarted] = useState(resume);
  const [paused, setPaused] = useState(false);
  const [armed, setArmed] = useState(false);
  const [mute, setMute] = useState(() => isMuted());
  /** The feed is a reading panel, not a control: it stays out of the way until asked for. */
  const [feedOpen, setFeedOpen] = useState(false);
  /** The approach is picked on the brief card and applied once, on Roll out. */
  const [pickedIntro, setPickedIntro] = useState<IntroId>('quiet');
  /** A mid-fight event, shown for a few seconds while the fight keeps running. */
  const [eventBanner, setEventBanner] = useState<{ id: string; name: string; line: string } | null>(null);
  /** The hit worth a camera move and a slow-motion beat. */
  const [beatFx, setBeatFx] = useState<(Beat & { n: number }) | null>(null);
  const [logNote, setLogNote] = useState<string | null>(null);
  const [, redraw] = useState(0);

  const reduced = useReducedMotion();
  const reducedRef = useRef(reduced);
  reducedRef.current = reduced;
  const me = player(state);
  const engaged = state.phase === 'scene' && state.status === 'playing';
  const liveNow = engaged && started && !paused;
  const pregen = PREGENS.find((p) => p.id === state.playerId.replace('union-', ''));
  const objective = state.objective ?? DEFAULT_OBJECTIVE;
  const threat = useMemo(() => threatFor(state), [state]);
  const intro = introById(state.intro);
  const outro = outroById(state.outro);
  // One stable object per beat, so the camera move fires once and not on every tick.
  const worldBeat = useMemo(
    () => (beatFx ? { n: beatFx.n, id: beatFx.target, kind: beatFx.kind, holdMs: beatFx.holdMs } : null),
    [beatFx],
  );

  // The loop reads and writes the newest scene through a ref, so a tick never
  // works from a stale closure.
  const live = useRef(state);
  useEffect(() => {
    live.current = state;
  }, [state]);

  const cool = useRef<Record<string, number>>({});
  const moveReady = useRef(0);
  const npcClock = useRef(0);
  /** The opening clock is set once, from the intro, not again on every resume. */
  const opening = useRef(false);
  const cardTimer = useRef<number>();
  const beatTimer = useRef<number>();
  /** Wall-clock time at which a beat stops slowing the fight clock. */
  const slowUntil = useRef(0);
  const armedRef = useRef(false);

  // A fight is just a seed plus what was pressed: record both so it can be replayed.
  const recording = useRef<FightRecording>(startRecording(state));
  const elapsed = useRef(0);
  const lastTick = useRef(0);

  // The loop must not be rebuilt every time the parent re-renders, or the clock
  // stutters and fight pacing depends on render cadence.
  const setScene = useRef(setState);
  setScene.current = setState;

  const playShot = useCallback((shot: Shot) => {
    setFx((prev) => ({ ...shot, n: (prev?.n ?? 0) + 1 }));
    window.clearTimeout(cardTimer.current);
    cardTimer.current = window.setTimeout(() => setFx(null), ROLL_CARD_MS);
  }, []);

  /** Starts the low fight bed at the reactor's current heat. */
  const startBed = useCallback(() => {
    audio.bedStart();
    const you = player(live.current);
    audio.bedHeat(you.heat / Math.max(1, you.heatCap));
  }, []);

  // A beat: the fight clock drops to a third for a moment, the camera goes in,
  // and the HUD says what landed. It clears itself after the slow motion. With
  // reduced motion on, the beat is skipped entirely: no push-in, no slow, no hold.
  const playBeat = useCallback((beat: Beat) => {
    // The sound is not motion: a critical still cracks and the bed still ducks.
    audio.crit();
    if (beat.kind === 'finish') audio.bedDuck(beat.holdMs + 350);
    if (reducedRef.current) return;
    slowUntil.current = performance.now() + beat.holdMs;
    setBeatFx((prev) => ({ ...beat, n: (prev?.n ?? 0) + 1 }));
    window.clearTimeout(beatTimer.current);
    beatTimer.current = window.setTimeout(() => setBeatFx(null), beat.holdMs + 700);
  }, []);

  // The clock: vent heat, reboot reactors, resolve the opposition, and keep
  // redrawing so weapon cooldowns animate. Nothing here waits on a dice result.
  // The clock runs on real elapsed time, not on frames, so the 4 s and 12 s
  // events and the 6 s opposition cadence land at the same moment on a slow
  // machine as on a fast one.
  useEffect(() => {
    if (!started || paused) return;
    lastTick.current = performance.now();
    // An ambush has the opposition half a breath from its first activation.
    if (!opening.current) {
      opening.current = true;
      npcClock.current = introById(live.current.intro).headStart * NPC_EVERY;
    }
    // The low bed under the fight follows the reactor's heat.
    startBed();

    const id = window.setInterval(() => {
      const current = live.current;
      const now = performance.now();
      // A hidden tab is not playing: hold the clock until the caller is back.
      if (typeof document !== 'undefined' && document.hidden) {
        lastTick.current = now;
        return;
      }
      // Real elapsed time. A slow frame still counts in full, up to the cap.
      const real = Math.min(MAX_STEP_SECONDS, Math.max(0, (now - lastTick.current) / 1000));
      lastTick.current = now;
      // Slow motion: everything that runs on the fight clock runs slower.
      const dt = now < slowUntil.current ? real * 0.32 : real;
      if (current.phase !== 'scene' || current.status !== 'playing') return;

      elapsed.current += dt * 1000;
      const beforeMe = player(current);
      let next = vent(current, dt);
      next = reboot(next, dt);
      // Bad ground bites on its own clock, for both sides.
      next = hazards(next, dt);
      // The fight changes while it runs: one queued event can land mid-clock.
      const evented = tickEvents(next, dt);
      next = evented.state;
      if (evented.fired) {
        setEventBanner(evented.fired);
        audio.alarm();
      }

      const afterMe = player(next);
      if (beforeMe.shutdown && !afterMe.shutdown) audio.reboot();
      else if (!beforeMe.shutdown && afterMe.shutdown) audio.alarm();

      // The opposition acts every NPC_EVERY seconds of real time; the clock
      // keeps its remainder, so a late frame does not delay the next volley.
      const npc = npcTick(npcClock.current, dt);
      npcClock.current = npc.clock;
      for (let v = 0; v < npc.volleys; v++) {
        armedRef.current = false;
        setArmed(false);
        const beforeVolley = next;
        const volley = npcVolley(next);
        next = volley.state;
        const volleyBeat = beatFor(beforeVolley, next, volley.shot);
        if (volleyBeat) playBeat(volleyBeat);
        // Every activation is a frame of the recording, shot or not.
        recording.current = record(recording.current, elapsed.current, { kind: 'volley' });
        if (volley.shot) {
          playShot(volley.shot);
          if (volley.shot.band === 'failure' || volley.shot.band === 'cascade') audio.volley();
          else audio.hit();
        }
      }
      if (npc.volleys === 0 && !armedRef.current && NPC_EVERY - npcClock.current <= TELEGRAPH_MS / 1000) {
        armedRef.current = true;
        setArmed(true);
      }

      const nowMe = player(next);
      audio.bedHeat(nowMe.heat / Math.max(1, nowMe.heatCap));

      if (next !== current) {
        live.current = next;
        setScene.current(() => next);
      }
      redraw((tick) => tick + 1);
    }, TICK_MS);

    return () => {
      window.clearInterval(id);
      audio.bedStop();
    };
  }, [playShot, startBed, started, paused]);

  // A wrecked target is replaced by the next live one, so fire never stalls.
  useEffect(() => {
    const next = retarget(state.units, target);
    if (next !== target) setTarget(next);
  }, [state.units, target]);

  useEffect(
    () => () => {
      window.clearTimeout(cardTimer.current);
      window.clearTimeout(beatTimer.current);
    },
    [],
  );

  // The event card is an announcement, not a modal: it clears itself.
  useEffect(() => {
    if (!eventBanner) return;
    const id = window.setTimeout(() => setEventBanner(null), 5200);
    return () => window.clearTimeout(id);
  }, [eventBanner]);

  // Escape puts the sheets away.
  useEffect(() => {
    const onKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setSheetsOpen(false);
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);

  const chosen = state.units.find((u) => u.id === target) ?? null;
  const now = performance.now();
  const locked = !!state.pilot.frozenFor || !!state.pilot.flightFor;
  const gearActions = [...me.systems, ...me.modules].filter((name) => GEAR[name]?.action);
  // Night and dust cost the shot; the Floodlights or a Scanner give it back.
  const mounted = [...me.systems, ...me.modules];
  const penalty = darkPenalty(sky, mounted, state.usedGear);
  const lampsOn = mounted.includes(LAMPS);
  // What the ground gives: cover the crew kneels behind, cover the target has,
  // and bad ground underfoot.
  const myBand = state.foot ? state.foot.range : me.range;
  const myCover = coverAt(state.field, myBand, 'union');
  const theirCover = chosen ? coverAt(state.field, chosen.range, 'npc') : null;
  const groundHazard = hazardAt(state.field, myBand);

  /** One attack: roll, Push and consequence all resolve before the next tick. */
  const fire = (weaponId: string) => {
    const current = live.current;
    const meNow = player(current);
    const weapon = meNow.weapons.find((w) => w.id === weaponId);
    const targetUnit = current.units.find((u) => u.id === target) ?? null;
    const firedAt = performance.now();
    if (!liveNow || locked || !weapon || !targetUnit) return;
    if (!canFire(weapon, meNow, targetUnit, cool.current[weaponId], firedAt)) return;

    const result = fireNow(
      current,
      targetUnit.id,
      weaponId,
      pushArmed,
      penalty + squallAim(current),
      introById(current.intro).aim,
    );
    live.current = result.state;
    setState(() => result.state);
    if (!result.shot) return;
    // The first shot is the lesson: the coach card has done its job.
    setCoachOpen(false);
    const beat = beatFor(current, result.state, result.shot);
    if (beat) playBeat(beat);
    // One trigger at a time: the frame settles before the next barrel speaks.
    cool.current = rearmVolley(meNow.weapons, cool.current, firedAt, weaponId);
    playShot(result.shot);
    recording.current = record(recording.current, elapsed.current, {
      kind: 'fire',
      target: targetUnit.id,
      weapon: weaponId,
      push: pushArmed,
    });
    audio.shot(weapon.heat ?? 0);
    window.setTimeout(() => {
      if (result.shot && (result.shot.band === 'failure' || result.shot.band === 'cascade')) return;
      audio.hit();
    }, 90);
  };

  const usePilotAbility = (name: string) => {
    if (!liveNow) return;
    const next = useAbility(live.current, name);
    if (next === live.current) return;
    live.current = next;
    setState(() => next);
    audio.click();
  };

  const useMountedGear = (name: string) => {
    if (!liveNow) return;
    const next = useGear(live.current, name);
    if (next === live.current) return;
    live.current = next;
    setState(() => next);
    audio.click();
  };

  const onFoot = (action: FootAction) => {
    if (!liveNow) return;
    const next = footAction(live.current, action);
    if (next === live.current) return;
    live.current = next;
    setState(() => next);
    audio.click();
  };

  const climbOut = () => {
    if (!liveNow) return;
    const next = dismount(live.current);
    if (next === live.current) return;
    live.current = next;
    setState(() => next);
    audio.click();
  };

  const climbIn = () => {
    if (!liveNow) return;
    const next = remount(live.current);
    if (next === live.current) return;
    live.current = next;
    setState(() => next);
    audio.click();
  };

  const move = (direction: 'closer' | 'further') => {
    if (!liveNow || locked || performance.now() < moveReady.current) return;
    const next = moveNow(live.current, direction);
    if (next === live.current) return;
    moveReady.current = performance.now() + MOVE_COOLDOWN_MS;
    live.current = next;
    setState(() => next);
    recording.current = record(recording.current, elapsed.current, { kind: 'move', direction });
    audio.click();
  };

  const rollOut = () => {
    resumeAudio();
    audio.click();
    // The brief card's choice lands now, once, so the ground matches the plan.
    const next = applyIntro(live.current, pickedIntro);
    live.current = next;
    setState(() => next);
    setStarted(true);
  };

  // How the crew goes in, chosen on the brief card. Roll out applies it.
  const chooseIntro = (id: IntroId) => {
    if (started) return;
    setPickedIntro(id);
    audio.click();
  };

  /** Answers the event on screen inside its window; the counter-move lands at once. */
  const answerNow = () => {
    if (!liveNow) return;
    const answered = answerEvent(live.current);
    if (answered.state === live.current) return;
    live.current = answered.state;
    setState(() => answered.state);
    const line = answered.line;
    if (line) setEventBanner((banner) => (banner ? { ...banner, line } : banner));
    audio.click();
  };

  // What the crew does with the field, chosen before they come home.
  const chooseOutro = (id: OutroId) => {
    setState((s) => ({ ...s, outro: id }));
    audio.click();
  };

  const payout =
    outroSalvage(state.scrap, state.outro).reduce((n, pile) => n + pile.amount, 0) +
    (outroFlat(state.outro)?.amount ?? 0);

  const toggleMute = () => {
    const next = !mute;
    setMute(next);
    setMuted(next);
    if (!next) {
      resumeAudio();
      audio.click();
      // Sound was started while muted: the fight bed comes up now.
      if (liveNow) startBed();
    }
  };

  /** The seed and every pressed input in a link: anyone can watch the fight. */
  const copyShareLink = () => {
    const link = `${window.location.origin}${window.location.pathname}${shareFight(recording.current)}`;
    const note = `Fight link ready \u00b7 seed ${state.seed} \u00b7 ${recording.current.events.length} events`;
    const fallback = () => {
      window.prompt('Copy this fight link', link);
      setLogNote(note);
    };
    if (navigator.clipboard?.writeText) {
      navigator.clipboard.writeText(link).then(() => setLogNote(`${note} \u00b7 copied`), fallback);
    } else {
      fallback();
    }
  };

  const saveFightLog = () => {
    const text = serialise(recording.current);
    const blob = new Blob([text], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `salvage-union-${state.title.toLowerCase().replace(/[^a-z0-9]+/g, '-')}-${state.seed}.json`;
    link.click();
    URL.revokeObjectURL(url);
    setLogNote(`Replay saved · seed ${state.seed} · ${recording.current.events.length} events`);
  };

  const bandCount = (band: string) =>
    state.units.filter((u) => u.range === band && !u.destroyed).length;

  // The intros this job offers: the shared ones plus the ones only this site knows.
  const intros = introsFor(state.site);
  // The event on screen can still be answered while its offer has time left.
  const offer = state.eventOffer && state.eventOffer.left > 0 && eventBanner?.id === state.eventOffer.id ? state.eventOffer : null;

  const holdProgress =
    objective.kind === 'survive' ? `${Math.min(state.volleys, objective.volleys)}/${objective.volleys}` : null;

  return (
    <main className={`stage ${reduced ? 'calm' : ''}`}>
      <World
        mode="battle"
        className="stage-world"
        units={state.units}
        playerId={state.playerId}
        target={target}
        onPick={setTarget}
        shot={reduced ? null : fx}
        beat={reduced ? null : worldBeat}
        field={state.field}
      />
      <div className="stage-grade" aria-hidden="true" />

      <header className="hud-top">
        <div className="hud-chips">
          <span className={`live-dot ${liveNow ? '' : 'off'}`} />
          <b className="live-tag">{liveNow ? 'LIVE' : paused ? 'PAUSED' : engaged ? 'STANDBY' : state.status === 'won' ? 'CLEAR' : 'OFF AIR'}</b>
          <span className="hud-chip">{state.title}</span>
          <span className="hud-chip obj">
            {objectiveLabel(objective)}
            {holdProgress ? ` · ${holdProgress}` : ''}
          </span>
          <span className={`hud-chip ${chosen ? 'hot' : ''}`}>
            {chosen ? `TARGET · ${chosen.name}` : 'NO TARGET'}
          </span>
          {state.road && <span className="hud-chip">{`ROAD · ${roadLabel(state.road)}`}</span>}
          {isDark(sky) && (
            <span className={`hud-chip ${penalty ? 'alarm' : ''}`}>
              {penalty ? `${darkWord(sky).toUpperCase()} · −${penalty} TO HIT` : `${lampsOn ? 'FLOODLIGHTS' : 'SCANNER'} · FIELD LIT`}
            </span>
          )}
          {myCover && (
            <span className="hud-chip">{`COVER · −${COVER_SAVE[myCover.kind]} TO HIT`}</span>
          )}
          {theirCover && (
            <span className="hud-chip hot">{`TARGET IN COVER · −${COVER_SAVE[theirCover.kind]}`}</span>
          )}
          {groundHazard && (
            <span className="hud-chip alarm">
              {groundHazard.kind === 'fire' ? 'BURNING GROUND' : 'UNSTABLE GROUND'}
            </span>
          )}
          {me.shutdown && (
            <span className="hud-chip alarm">
              REACTOR DOWN{me.rebootFor ? ` · ${me.rebootFor.toFixed(1)}s` : ''}
            </span>
          )}
          {(state.squallFor ?? 0) > 0 && (
            <span className="hud-chip alarm">SQUALL · −2 TO HIT · {Math.ceil(state.squallFor ?? 0)}s</span>
          )}
          {state.pilot.frozenFor ? <span className="hud-chip alarm">FROZEN</span> : null}
          {state.pilot.flightFor ? <span className="hud-chip alarm">FALLING BACK</span> : null}
          {state.foot ? <span className="hud-chip hot">ON FOOT · {state.foot.range}</span> : null}
          {state.foot?.hidden ? <span className="hud-chip">HIDDEN</span> : null}
        </div>
        <div className="hud-top-right">
          <button
            className={`hud-btn ${pushArmed ? 'armed' : ''}`}
            onClick={() => {
              setPushArmed((v) => !v);
              audio.click();
            }}
            title="Every shot rerolls at +2 Heat and a Reactor Overload Check"
          >
            Push {pushArmed ? 'armed' : 'off'}
          </button>
          <button
            className="hud-btn feed-toggle"
            onClick={() => {
              setFeedOpen((v) => !v);
              audio.click();
            }}
            aria-pressed={feedOpen}
          >
            {feedOpen ? 'Hide feed' : 'Feed'}
          </button>
          <button
            className="hud-btn"
            onClick={() => {
              setPaused((v) => !v);
              audio.click();
            }}
            disabled={!started || !engaged}
          >
            {paused ? 'Resume' : 'Pause'}
          </button>
          <button className="hud-btn" onClick={toggleMute} title="Sound effects, generated in the browser">
            {mute ? 'Sound off' : 'Sound on'}
          </button>
          <button className="hud-btn" onClick={() => setSheetsOpen((v) => !v)}>
            {sheetsOpen ? 'Close sheets' : 'Sheets'}
          </button>
          <button className="hud-btn" onClick={onReturn}>
            Leave
          </button>
        </div>
      </header>

      <aside className="hud-targets">
        <h2>Opposition</h2>
        {state.units
          .filter((u) => u.side === 'npc')
          .map((u) => {
            const max = u.kind === 'mech' ? u.maxSp : u.maxHp;
            const value = u.kind === 'mech' ? u.sp : u.hp;
            const pct = max > 0 ? Math.max(0, Math.min(100, (value / max) * 100)) : 0;
            const down = u.destroyed || u.inoperable;
            return (
              <button
                key={u.id}
                className={`foe ${target === u.id ? 'on' : ''} ${down ? 'down' : ''}`}
                onClick={() => setTarget(u.id)}
                disabled={down}
              >
                <span className="foe-name">{u.name}</span>
                <span className="foe-band">{down ? 'down' : u.range}</span>
                <span className="foe-bar">
                  <i style={{ width: `${pct}%` }} />
                </span>
                <span className="foe-num">
                  {value}/{max} {u.kind === 'mech' ? 'SP' : 'HP'}
                </span>
              </button>
            );
          })}
        <div className="hud-bands">
          {RANGE_BANDS.map((band) => (
            <span key={band} className={me.range === band ? 'on' : ''}>
              {band.slice(0, 3).toUpperCase()}
              <em>{bandCount(band) || ''}</em>
            </span>
          ))}
        </div>
      </aside>

      {feedOpen && (
        <aside className="hud-feed" aria-live="polite">
          <h2>Feed</h2>
          {state.log
            .slice(-10)
            .reverse()
            .map((line) => (
              <p key={line.id} className={`line ${line.tone}`}>
                {line.text}
              </p>
            ))}
        </aside>
      )}

      {eventBanner && (
        <div className="hud-event" role="status">
          <span className="threat-tag">EVENT</span>
          <strong>{eventBanner.name}</strong>
          <span className="threat-note">{eventBanner.line}</span>
          {offer && (
            <button className="hud-btn event-answer" onClick={answerNow} title={offer.note}>
              {offer.label} <em>{Math.ceil(offer.left)}s</em>
            </button>
          )}
          {offer && <span className="event-note">{offer.note}</span>}
        </div>
      )}

      {coach && coachOpen && liveNow && (
        <aside className="hud-coach" role="note">
          <span className="brief-kicker">First job &middot; how a fight runs</span>
          <p>
            <b>Shots recycle.</b> The frame settles for 2.2 s after any shot, and a hot gun takes 4.4 s or more. The bar
            on the weapon shows the wait.
          </p>
          <p>
            <b>Heat vents on its own.</b> Push buys a reroll for 2 Heat; at the Heat Cap the reactor may shut down.
          </p>
          <p>
            <b>They fire every 6 s.</b> The INCOMING card names the frame and its weapon before it lands.
          </p>
          <button className="ghost" onClick={() => setCoachOpen(false)}>
            Got it
          </button>
        </aside>
      )}

      {armed && threat && !paused && (
        <div className={`hud-threat ${threat.weapon ? 'hot' : ''}`} key={threat.actorId}>
          <span className="threat-tag">INCOMING</span>
          <strong>{threat.name}</strong>
          <span className="threat-note">
            {threat.weapon ? `${threat.weapon} · ${threat.note}` : threat.note}
          </span>
          <i className="threat-timer" aria-hidden="true" />
        </div>
      )}

      {fx && !beatFx && (
        <div className={`hud-roll ${fx.band}`} key={fx.n}>
          <span className="roll-who">{fx.by === 'npc' ? 'INCOMING' : 'YOU FIRED'}</span>
          <strong>{fx.roll}</strong>
          <span className="roll-band">{BAND_LABEL[fx.band]}</span>
          <span className="roll-weapon">{fx.weapon}</span>
        </div>
      )}

      <section className="hud-rail">
        <div className="rail-pilot">
          <h3>{me.name}</h3>
          <span className="rail-sub">
            {pregen?.callsign ?? 'Pilot'} · {pregen?.role ?? 'Wastelander'}
          </span>
          <div className="rail-gauges">
            <Gauge label="Structure" value={Math.round(me.sp)} max={me.maxSp} tone="sp" />
            <Gauge label="Heat" value={Math.round(me.heat)} max={me.heatCap} tone="heat" />
            <Gauge label="Energy" value={Math.floor(me.ep)} max={me.maxEp} tone="ep" />
            <Gauge label="Pilot HP" value={Math.round(state.pilot.hp)} max={state.pilot.maxHp} tone="hp" />
            <Gauge label="AP" value={Math.floor(state.pilot.ap)} max={state.pilot.maxAp} tone="ep" />
          </div>
        </div>

        <ul className="rail-weapons">
          {me.weapons.map((w) => {
            const ready = liveNow && canFire(w, me, chosen, cool.current[w.id], now);
            const charge = weaponCharge(w, cool.current[w.id], now);
            return (
              <li key={w.id}>
                <button
                  className={`weapon ${ready ? 'ready' : ''} ${me.extraAction ? 'surge' : ''}`}
                  onClick={() => fire(w.id)}
                  disabled={!ready || locked || !!state.foot}
                  title={me.extraAction ? 'Reactor Overdrive: the next shot skips its recycle' : w.name}
                >
                  <span className="w-dmg">{w.damage}</span>
                  <span className="w-body">
                    <strong>{w.name}</strong>
                    <span className="ladder">
                      {RANGE_BANDS.map((band) => (
                        <i
                          key={band}
                          className={band === w.range ? 'at' : rangeIndex(band) < rangeIndex(w.range) ? 'in' : ''}
                        >
                          {band[0]}
                        </i>
                      ))}
                      {w.heat ? <em>+{w.heat}H</em> : null}
                    </span>
                  </span>
                  <span className="w-charge" style={{ width: `${charge}%` }} />
                </button>
              </li>
            );
          })}
        </ul>

        <div className="rail-actions">
          {state.foot ? (
            <>
              <button className="hud-btn action" onClick={() => onFoot('move')} disabled={!liveNow || locked}>
                Move <em>{FOOT_COST.move} AP</em>
              </button>
              <button
                className="hud-btn action"
                onClick={() => onFoot('hide')}
                disabled={!liveNow || locked || state.foot.hidden}
              >
                Hide <em>{FOOT_COST.hide} AP</em>
              </button>
              <button className="hud-btn action" onClick={() => onFoot('hack')} disabled={!liveNow || locked}>
                Hack <em>{FOOT_COST.hack} AP</em>
              </button>
              <button className="hud-btn action" onClick={() => onFoot('repair')} disabled={!liveNow || locked}>
                Repair <em>{FOOT_COST.repair} AP</em>
              </button>
              <button className="hud-btn action" onClick={climbIn} disabled={!liveNow || locked}>
                Remount
              </button>
            </>
          ) : (
            <button
              className="hud-btn action"
              onClick={climbOut}
              disabled={!liveNow || locked || me.destroyed || me.inoperable}
              title="Leave the cockpit and act on foot"
            >
              Dismount <em>free</em>
            </button>
          )}
          {!state.foot &&
            state.abilities
              .filter((a) => a.effect)
              .map((a) => (
                <button
                  key={a.name}
                  className="hud-btn action"
                  onClick={() => usePilotAbility(a.name)}
                  disabled={!liveNow || state.usedAbilities.includes(a.name) || state.pilot.ap < a.cost}
                  title={a.text}
                >
                  {a.name} <em>{a.cost} AP</em>
                </button>
              ))}
          {!state.foot &&
            gearActions.map((name) => (
              <button
                key={name}
                className="hud-btn action"
                onClick={() => useMountedGear(name)}
                disabled={!liveNow || state.usedGear.includes(name) || me.ep < (GEAR[name]?.action?.ep ?? 0)}
                title={GEAR[name]?.detail}
              >
                {name} <em>{GEAR[name]?.action?.ep ?? 0} EP</em>
              </button>
            ))}
        </div>

        <div className="rail-move">
          <button className="hud-btn" onClick={() => move('closer')} disabled={!liveNow || locked || !!state.foot}>
            Advance
          </button>
          <button className="hud-btn" onClick={() => move('further')} disabled={!liveNow || locked || !!state.foot}>
            Fall back
          </button>
          <span className="rail-legal">Powered by Salvage · OGL 1.0b</span>
        </div>
      </section>

      {sheetsOpen && (
        <div className="hud-sheets">
          <Sheets pregenId={state.playerId.replace('union-', '')} mounted={[...me.systems, ...me.modules]} />
        </div>
      )}

      {paused && engaged && (
        <div className="stage-pause" role="status">
          <strong>PAUSED</strong>
          <span>The opposition is holding fire.</span>
        </div>
      )}

      {!started && engaged && (
        <div className="stage-modal">
          <div className="modal brief-card">
            <span className="brief-kicker">Action scene &middot; how you go in</span>
            <h2>{state.title}</h2>
            <p className="brief-objective">{objectiveLabel(objective)}</p>
            <ul className="brief-foes">
              {state.units
                .filter((u) => u.side === 'npc')
                .map((u) => (
                  <li key={u.id}>
                    <strong>{u.name}</strong>
                    <span>
                      {u.kind === 'mech' ? `${u.maxSp} SP` : `${u.maxHp} HP`} · {u.range}
                    </span>
                  </li>
                ))}
            </ul>
            {state.rival && (
              <p className="brief-hint hot">
                Rival on the field: {state.rival.boss} of {state.rival.crew}. &ldquo;{state.rival.line}&rdquo;
              </p>
            )}
            <div className="pick" role="radiogroup" aria-label="How you go in">
              {intros.map((option) => (
                <button
                  key={option.id}
                  className={'pick-card' + (pickedIntro === option.id ? ' on' : '')}
                  role="radio"
                  aria-checked={pickedIntro === option.id}
                  onClick={() => chooseIntro(option.id)}
                >
                  <span className="pick-kicker">{option.kicker}</span>
                  <strong>{option.name}</strong>
                </button>
              ))}
            </div>
            <p className="brief-hint">{introById(pickedIntro).line}</p>
            <p className="brief-hint hot">{introById(pickedIntro).effect}</p>
            {groundHazard && (
              <p className="brief-hint">
                {groundHazard.kind === 'fire' ? 'Fire' : 'Collapsing ground'} at {myBand} Range bites every few seconds.
              </p>
            )}
            <div className="modal-actions">
              <button className="primary" onClick={rollOut}>
                Roll out
              </button>
            </div>
          </div>
        </div>
      )}

      {beatFx && (
        <div className={`hud-beat ${beatFx.kind}`} key={beatFx.n} role="status">
          <i className="beat-bar top" aria-hidden="true" />
          <i className="beat-bar bottom" aria-hidden="true" />
          <div className="beat-copy">
            <span className="beat-kicker">{beatLabel(beatFx.kind, state.status === 'won')}</span>
            <strong>{state.units.find((u) => u.id === beatFx.target)?.name ?? 'The hit'}</strong>
            <span className="beat-note">
              {beatFx.weapon}
              {beatFx.by === 'npc' ? ' · incoming' : ''}
            </span>
          </div>
        </div>
      )}

      {state.phase === 'aftermath' && !beatFx && (
        <div className="stage-modal">
          <div className="modal result-card">
            <h2>{state.status === 'won' ? 'Job done' : 'Driven off'}</h2>
            <p className="muted small">{objectiveLabel(objective)}</p>
            <p className="muted small">
              {state.status === 'won'
                ? 'The wrecks are on the field. What you take home is your choice.'
                : 'The opposition holds the field. You limp home with what you carried.'}
            </p>
            {state.scrap.length > 0 && (
              <ul className="scrap">
                {outroSalvage(state.scrap, state.outro).map((s) => (
                  <li key={s.source}>
                    <strong>{s.source}</strong>
                    <span>
                      {s.amount} scrap &middot; Tech {s.tech}
                    </span>
                  </li>
                ))}
              </ul>
            )}
            <span className="brief-kicker">After the fight</span>
            <div className="pick" role="radiogroup" aria-label="What you do with the field">
              {OUTROS.map((option) => (
                <button
                  key={option.id}
                  className={'pick-card' + (outro.id === option.id ? ' on' : '')}
                  role="radio"
                  aria-checked={outro.id === option.id}
                  onClick={() => chooseOutro(option.id)}
                >
                  <span className="pick-kicker">{option.kicker}</span>
                  <strong>{option.name}</strong>
                </button>
              ))}
            </div>
            <p className="brief-hint">{outro.line}</p>
            <p className="brief-hint hot">
              {outro.effect}
              {state.status === 'won' ? ` Pays ${payout} scrap.` : ''}
            </p>
            {state.pilot.hp <= 0 && (
              <p className="hint">
                The Pilot is out cold. A week in the Medbay brings them back; the sheet cannot deploy until then.
              </p>
            )}
            <div className="modal-actions">
              <button className="ghost" onClick={copyShareLink}>
                Copy fight link
              </button>
              <button className="ghost" onClick={saveFightLog}>
                Save fight log
              </button>
              <button className="primary" onClick={onReturn}>
                Return to the crawler
              </button>
            </div>
            {logNote && <p className="hint ok">{logNote}</p>}
          </div>
        </div>
      )}
    </main>
  );
}
