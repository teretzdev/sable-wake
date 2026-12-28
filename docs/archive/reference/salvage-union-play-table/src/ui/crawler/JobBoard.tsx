// Several offers a week, plus free-roam drops. The only place a run deploys.
import { ENCOUNTERS, npcById } from '../../data/npcs';
import { siteById, worldNpc } from '../../data/world';
import { RISK_LABEL, missionPay, standingLabel, standingOf, type Mission } from '../../engine/missions';
import type { Campaign } from '../../engine/campaign';
import { dailyJob } from '../../engine/daily';
import { rivalDue } from '../../engine/rival';
import { Pilot, Walker } from '../Walker';

interface Props {
  campaign: Campaign;
  seed: number;
  onSeed: (seed: number) => void;
  canDeploy: boolean;
  onDeploy: (encounterId: string, seed: number, mission?: Mission) => void;
}

export default function JobBoard({ campaign, seed, onSeed, canDeploy, onDeploy }: Props) {
  // The same date gives every player the same seeded job for the day.
  const daily = dailyJob();
  const rival = campaign.rival;
  return (
    <div className="dialog-stack">
      <h4 className="section-title">Daily job</h4>
      <article className="mission daily-job">
        <div className="mission-head">
          <span className="brief-kicker">
            {daily.date} &middot; same for everyone
          </span>
          <strong>{daily.name}</strong>
          <span className="muted small">Seed {daily.seed} for the whole day</span>
        </div>
        <span className="mission-goal">No patron, no fee: the fight everyone is playing today.</span>
        <div className="mission-foot">
          <span className="mission-pay">Free roam &middot; seed {daily.seed}</span>
          <button className="primary" disabled={!canDeploy} onClick={() => onDeploy(daily.encounterId, daily.seed)}>
            Take the daily job
          </button>
        </div>
      </article>

      <p className="hint">
        Rival crew: {rival.boss} of {rival.crew}. It has taken {rival.jobs} job{rival.jobs === 1 ? '' : 's'} the crew turned
        down and {rival.scores} loss{rival.scores === 1 ? '' : 'es'}.{' '}
        {rivalDue(rival) ? 'It is out on the next job you take.' : 'It is keeping its distance for now.'}
      </p>

      <h4 className="section-title">This week&rsquo;s board</h4>
      <div className="board">
        {campaign.board.map((mission) => {
          const patron = worldNpc(mission.patronId);
          const site = siteById(mission.siteId);
          const standing = standingOf(campaign.standing, mission.patronId);
          const pay = missionPay(mission, standing);
          return (
            <article key={mission.id} className="mission">
              <div className="mission-head">
                <span className="brief-kicker">
                  {site?.name ?? 'The wastes'} &middot; {RISK_LABEL[mission.risk - 1]}
                </span>
                <strong>{mission.title}</strong>
                <span className="muted small">
                  {patron?.name ?? 'Patron'} &middot; {standingLabel(standing)}
                </span>
              </div>
              <span className="mission-goal">{mission.goal}</span>
              <div className="mission-foot">
                <span className="mission-pay">{pay.amount} &times;T{pay.tech} scrap on completion</span>
                <button className="primary" disabled={!canDeploy} onClick={() => onDeploy(mission.encounterId, seed, mission)}>
                  Take the job
                </button>
              </div>
            </article>
          );
        })}
      </div>

      <h4 className="section-title">Free roam</h4>
      <div className="deploy-grid">
        <div className="encounters">
          {ENCOUNTERS.map((encounter) => (
            <button
              key={encounter.id}
              className="encounter"
              disabled={!canDeploy}
              title={encounter.blurb}
              onClick={() => onDeploy(encounter.id, seed)}
            >
              <strong>{encounter.name}</strong>
              <ul className="roster">
                {encounter.roster.map((entry, i) => {
                  const npc = npcById(entry.npc);
                  return (
                    <li key={`${entry.npc}-${i}`}>
                      <span className="roster-mark">
                        {npc?.kind === 'mech' ? <Walker size={22} still tone="npc" /> : <Pilot size={13} tone="npc" />}
                      </span>
                      <span className="roster-name">{npc?.name ?? entry.npc}</span>
                      <span className="roster-stat">
                        {npc?.kind === 'mech' ? `${npc.maxSp} SP` : 'pilot'} &middot; {entry.range}
                      </span>
                    </li>
                  );
                })}
              </ul>
            </button>
          ))}
        </div>
        <label className="seed">
          <span>Seed</span>
          <input type="number" value={seed} onChange={(event) => onSeed(Number(event.target.value) || 1)} />
        </label>
      </div>
      {!canDeploy && <p className="hint">The Mech cannot deploy until it is repaired, or the Pilot is out of the Medbay.</p>}
    </div>
  );
}
