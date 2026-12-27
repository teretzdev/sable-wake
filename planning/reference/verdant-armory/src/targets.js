// Helpers that let agents, external player objects and plain target records
// share one combat interface. A target needs: id, position, faction, stats.

export function isTargetAlive(target) {
  return !!target && target.stats != null && target.stats.isAlive === true;
}

export function getTargetPosition(target) {
  return target.position;
}

export function getTargetFaction(target) {
  return target?.faction ?? null;
}

export function getTargetName(target) {
  return target?.name ?? target?.id ?? 'unknown';
}

export function getTargetId(target) {
  return target?.id ?? null;
}
