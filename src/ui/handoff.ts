import type { GateDef, Zone } from '../data/town';
import { PALETTES } from '../data/palettes';
import { ITEM_BY_ID, KIND_LABEL, isSmallItem } from '../data/shops';
import { formatMMSS } from '../game/clock';

export interface HandoffStack {
  id: string;
  qty: number;
}

export interface HandoffViewModel {
  zone: Zone;
  gate: GateDef;
  otherZone: Zone;
  windowOpen: boolean;
  windowLeft: number;
  partner: { zone: Zone; atGate: boolean; inOtherZone: boolean } | null;
  bag: HandoffStack[];
  pendingItemId: string | null;
  myAtGate: boolean;
}

function esc(text: string): string {
  return text.replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c] ?? c);
}

export function renderHandoff(card: HTMLElement, vm: HandoffViewModel): void {
  const { gate, otherZone } = vm;
  let partnerText: string;
  if (!vm.partner) {
    partnerText = `No partner tab connected. Open this page in a second tab with ?zone=${otherZone}.`;
  } else if (!vm.partner.inOtherZone) {
    partnerText = `Partner is in ${PALETTES[vm.partner.zone].title}. They must be in ${PALETTES[otherZone].title} for ${gate.id}.`;
  } else if (!vm.partner.atGate) {
    partnerText = `Partner must stand at ${gate.id} ${gate.name} in ${PALETTES[otherZone].title}.`;
  } else {
    partnerText = `Partner is standing at ${gate.id} ${gate.name}.`;
  }
  const partnerReady = !!vm.partner && vm.partner.atGate;
  const ready = vm.windowOpen && vm.myAtGate && partnerReady && !vm.pendingItemId;

  const small = vm.bag.filter((s) => isSmallItem(s.id));
  const rows =
    small.length === 0
      ? `<p class="shop-note">No small items in your bag. Small items are resources and consumables.</p>`
      : small
          .map((s) => {
            const it = ITEM_BY_ID[s.id];
            return `<div class="shop-row">
              <div class="shop-info">
                <div class="shop-item-name">${esc(it.name)}${s.qty > 1 ? ` ×${s.qty}` : ''} <span class="tag">${esc(
                  KIND_LABEL[it.kind],
                )}</span></div>
                <div class="shop-desc">${esc(it.desc)}</div>
              </div>
              <div class="shop-act">
                <button class="btn" data-action="pass" data-id="${s.id}" ${ready ? '' : 'disabled'}>Pass 1</button>
              </div>
            </div>`;
          })
          .join('');

  card.innerHTML = `
    <div class="shop-head">
      <div>
        <div class="shop-tag">HAND-OFF · RULE R12</div>
        <h2>${esc(gate.id)} ${esc(gate.name)}</h2>
        <div class="shop-meta">${esc(PALETTES[vm.zone].title)} ↔ ${esc(PALETTES[otherZone].title)} · timed gate</div>
      </div>
      <button class="close-btn" data-action="close" aria-label="Close">×</button>
    </div>
    <div class="handoff-status">
      <div class="handoff-line ${vm.windowOpen ? 'ok' : 'warn'}" id="handoffWindow">${
        vm.windowOpen ? `Window open · ${esc(formatMMSS(vm.windowLeft))} left` : 'Window closed'
      }</div>
      <div class="handoff-line ${partnerReady ? 'ok' : 'warn'}">${esc(partnerText)}</div>
      ${vm.pendingItemId ? `<div class="handoff-line">Waiting for partner to confirm…</div>` : ''}
    </div>
    <p class="shop-note">Both players stand at the same gate, one in each zone, during an open timed window. One small item passes through the breach; neither player crosses and no stabilizer is needed.</p>
    <section class="shop-sec">
      <h3>Small items in your bag</h3>
      ${rows}
    </section>
    <p class="shop-foot">Hand-offs work only at timed gates (B01, B03, B10) while the window is open. Small items = resources and consumables (test-build choice).</p>
  `;
}
