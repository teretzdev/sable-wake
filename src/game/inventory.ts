// Inventory rules. Engine-free: plain data in, plain data out.

export interface Stack {
  id: string;
  qty: number;
}

export const BAG_SLOTS = 8;

export function hasItemKind(bag: Stack[], kind: string, itemById: Record<string, { kind: string } | undefined>): boolean {
  return bag.some((s) => itemById[s.id]?.kind === kind && s.qty > 0);
}

export function countItem(bag: Stack[], id: string): number {
  return bag.find((s) => s.id === id)?.qty ?? 0;
}

export function addItem(bag: Stack[], id: string, maxSlots = BAG_SLOTS): boolean {
  const stack = bag.find((s) => s.id === id);
  if (stack) {
    stack.qty++;
    return true;
  }
  if (bag.length >= maxSlots) return false;
  bag.push({ id, qty: 1 });
  return true;
}

export function removeItem(bag: Stack[], id: string): boolean {
  const i = bag.findIndex((s) => s.id === id);
  if (i < 0) return false;
  bag[i].qty--;
  if (bag[i].qty <= 0) bag.splice(i, 1);
  return true;
}
