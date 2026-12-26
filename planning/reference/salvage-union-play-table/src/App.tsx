import { useEffect, useState } from 'react';
import { buildEncounter, encounterById } from './data/npcs';
import { siteById, worldNpc } from './data/world';
import { PREGENS, pregenById } from './data/pregens';
import {
  applyScene,
  campaignUnit,
  clearCampaign,
  loadCampaign,
  loadScene,
  newCampaign,
  pilotMaxHp,
  pilotStressCap,
  saveCampaign,
  saveScene,
  type Campaign,
} from './engine/campaign';
import { newScene, type SceneState } from './engine/scene';
import { startEvents } from './engine/events';
import { applyRoad } from './engine/road';
import { clearTrip, loadTrip, planTrip, saveTrip, tripArrived, type Trip } from './engine/travel';
import { buildField } from './engine/terrain';
import { missionPay, standingOf, type Mission } from './engine/missions';
import { readSharedFight, type FightRecording } from './engine/recorder';
import { loadRecord, recordOf, saveRecord, type RunRecord } from './engine/record';
import { rivalDue, rivalIntro, rivalUnit } from './engine/rival';
import Crawler from './ui/Crawler';
import Setup from './ui/Setup';
import Play from './ui/Play';
import Travel from './ui/Travel';
import Replay from './ui/Replay';
import type { CrawlerView } from './world/crawler';
import { conditionsFor } from './world/conditions';

