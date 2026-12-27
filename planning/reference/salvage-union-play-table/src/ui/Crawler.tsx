import { useEffect, useRef, useState } from 'react';
import { SITES, WORLD_NPCS } from '../data/world';
import { pregenById } from '../data/pregens';
import { bankTotal, deployable, exportSave, importSave, type Campaign } from '../engine/campaign';
import type { Mission } from '../engine/missions';
import { parseRecording, type FightRecording } from '../engine/recorder';
import type { RunRecord } from '../engine/record';
import { QUALITY, QUALITY_ORDER, loadQuality, saveQuality, savedQuality, type Quality } from '../world/quality';
import type { CrawlerView, RoomState } from '../world/crawler';
import { conditionLabel, conditionsFor } from '../world/conditions';
import { Gauge } from './Instruments';
import { World } from './World';
import { mechSpecFor } from '../three/mechSpec';
import Dialog from './crawler/Dialog';
import JobBoard from './crawler/JobBoard';
import MechBay from './crawler/MechBay';
import Downtime from './crawler/Downtime';
import Workshop from './crawler/Workshop';
import Sites from './crawler/Sites';
import Log from './crawler/Log';

interface Props {
  campaign: Campaign;
  /** The record kept across runs, for the run-over screen. */
  record: RunRecord;
  onChange: (c: Campaign) => void;
  /** `from` is the room the crew deployed from; the bridge fights on its holomap. */
  onDeploy: (encounterId: string, seed: number, mission: Mission | undefined, from: CrawlerView) => void;
  onReset: () => void;
  onReplay: (recording: FightRecording) => void;
  /** The room to come home to, after a job. */
  startView?: CrawlerView;
  /** What happened out there, shown once the crew is back aboard. */
  arrive?: string | null;
}

type PanelId = 'board' | 'bay' | 'downtime' | 'workshop' | 'sites' | 'log' | 'files' | 'display';

// The rooms inside the crawler are part of the game: each one opens the module
// that belongs to it, so the bridge, the cantina and the bay are places you go.
const ROOMS: Record<
  Exclude<CrawlerView, 'exterior'>,
  { label: string; title: string; line: string; panel: PanelId; action: string }
> = {
  bridge: {
    label: 'Bridge',
    title: 'Command bay',
    line: 'The holomap table, the survey gear, and the crew who decide where 240 people walk next.',
    panel: 'sites',
    action: 'Open the sites',
  },
  cantina: {
    label: 'Cantina',
    title: 'Cantina',
    line: 'Food, water purifiers, and the rumours that decide where the next salvage run goes.',
    panel: 'downtime',
    action: 'Take downtime',
  },
  mechbay: {
    label: 'Mech bay',
    title: 'Mech bay',
    line: 'Your bay, your Mech, and the spares and scrap that keep it walking.',
    panel: 'bay',
    action: 'Fit out the Mech',
  },
};

const VIEWS: CrawlerView[] = ['exterior', 'bridge', 'cantina', 'mechbay'];

