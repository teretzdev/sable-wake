// Mother's vat: two storm charges and 12 game minutes wake the Stitched Colossus. Engine-free.

export type VatState = 'idle' | 'busy' | 'ready' | 'born';

export interface VatProgress {
  colossus: boolean;
  vatReadyAt: number | null; // game minutes
  elapsed: number; // game minutes
}

export function vatState(p: VatProgress): VatState {
  if (p.colossus) return 'born';
  if (p.vatReadyAt === null) return 'idle';
  return p.vatReadyAt > p.elapsed ? 'busy' : 'ready';
}
