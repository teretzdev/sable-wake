// Raid minimap (planning/28 item G): blockers, walls, exits, reactor, old mecha, active guards and player arrow.

import { RAID_BLOCKERS, RAID_EXITS, RAID_OLD_MECHA, RAID_PROPS, RAID_REACTOR, RAID_WALLS } from '../data/raid';
import type { RaidState } from '../game/raid';

export interface MinimapView {
  rs: RaidState;
  x: number;
  z: number;
  facing: number;
}

const SIZE = 170;
const PAD = 6;

export function drawMinimap(canvas: HTMLCanvasElement, view: MinimapView): void {
  const ctx = canvas.getContext('2d');
  if (!ctx) return;
  const span = RAID_PROPS.mapSizeMeters;
  const scale = (SIZE - PAD * 2) / span;
  const px = (wx: number): number => PAD + (wx + span / 2) * scale;
  const pz = (wz: number): number => PAD + (wz + span / 2) * scale;

  ctx.clearRect(0, 0, SIZE, SIZE);

  // Map square
  ctx.fillStyle = 'rgba(10, 16, 24, 0.9)';
  ctx.fillRect(PAD, PAD, SIZE - PAD * 2, SIZE - PAD * 2);
  ctx.strokeStyle = 'rgba(255, 255, 255, 0.3)';
  ctx.lineWidth = 1;
  ctx.strokeRect(PAD + 0.5, PAD + 0.5, SIZE - PAD * 2 - 1, SIZE - PAD * 2 - 1);

  // Blockers as dark shapes
  ctx.fillStyle = '#343c46';
  for (const b of RAID_BLOCKERS) {
    const w = Math.max(1, b.hw * 2 * scale);
    const h = Math.max(1, b.hd * 2 * scale);
    ctx.save();
    ctx.translate(px(b.x), pz(b.z));
    ctx.rotate(-b.rot);
    ctx.fillRect(-w / 2, -h / 2, w, h);
    ctx.restore();
  }

  // Walls as darker wall lines
  ctx.strokeStyle = '#070a0d';
  ctx.lineWidth = 2;
  ctx.beginPath();
  for (const w of RAID_WALLS) {
    ctx.moveTo(px(w.x1), pz(w.z1));
    ctx.lineTo(px(w.x2), pz(w.z2));
  }
  ctx.stroke();

  // Exits green
  for (const e of RAID_EXITS) {
    ctx.beginPath();
    ctx.arc(px(e.x), pz(e.z), e.kind === 'heavy' ? 3.6 : 3, 0, Math.PI * 2);
    ctx.fillStyle = '#59d98c';
    ctx.fill();
    ctx.lineWidth = 1;
    ctx.strokeStyle = '#10251a';
    ctx.stroke();
  }

  // Reactor white
  ctx.beginPath();
  ctx.arc(px(RAID_REACTOR.x), pz(RAID_REACTOR.z), 3.6, 0, Math.PI * 2);
  ctx.fillStyle = '#ffffff';
  ctx.fill();

  // Old mecha orange diamond
  const ox = px(RAID_OLD_MECHA.x);
  const oz = pz(RAID_OLD_MECHA.z);
  ctx.beginPath();
  ctx.moveTo(ox, oz - 4.5);
  ctx.lineTo(ox + 4.5, oz);
  ctx.lineTo(ox, oz + 4.5);
  ctx.lineTo(ox - 4.5, oz);
  ctx.closePath();
  ctx.fillStyle = '#ff9a3c';
  ctx.fill();
  ctx.lineWidth = 1;
  ctx.strokeStyle = '#3d2208';
  ctx.stroke();

  // Active AI red dots
  for (const u of view.rs.ai) {
    if (!u.active) continue;
    ctx.beginPath();
    ctx.arc(px(u.x), pz(u.z), u.size === 'big' ? 2.4 : 1.8, 0, Math.PI * 2);
    ctx.fillStyle = '#ff4d4d';
    ctx.fill();
  }

  // Player blue arrow and dot
  const x = px(view.x);
  const z = pz(view.z);
  const dx = Math.sin(view.facing);
  const dz = Math.cos(view.facing);
  const sx = -dz;
  const sz = dx;
  ctx.beginPath();
  ctx.moveTo(x + dx * 7, z + dz * 7);
  ctx.lineTo(x - dx * 4 + sx * 4, z - dz * 4 + sz * 4);
  ctx.lineTo(x - dx * 4 - sx * 4, z - dz * 4 - sz * 4);
  ctx.closePath();
  ctx.fillStyle = '#4da3ff';
  ctx.fill();
  ctx.lineWidth = 1;
  ctx.strokeStyle = '#e5f2ff';
  ctx.stroke();
  ctx.beginPath();
  ctx.arc(x, z, 2, 0, Math.PI * 2);
  ctx.fillStyle = '#bfe1ff';
  ctx.fill();
}
