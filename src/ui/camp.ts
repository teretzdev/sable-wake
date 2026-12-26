// Camp / crawler prepare screen (planning/23 step 4). Draws data from ../game/camp and ../data/raid.

import { LOOT_META, RAID_GOALS, RAID_PROPS, type LootKind } from '../data/raid';
import { CAMP_BUILD_COST, CAMP_LOOT_KINDS, type CampState } from '../game/camp';

export interface CampCrewMember {
  id: string;
  label: string;
  note: string;
  isYou: boolean;
  hidden: boolean;
}

export interface CampViewModel {
  camp: CampState;
  crew: CampCrewMember[];
  crewMax: number;
  raidActive: boolean;
  resultNote: string | null;
  canLeaveRaid: boolean;
  inHinge: boolean;
}

function esc(text: string): string {
  return text.replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c] ?? c);
}

function stashRow(kind: LootKind, count: number): string {
  const meta = LOOT_META[kind];
  return `<div class="camp-stash-cell">
    <span class="camp-stash-dot" style="background:${meta.colour}"></span>
    <span class="camp-stash-name">${esc(meta.name)}</span>
    <strong>${count}</strong>
  </div>`;
}

export function renderCamp(card: HTMLElement, vm: CampViewModel): void {
  const camp = vm.camp;
  const readyMechas = camp.mechas + camp.oldMechas;
  const effectiveLoadout = camp.loadout === 'mecha' && readyMechas <= 0 ? 'foot' : camp.loadout;
  const canBuild = camp.stash.common >= CAMP_BUILD_COST.common && camp.stash.rare >= CAMP_BUILD_COST.rare;
  const canStart = effectiveLoadout === 'foot' || readyMechas > 0;

  const goalRows = RAID_GOALS.map((g) => {
    const active = camp.goal === g.id;
    return `<button class="camp-choice${active ? ' active' : ''}" data-action="goal" data-id="${g.id}" aria-pressed="${active}">
      <span class="camp-choice-name">${esc(g.name)}</span>
      <span class="camp-choice-desc">${esc(g.desc)}</span>
    </button>`;
  }).join('');

  const loadoutRows = (
    [
      { mode: 'foot' as const, name: 'On foot', desc: `${RAID_PROPS.bagSmallOnFoot} small items · quiet · small rooms and vents · small exit (${RAID_PROPS.callSmallExitSeconds} s call)` },
      { mode: 'mecha' as const, name: 'In a mecha', desc: `${RAID_PROPS.bagHeavyInMecha} heavy items · loud · wide gates only · heavy exit (${RAID_PROPS.callHeavyExitSeconds} s call)${readyMechas <= 0 ? ' · no mecha ready' : ''}` },
    ]
  )
    .map((l) => {
      const active = effectiveLoadout === l.mode;
      const disabled = l.mode === 'mecha' && readyMechas <= 0;
      return `<button class="camp-choice${active ? ' active' : ''}" data-action="loadout" data-id="${l.mode}" aria-pressed="${active}"${
        disabled ? ' disabled' : ''
      }>
        <span class="camp-choice-name">${esc(l.name)}</span>
        <span class="camp-choice-desc">${esc(l.desc)}</span>
      </button>`;
    })
    .join('');

  const crewRows = vm.crew
    .map(
      (p) => `<div class="party-row${p.hidden ? '' : ' ready'}">
        <div><strong>${p.isYou ? 'You' : esc(p.label)}</strong></div>
        <div class="party-state">${esc(p.note)}</div>
      </div>`,
    )
    .join('');

  const crawlerRows = (
    [
      { id: 'solo' as const, name: 'Solo raid', desc: 'Private depot, AI only.' },
      { id: 'friend' as const, name: "Friend's crawler", desc: 'Same-browser crew tabs join this camp (max 6 humans: owner + 5).' },
    ]
  )
    .map((m) => {
      const active = camp.crawlerMode === m.id;
      return `<button class="camp-choice${active ? ' active' : ''}" data-action="crawler" data-id="${m.id}" aria-pressed="${active}">
        <span class="camp-choice-name">${esc(m.name)}</span>
        <span class="camp-choice-desc">${esc(m.desc)}</span>
      </button>`;
    })
    .join('');

  card.innerHTML = `
    <div class="shop-head">
      <div>
        <div class="shop-tag">THE CRAWLER · CAMP · SAFE HUB</div>
        <h2>Camp &amp; Garage</h2>
        <div class="shop-meta">Prepare → enter → loot → fight or hide → old mecha or extract → result</div>
        <div class="shop-meta">Doctor Marrow helps pick the goal. Raids never carry town heat.</div>
      </div>
      <button class="close-btn" data-action="close" aria-label="Close">×</button>
    </div>
    ${vm.resultNote ? `<div class="shop-rank"><strong>Last raid</strong> · ${esc(vm.resultNote)}</div>` : ''}
    ${
      vm.raidActive
        ? `<div class="shop-rank"><strong>Raid in progress</strong> · press C after the result opens to prepare the next one.</div>`
        : ''
    }
    <div class="wallet">
      <span class="wallet-item">Mechas ready: <strong>${readyMechas}</strong></span>
      <span class="wallet-item">Old mechas in stash: <strong>${camp.oldMechas}</strong></span>
      <span class="wallet-item">Raids: <strong>${camp.raids}</strong> · escaped: <strong>${camp.escapes}</strong></span>
    </div>

    <section class="shop-sec">
      <h3>Raid goal</h3>
      <div class="camp-grid camp-goal-grid">${goalRows}</div>
    </section>

    <section class="shop-sec">
      <h3>Loadout</h3>
      <div class="camp-grid two">${loadoutRows}</div>
      <div class="camp-start-row">
        <button class="btn" data-action="start" ${!canStart || vm.raidActive ? 'disabled' : ''}>Enter the depot</button>
        <span class="shop-note">${RAID_PROPS.raidSecondsFirstTest / 60} min raid · heavy exit opens ${Math.floor(RAID_PROPS.heavyExitOpensAtSeconds / 60)}:00 · storm closes it ${Math.floor(RAID_PROPS.stormClosesHeavyExitBeforeEndSeconds / 60)}:00 before the end.</span>
      </div>
    </section>

    <div class="camp-columns">
      <div class="camp-col">
        <section class="shop-sec">
          <h3>Stash</h3>
          <div class="camp-stash">${CAMP_LOOT_KINDS.map((k) => stashRow(k, camp.stash[k])).join('')}</div>
        </section>

        <section class="shop-sec">
          <h3>Garage</h3>
          <div class="shop-row">
            <div class="shop-info">
              <div class="shop-item-name">Build a mecha <span class="tag">Garage</span></div>
              <div class="shop-desc">Costs ${CAMP_BUILD_COST.common} common parts + ${CAMP_BUILD_COST.rare} rare parts. A lost mecha is gone; an extracted old mecha stays in the stash.</div>
            </div>
            <div class="shop-act">
              <button class="btn" data-action="build" ${!canBuild ? 'disabled' : ''}>Build mecha</button>
            </div>
          </div>
        </section>
      </div>

      <div class="camp-col">
        <section class="shop-sec">
          <h3>Crawler crew <span class="hint">${vm.crew.length} / ${vm.crewMax} tabs</span></h3>
          <div class="camp-grid two">${crawlerRows}</div>
          <div class="party">${crewRows}</div>
          <p class="shop-note">${
            camp.crawlerMode === 'friend'
              ? 'Friend crawler: open this page in other tabs on this browser. The current raid is still the solo AI draft; crew tabs share the safe hub and town party link.'
              : 'Solo crawler: AI only. Switch to a friend crawler to show crew tabs (two-tab test).'
          }</p>
        </section>
      </div>
    </div>

    <div class="camp-foot">
      <button class="btn ghost" data-action="close">Back</button>
      ${vm.canLeaveRaid ? `<button class="btn" data-action="leave-raid">Return to the Hinge</button>` : ''}
    </div>
  `;
}