export default function Crawler({ campaign, record, onChange, onDeploy, onReset, onReplay, startView = 'exterior', arrive = null }: Props) {
  const pregen = pregenById(campaign.pilotId);
  const [panel, setPanel] = useState<PanelId | null>(null);
  const [seed, setSeed] = useState(() => Math.floor(Math.random() * 90000) + 10000);
  const [note, setNote] = useState<string | null>(arrive);
  // How much of the town the hub builds. Saved in this browser.
  const [quality, setQuality] = useState<Quality>(() => loadQuality());
  // Where the camera stands: outside the hull, or in one of its rooms.
  const [view, setView] = useState<CrawlerView>(startView);
  // Close the popup on a choice, so the hub itself shows the new detail.
  const choose = (next: Quality) => {
    setQuality(next);
    saveQuality(next);
    setPanel(null);
  };
  // A first visit is measured: a slow machine gets a lighter hub without the
  // player having to find the display setting.
  const autoTried = useRef(false);
  const handleSlow = () => {
    if (autoTried.current) return;
    autoTried.current = true;
    if (savedQuality()) return;
    if (quality === 'high' || quality === 'gpu') {
      const next: Quality = quality === 'gpu' ? 'high' : 'low';
      setQuality(next);
      saveQuality(next);
      setNote(`Display set to ${QUALITY[next].label}: the hub was slow to draw.`);
    }
  };
  // Keyboard: 1-4 walk, Escape closes a panel.
  useEffect(() => {
    const onKey = (event: KeyboardEvent) => {
      const target = event.target as HTMLElement | null;
      if (target && /^(INPUT|TEXTAREA|SELECT)$/.test(target.tagName)) return;
      if (event.key === 'Escape') setPanel(null);
      const index = Number(event.key) - 1;
      if (index >= 0 && index < VIEWS.length) setView(VIEWS[index]);
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);
  const fileRef = useRef<HTMLInputElement>(null);
  const logRef = useRef<HTMLInputElement>(null);

  if (!pregen) {
    return (
      <main className="crawler">
        <section className="panel">
          <h2>This run is unreadable</h2>
          <p className="muted">The crawler sheet references a Pilot that is not in this build.</p>
          <button className="primary" onClick={onReset}>
            Start a new run
          </button>
        </section>
      </main>
    );
  }

  const mech = pregen.mech;

  // A dead Pilot ends the run: the crawler shows the final log and the record
  // across runs, and the only way on is a new crew.
  if (campaign.dead) {
    return (
      <main className="crawler run-over">
        <div className="crawler-grade" aria-hidden="true" />
        <section className="run-over-card">
          <span className="brief-kicker">
            Crawler #279 &middot; Week {campaign.week}
          </span>
          <h2>{pregen.callsign} is gone</h2>
          <p className="muted small">
            The {mech.name} came home empty, and {pregen.callsign} did not come home at all. This crew&rsquo;s run is
            over.
          </p>
          <h3>Final log</h3>
          <ul className="run-over-log">
            {campaign.log
              .slice(-8)
              .reverse()
              .map((line, i) => (
                <li key={`${line.week}-${i}`}>
                  <b>Week {line.week}</b> {line.text}
                </li>
              ))}
          </ul>
          <h3>The record so far</h3>
          <dl className="run-over-record">
            <div>
              <dt>Crews played</dt>
              <dd>{record.runs}</dd>
            </div>
            <div>
              <dt>Jobs won</dt>
              <dd>{record.wins}</dd>
            </div>
            <div>
              <dt>Jobs lost</dt>
              <dd>{record.losses}</dd>
            </div>
            <div>
              <dt>Best week</dt>
              <dd>{record.bestWeek}</dd>
            </div>
            <div>
              <dt>Best haul</dt>
              <dd>{record.bestHaul} scrap</dd>
            </div>
          </dl>
          <div className="modal-actions">
            <button className="primary" onClick={onReset}>
              Start a new crew
            </button>
          </div>
        </section>
      </main>
    );
  }

  // What the rooms show about this week: the bank, the counter and the names.
  const roomState: RoomState = {
    scrap: bankTotal(campaign.scrap),
    fed: campaign.upkeepPaid,
    pins: Object.keys(campaign.standing).length,
  };
  const lastLog = campaign.log[campaign.log.length - 1]?.text ?? null;
  // The week brings its own light and weather, outside and in the field.
  const conditions = conditionsFor(campaign.week);
  // What the run has bolted on, in mount order: the bay shows this fit.
  const fit = [...campaign.systems, ...campaign.modules];
  const mounted = fit.length;
  // Any missing plate shows on the frame in the bay, not only a wreck.
  const damaged = campaign.sp < mech.maxSp;
  const canDeploy = deployable(campaign);
  const close = () => setPanel(null);
  // The bay sheet is about the frame standing in the bay, so opening it walks you
  // into that room: the scene behind the sheet is the Mech you are fitting.
  const openPanel = (id: PanelId) => {
    if (id === 'bay') setView('mechbay');
    setPanel(id);
  };

  const exportRun = () => {
    const blob = new Blob([exportSave(campaign)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `salvage-union-${campaign.pilotId}-week-${campaign.week}.json`;
    link.click();
    URL.revokeObjectURL(url);
    close();
    setNote(`Save exported for week ${campaign.week}.`);
  };

  const loadLog = async (file: File) => {
    const recording = parseRecording(await file.text());
    if (recording) onReplay(recording);
    else setNote('That file is not a Salvage Union fight log.');
  };

  const loadRun = async (file: File) => {
    const loaded = importSave(await file.text());
    if (loaded) {
      onChange(loaded);
      setNote(`Save imported: ${loaded.pilotId}, week ${loaded.week}.`);
    } else {
      setNote('That file is not a Salvage Union save.');
    }
  };

  const modules: { id: PanelId; kicker: string; title: string }[] = [
    { id: 'display', kicker: 'Display', title: QUALITY[quality].label },
    // A damaged frame says so on the dock, where the repair is actually made.
    damaged
      ? { id: 'bay', kicker: 'Repair', title: `${campaign.sp}/${mech.maxSp} SP` }
      : { id: 'bay', kicker: 'Mech bay', title: mech.name },
    { id: 'downtime', kicker: 'Downtime', title: campaign.upkeepPaid ? 'Crawler fed' : 'Upkeep due' },
    { id: 'workshop', kicker: 'Workshop', title: 'Craft parts' },
    { id: 'sites', kicker: 'Sites', title: `${WORLD_NPCS.length} faces` },
    { id: 'log', kicker: 'Log', title: `${campaign.log.length} ${campaign.log.length === 1 ? 'entry' : 'entries'}` },
  ];

  return (
    <main className="crawler">
      <World
        key={quality}
        mode="crawler"
        className="crawler-bg"
        quality={quality}
        view={view}
        roomState={roomState}
        conditions={conditions}
        lit={fit.includes('Floodlights')}
        onDoor={setView}
        onMech={() => openPanel('bay')}
        onSlow={handleSlow}
        spec={mechSpecFor(mech.name)}
        damaged={damaged}
        gear={fit}
      />
      <div className="crawler-grade" aria-hidden="true" />
      {conditions.weather === 'dust' && <div className="crawler-weather" aria-hidden="true" />}

      <header className="crawler-hud">
        <div>
          <span className="brief-kicker">
            Crawler #279 &middot; Week {campaign.week}
          </span>
          <h2>
            {pregen.callsign} <span>in the {mech.name}</span>
          </h2>
        </div>
        <div className="crawler-hud-actions">
          <span className="saved-pip" title="This run is saved to this browser">
            saved
          </span>
          <input
            ref={fileRef}
            type="file"
            accept="application/json,.json"
            className="visually-hidden"
            onChange={(ev) => {
              const file = ev.target.files?.[0];
              if (file) void loadRun(file);
              ev.target.value = '';
            }}
          />
          <input
            ref={logRef}
            type="file"
            accept="application/json,.json"
            className="visually-hidden"
            onChange={(ev) => {
              const file = ev.target.files?.[0];
              if (file) void loadLog(file);
              ev.target.value = '';
            }}
          />
          <button className="ghost" onClick={() => setPanel('files')}>
            Files
          </button>
        </div>
      </header>

      <section className="crawler-vitals">
        <div className="gauges">
          <Gauge label="Structure" value={campaign.sp} max={mech.maxSp} tone="sp" />
          <Gauge label="Pilot HP" value={campaign.pilotHp} max={pregen.pilot.hp} tone="hp" />
          <Gauge label="Stress" value={campaign.pilotStress} max={pregen.pilot.stress} tone="stress" />
        </div>
        <div className="crawler-facts">
          <span>
            <b>{bankTotal(campaign.scrap)}</b> scrap
          </span>
          <span>{campaign.upkeepPaid ? 'Upkeep paid' : 'Upkeep due'}</span>
          <span>{conditionLabel(conditions)}</span>
          <span>{campaign.board.length} jobs</span>
          <span>{mounted} mounted</span>
          <span>{canDeploy ? 'Ready to deploy' : campaign.pilotHp <= 0 ? 'Pilot in Medbay' : 'Chassis wrecked'}</span>
          <span title={`Rival crew: ${campaign.rival.boss} of ${campaign.rival.crew}`}>
            {campaign.rival.crew} &middot; {campaign.rival.jobs} jobs
          </span>
        </div>
      </section>

      {note && <p className="hint ok crawler-note">{note}</p>}

      {view !== 'exterior' && (
        <section className="crawler-room" aria-live="polite">
          <div>
            <span className="brief-kicker">
              Inside &middot; {ROOMS[view].title}
            </span>
            <p>{ROOMS[view].line}</p>
            {view === 'bridge' && (
              <p className="crawler-room-fit">
                {roomState.pins
                  ? `${roomState.pins} of the faces out there will take your word`
                  : 'No standing yet: every face out there is a stranger'}
              </p>
            )}
            {view === 'cantina' && (
              <>
                <p className="crawler-room-fit">
                  {roomState.fed ? 'The counter is serving.' : 'The counter is cold: upkeep is due.'}
                </p>
                {lastLog && <p className="crawler-room-line">{lastLog}</p>}
              </>
            )}
            {view === 'mechbay' && (
              <p className="crawler-room-fit">
                {fit.length ? `Mounted: ${fit.join(' \u00b7 ')}` : 'Bare chassis: no Systems or Modules bolted on.'}
              </p>
            )}
            <p className="crawler-room-hint">Drag to look around, or click a hatch to walk on.</p>
          </div>
          <button className="ghost" onClick={() => openPanel(ROOMS[view].panel)}>
            {ROOMS[view].action}
          </button>
        </section>
      )}

      {/* One decision at a time: a room shows its own action, and a sheet hides the rest. */}
      {!panel && (
        <nav className="crawler-walk" aria-label="Where you stand">
          {VIEWS.map((id) => (
            <button
              key={id}
              className={'walk-btn' + (id === view ? ' on' : '')}
              aria-pressed={id === view}
              onClick={() => setView(id)}
            >
              {id === 'exterior' ? 'Outside' : ROOMS[id].label}
            </button>
          ))}
        </nav>
      )}

      {!panel && (
        <nav className="crawler-dock" aria-label="Crawler modules">
          <button className="dock-btn deploy" onClick={() => openPanel('board')}>
            <span>Deploy</span>
            <strong>Take a job</strong>
          </button>
          {view === 'exterior' &&
            modules.map((module) => (
              <button key={module.id} className="dock-btn" onClick={() => openPanel(module.id)}>
                <span>{module.kicker}</span>
                <strong>{module.title}</strong>
              </button>
            ))}
        </nav>
      )}

      {panel === 'board' && (
        <Dialog kicker={`Week ${campaign.week}`} title="Job board" wide onClose={close}>
          <JobBoard
            campaign={campaign}
            seed={seed}
            onSeed={setSeed}
            canDeploy={canDeploy}
            onDeploy={(encounterId, nextSeed, mission) => onDeploy(encounterId, nextSeed, mission, view)}
          />
        </Dialog>
      )}

      {panel === 'bay' && (
        <Dialog kicker={mech.pattern} title="Mech bay" onClose={close}>
          <MechBay campaign={campaign} pregen={pregen} onChange={onChange} />
        </Dialog>
      )}

      {panel === 'downtime' && (
        <Dialog kicker={`Week ${campaign.week}`} title="Downtime" onClose={close}>
          <Downtime campaign={campaign} pregen={pregen} onChange={onChange} />
        </Dialog>
      )}

      {panel === 'workshop' && (
        <Dialog kicker="Craft" title="Workshop" wide onClose={close}>
          <Workshop campaign={campaign} onChange={onChange} />
        </Dialog>
      )}

      {panel === 'sites' && (
        <Dialog kicker="Open world" title="Sites and faces" wide onClose={close}>
          <Sites standing={campaign.standing} />
        </Dialog>
      )}

      {panel === 'log' && (
        <Dialog kicker="This run" title="Crawler log" onClose={close}>
          <Log campaign={campaign} />
        </Dialog>
      )}

      {panel === 'display' && (
        <Dialog kicker="This browser" title="Display" onClose={close}>
          <div className="jobs">
            {QUALITY_ORDER.map((id) => (
              <button
                key={id}
                className={'job' + (id === quality ? ' on' : '')}
                aria-pressed={id === quality}
                onClick={() => choose(id)}
              >
                <span className="job-name">{QUALITY[id].label}</span>
                <span className="job-note">{QUALITY[id].note}</span>
              </button>
            ))}
          </div>
          <p className="hint">
            Lower settings build less of the crawler, so the hub opens faster. The deck town is the slow part;
            Ultra-low drops it and keeps the hull and legs. The choice is saved in this browser.
          </p>
        </Dialog>
      )}

      {panel === 'files' && (
        <Dialog kicker="This browser" title="Run files" onClose={close}>
          <div className="jobs">
            <button
              className="job"
              onClick={() => {
                close();
                fileRef.current?.click();
              }}
            >
              <span className="job-name">Import save</span>
              <span className="job-note">load a run from a file</span>
            </button>
            <button
              className="job"
              onClick={() => {
                close();
                logRef.current?.click();
              }}
            >
              <span className="job-name">Replay log</span>
              <span className="job-note">watch a saved fight</span>
            </button>
            <button className="job" onClick={exportRun}>
              <span className="job-name">Export run</span>
              <span className="job-note">write this run to a file</span>
            </button>
            <button className="job hot" onClick={onReset}>
              <span className="job-name">New run</span>
              <span className="job-note">erase this one</span>
            </button>
          </div>
          <p className="hint">One run per browser. Export it to move it to another machine, or to keep a copy.</p>
        </Dialog>
      )}
    </main>
  );
}