export default function App() {
  // One run per browser: the crawler sheet is the save file. An unfinished
  // fight is saved beside it, so reloading resumes the ambush rather than
  // walking away from it. A fight link in the URL plays on its own stage.
  const [boot] = useState(() => ({
    campaign: loadCampaign(),
    scene: loadScene(),
    shared: readSharedFight(typeof window !== 'undefined' ? window.location.hash : ''),
    record: loadRecord(),
  }));
  const [campaign, setCampaign] = useState<Campaign | null>(boot.campaign);
  const [scene, setScene] = useState<SceneState | null>(boot.scene);
  const [resumed, setResumed] = useState(boot.scene !== null);
  // The crawler drives to the site in real time; the job starts on arrival.
  const [trip, setTrip] = useState<Trip | null>(() => loadTrip());
  // A loaded fight log plays on its own stage; it never touches the run.
  const [replay, setReplay] = useState<FightRecording | null>(boot.shared);
  // The record across runs, kept in this browser.
  const [record, setRecord] = useState<RunRecord>(boot.record);
  // The room the crew left from, and what they found when they came back.
  const [fightFrom, setFightFrom] = useState<CrawlerView>('exterior');
  const [arrive, setArrive] = useState<{ room: CrawlerView; note: string | null } | null>(null);

  useEffect(() => {
    if (campaign) saveCampaign(campaign);
  }, [campaign]);

  useEffect(() => {
    saveScene(scene);
  }, [scene]);

  /**
   * A finished run goes into the record once. A dead Pilot ends the run; the
   * Crawler shows the run-over screen, and the record is folded in here.
   */
  useEffect(() => {
    if (!campaign?.dead || campaign.recorded) return;
    const next = recordOf(record, campaign);
    setRecord(next);
    saveRecord(next);
    setCampaign({ ...campaign, recorded: true });
  }, [campaign, record]);

  const signOn = (pregenId: string) => {
    const pregen = PREGENS.find((p) => p.id === pregenId);
    if (pregen) setCampaign(newCampaign(pregen));
  };

  /** Builds the fight once the crawler has arrived at the site. */
  const launch = (run: Trip) => {
    if (!campaign) return;
    const pregen = pregenById(campaign.pilotId);
    if (!pregen) return;
    const mission = run.missionId ? campaign.board.find((m) => m.id === run.missionId) : undefined;
    const encounter = encounterById(run.encounterId);
    const patron = mission ? worldNpc(mission.patronId) : undefined;
    const pay = mission ? missionPay(mission, standingOf(campaign.standing, mission.patronId)) : null;
    const bonus =
      mission && pay
        ? { tech: pay.tech, amount: pay.amount, source: `${patron?.name ?? 'Contract'}: ${mission.title}` }
        : null;
    setFightFrom(run.from);
    // The rival turns up once it is far enough ahead of the crew, as an extra hostile.
    const rival = rivalDue(campaign.rival) ? campaign.rival : null;
    const units = buildEncounter(encounter.id);
    if (rival) units.push(rivalUnit(rival));
    // The road choice lands before the first shot; every job carries its own
    // mid-fight events, dealt from the same seed.
    let built = applyRoad(
      newScene(pregen, encounter.name, units, run.seed, {
        unit: campaignUnit(campaign, pregen),
        pilotHp: campaign.pilotHp,
        pilotStress: campaign.pilotStress,
        objective: encounter.objective,
        bonus,
        missionId: mission?.id,
        // The site's own events and intros, when this is a board job.
        site: mission?.siteId,
        pilotMaxHp: pilotMaxHp(campaign, pregen),
        pilotStressCap: pilotStressCap(campaign, pregen),
        bonusAp: campaign.bonusAp,
        // Cover and bad ground, laid out from the job and its seed.
        field: buildField(run.seed, encounter.id),
      }),
      run.roadOption,
    );
    if (rival) built = { ...built, rival: rivalIntro(rival) };
    setScene(startEvents(built));
    setResumed(false);
  };

  /**
   * The crew takes a job. The crawler drives first, on a real-time clock, and the
   * scene is built when it gets there.
   */
  const deploy = (encounterId: string, seed: number, mission: Mission | undefined, from: CrawlerView = 'exterior') => {
    if (!campaign) return;
    const site = mission ? siteById(mission.siteId) : undefined;
    const run = planTrip({
      encounterId,
      seed,
      missionId: mission?.id ?? null,
      from,
      to: site?.name ?? 'the wastes',
      siteId: mission?.siteId ?? encounterId,
      week: campaign.week,
    });
    saveTrip(run);
    setTrip(run);
  };

  /** The crew picks a way through the road dilemma. The clock is not touched. */
  const chooseRoad = (optionId: string) => {
    setTrip((prev) => {
      if (!prev) return prev;
      const next = { ...prev, roadOption: optionId };
      saveTrip(next);
      return next;
    });
  };

  /** The drive is over: the saved trip goes and the fight takes its place. */
  const finishTrip = (run: Trip) => {
    clearTrip();
    setTrip(null);
    launch(run);
  };

  const arriveAtSite = () => {
    if (trip) finishTrip(trip);
  };

  // A drive that finished while the page was closed starts its job at once.
  useEffect(() => {
    if (!trip) return;
    if (!campaign || tripArrived(trip)) finishTrip(trip);
  }, [trip, campaign]);

  const returnToCrawler = () => {
    let note: string | null = null;
    if (campaign && scene) {
      const pregen = pregenById(campaign.pilotId);
      if (pregen) {
        const next = applyScene(campaign, pregen, scene);
        setCampaign(next);
        // The scene writes the damage home in the log; that is the note the
        // crew reads when they walk back in.
        note = next.log[next.log.length - 1]?.text ?? null;
      }
    }
    setArrive({ room: fightFrom, note });
    setScene(null);
    setResumed(false);
  };

  /** Closing a replay also removes a fight link from the address bar. */
  const closeReplay = () => {
    setReplay(null);
    if (typeof window !== 'undefined' && window.location.hash.startsWith('#fight=')) {
      window.history.replaceState(null, '', window.location.pathname + window.location.search);
    }
  };

  const resetRun = () => {
    // A crew that is left before it dies still goes into the record.
    if (campaign && !campaign.recorded && campaign.scenes.length > 0) {
      const next = recordOf(record, campaign);
      setRecord(next);
      saveRecord(next);
    }
    clearCampaign();
    setScene(null);
    setTrip(null);
    clearTrip();
    setCampaign(null);
    setArrive(null);
  };

  // The week's light and weather, outside and in the field.
  const conditions = conditionsFor(campaign?.week ?? 1);

  return (
    <div
      className={`app${campaign && !scene && !replay && !trip ? ' app-hub' : ''}${trip ? ' app-travel' : ''}${
        !campaign ? ' app-setup' : ''
      }`}
    >
      <header className="topbar">
        <div className="brand">
          <span className="brand-mark">SU</span>
          <div>
            <h1>Play Table</h1>
            <p>Crawler, scrap and action scenes for Salvage Union</p>
          </div>
        </div>
        {scene && (
          <button className="ghost" onClick={returnToCrawler}>
            Leave scene
          </button>
        )}
      </header>

      {replay ? (
        <Replay recording={replay} onExit={closeReplay} />
      ) : scene ? (
        <Play
          state={scene}
          conditions={conditions}
          setState={(updater) => setScene((prev) => (prev ? updater(prev) : prev))}
          onReturn={returnToCrawler}
          resume={resumed}
          coach={!!campaign && campaign.scenes.length === 0}
        />
      ) : trip && campaign ? (
        <Travel
          trip={trip}
          conditions={conditions}
          mechName={pregenById(campaign.pilotId)?.mech.name ?? 'the Mech'}
          onRoad={chooseRoad}
          onArrive={arriveAtSite}
        />
      ) : campaign ? (
        <Crawler
          campaign={campaign}
          record={record}
          onChange={setCampaign}
          onDeploy={deploy}
          onReset={resetRun}
          onReplay={setReplay}
          startView={arrive?.room}
          arrive={arrive?.note}
        />
      ) : (
        <Setup onSignOn={signOn} record={record} />
      )}

      <footer className="legal">
        <p>
          Salvage Union is copyrighted by Leyline Press. Salvage Union and the &ldquo;Powered by Salvage&rdquo; logo are
          used with permission of Leyline Press, under the Salvage Union Open Game Licence 1.0b.
        </p>
        <p className="muted">
          Unofficial play aid, not a first-party product. Rules and stat lines follow the Salvage Union Beta Quickstart v1.5
          (2022) and will differ from the current 2.0 core book.
        </p>
      </footer>
    </div>
  );
}
