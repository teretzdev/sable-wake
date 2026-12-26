import type { Zone } from './town';

export type ItemKind = 'stabilizer' | 'finder' | 'ward' | 'anchor' | 'consumable' | 'resource' | 'keycopy' | 'key';
export type Rank = 1 | 2 | 3;

export interface ItemDef {
  id: string;
  zone: Zone;
  name: string;
  kind: ItemKind;
  price: number;
  desc: string;
  rank: Rank;
}

export const KIND_LABEL: Record<ItemKind, string> = {
  stabilizer: 'Stabilizer',
  finder: 'Gate finder',
  ward: 'Zone ward',
  anchor: 'Zone anchor',
  consumable: 'Consumable',
  resource: 'Local resource',
  keycopy: 'Key copy',
  key: 'Gate key',
};

export const KIND_ORDER: ItemKind[] = ['stabilizer', 'finder', 'consumable', 'resource', 'ward', 'anchor', 'keycopy', 'key'];

// Keyed gates (R15). Each key sits at one landmark in its own zone; it is not shop stock.
export const KEY_KINDS: Record<string, string> = {
  keycard: 'Modern key card',
  cipher: 'Sci-fi cipher',
  rune: 'Fantasy rune',
};

export const WARD_KINDS: Record<string, string> = {
  'filter-mask': 'Filter Mask',
  'thermal-coat': 'Thermal Coat',
  'rune-ward': 'Rune Ward',
};

// Stock and prices come from planning/04-breacher-shops.md.
// Rank unlocks (04): Rank 1 base stock, Rank 2 key copies and hints, Rank 3 zone ward, anchor and key recharge.
export const ITEMS: ItemDef[] = [
  // Gate keys — found at landmarks in their own zone, not sold in shops.
  { id: 'keycard', zone: 'modern', name: 'Modern key card', kind: 'key', price: 0, rank: 1, desc: 'Opens B02 at the Vault. Recharges 10 min after use (R15).' },
  { id: 'cipher', zone: 'scifi', name: 'Sci-fi cipher', kind: 'key', price: 0, rank: 1, desc: 'Opens B05 at the Undercroft server hall. Recharges 10 min after use (R15).' },
  { id: 'rune', zone: 'fantasy', name: 'Fantasy rune', kind: 'key', price: 0, rank: 1, desc: 'Opens B06 at Docks pier 4. Recharges 10 min after use (R15).' },

  // Modern — Rift & Co.
  { id: 'phase-band', zone: 'modern', name: 'Phase Band', kind: 'stabilizer', price: 100, rank: 1, desc: 'Lets you cross any breach (R11).' },
  { id: 'phase-watch', zone: 'modern', name: 'Phase Watch', kind: 'finder', price: 60, rank: 1, desc: 'Shows gates and the next window (R14).' },
  { id: 'filter-mask', zone: 'modern', name: 'Filter Mask', kind: 'ward', price: 50, rank: 3, desc: 'Protects from glass dust on unstable gates (R16).' },
  { id: 'anchor-modern', zone: 'modern', name: 'Modern Anchor', kind: 'anchor', price: 250, rank: 3, desc: 'One of three anchors for a crew gate (R17).' },
  { id: 'medkit', zone: 'modern', name: 'Medkit', kind: 'consumable', price: 30, rank: 1, desc: 'Revives a downed teammate (R19).' },
  { id: 'copper-wire', zone: 'modern', name: 'Copper wire', kind: 'resource', price: 10, rank: 1, desc: 'Modern resource. Other zones buy it for 20.' },
  { id: 'keycard-copy', zone: 'modern', name: 'Key card copy', kind: 'keycopy', price: 400, rank: 2, desc: 'Opens B02 at the Vault in another zone.' },

  // Sci-fi — The Gateworks
  { id: 'stabilizer-suit', zone: 'scifi', name: 'Stabilizer Suit', kind: 'stabilizer', price: 100, rank: 1, desc: 'Lets you cross any breach (R11).' },
  { id: 'breach-scanner', zone: 'scifi', name: 'Breach Scanner', kind: 'finder', price: 60, rank: 1, desc: 'Shows gates and the next window (R14).' },
  { id: 'thermal-coat', zone: 'scifi', name: 'Thermal Coat', kind: 'ward', price: 50, rank: 3, desc: 'Protects from cold static on unstable gates (R16).' },
  { id: 'anchor-scifi', zone: 'scifi', name: 'Sci-fi Anchor', kind: 'anchor', price: 250, rank: 3, desc: 'One of three anchors for a crew gate (R17).' },
  { id: 'shield-cell', zone: 'scifi', name: 'Shield Cell', kind: 'consumable', price: 30, rank: 1, desc: 'Revives a downed teammate (R19).' },
  { id: 'coolant-cell', zone: 'scifi', name: 'Coolant cell', kind: 'resource', price: 10, rank: 1, desc: 'Sci-fi resource. Other zones buy it for 20.' },
  { id: 'cipher-copy', zone: 'scifi', name: 'Cipher copy', kind: 'keycopy', price: 400, rank: 2, desc: 'Opens B05 in the Undercroft in another zone.' },

  // Fantasy — The Threshold
  { id: 'ward-charm', zone: 'fantasy', name: 'Ward Charm', kind: 'stabilizer', price: 100, rank: 1, desc: 'Lets you cross any breach (R11).' },
  { id: 'riftglass', zone: 'fantasy', name: 'Riftglass', kind: 'finder', price: 60, rank: 1, desc: 'Shows gates and the next window (R14).' },
  { id: 'rune-ward', zone: 'fantasy', name: 'Rune Ward', kind: 'ward', price: 50, rank: 3, desc: 'Protects from rune heat on unstable gates (R16).' },
  { id: 'anchor-fantasy', zone: 'fantasy', name: 'Fantasy Anchor', kind: 'anchor', price: 250, rank: 3, desc: 'One of three anchors for a crew gate (R17).' },
  { id: 'healing-draught', zone: 'fantasy', name: 'Healing Draught', kind: 'consumable', price: 30, rank: 1, desc: 'Revives a downed teammate (R19).' },
  { id: 'mana-dust', zone: 'fantasy', name: 'Mana dust', kind: 'resource', price: 10, rank: 1, desc: 'Fantasy resource. Other zones buy it for 20.' },
  { id: 'rune-copy', zone: 'fantasy', name: 'Rune copy', kind: 'keycopy', price: 400, rank: 2, desc: 'Opens B06 at the Docks in another zone.' },
];

export const ITEM_BY_ID: Record<string, ItemDef> = Object.fromEntries(ITEMS.map((i) => [i.id, i]));

// R12 hand-offs move small items only. Test-build guess: resources and consumables count as small.
export const SMALL_KINDS: ItemKind[] = ['resource', 'consumable'];

export function isSmallItem(id: string): boolean {
  const kind = ITEM_BY_ID[id]?.kind;
  return !!kind && SMALL_KINDS.includes(kind);
}

export interface ShopDef {
  zone: Zone;
  name: string;
  keeper: string;
  front: string;
  look: string;
  voice: string;
  unit: string;
}

export const SHOPS: Record<Zone, ShopDef> = {
  modern: {
    zone: 'modern',
    name: 'Rift & Co.',
    keeper: 'Mara Voss, ex-bridge engineer',
    front: 'Hardware store',
    look: 'Steel shelves, clipboards',
    voice: 'Short, busy, dry',
    unit: 'dollars',
  },
  scifi: {
    zone: 'scifi',
    name: 'The Gateworks',
    keeper: 'CLERK-7, a shopkeeping machine',
    front: 'Neon kiosk',
    look: 'Glass counter, floating signs',
    voice: 'Polite, literal, lists',
    unit: 'chips',
  },
  fantasy: {
    zone: 'fantasy',
    name: 'The Threshold',
    keeper: 'Old Brannoc, alchemist',
    front: 'Alchemist shop',
    look: 'Wood shelves, hanging charms',
    voice: 'Slow, warm, asks questions',
    unit: 'crowns',
  },
};

export const ZONE_ORDER: Zone[] = ['modern', 'scifi', 'fantasy'];

// Marrow Tonic (Caper 2, The Family Recipe): a batch of 3 costs 30 local money, sells at 20 a bottle in any layer.
// The 10th bottle sold or given, in any layer, hums the Doctor's laugh and Auditor Vex hears it.
export const TONIC_BATCH = 3;
export const TONIC_BATCH_COST = 30;
export const TONIC_PRICE = 20;
export const TONIC_HUM_AT = 10;

export function moneyLabel(zone: Zone, amount: number): string {
  if (zone === 'modern') return `$${amount}`;
  return `${amount} ${SHOPS[zone].unit}`;
}

export function shortMoney(zone: Zone, amount: number): string {
  if (zone === 'modern') return `$${amount}`;
  return `${amount} ${SHOPS[zone].unit}`;
}

export const EXCHANGE_AMOUNT = 50;
export const EXCHANGE_FEE = 0.1;
export const SELL_RESOURCE_PRICE = 20;
export const KEY_RECHARGE_PRICE = 100;
export const HINT_PRICE = 25;

// Key copies work as a spare key for the same gate as the zone key (planning/04).
export const KEY_COPY_FOR_GATE: Record<string, string> = {
  B02: 'keycard-copy',
  B05: 'cipher-copy',
  B06: 'rune-copy',
};
