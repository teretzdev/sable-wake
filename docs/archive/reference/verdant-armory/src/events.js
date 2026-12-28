/** Tiny synchronous event bus. `on` returns its own unsubscribe function. */
export class EventBus {
  constructor() {
    this._listeners = new Map();
  }

  on(type, handler) {
    if (typeof handler !== 'function') throw new TypeError('handler must be a function');
    let set = this._listeners.get(type);
    if (!set) {
      set = new Set();
      this._listeners.set(type, set);
    }
    set.add(handler);
    return () => this.off(type, handler);
  }

  once(type, handler) {
    const off = this.on(type, (payload) => {
      off();
      handler(payload);
    });
    return off;
  }

  off(type, handler) {
    const set = this._listeners.get(type);
    if (!set) return;
    set.delete(handler);
    if (set.size === 0) this._listeners.delete(type);
  }

  emit(type, payload) {
    const set = this._listeners.get(type);
    if (set) {
      for (const handler of [...set]) handler(payload);
    }
    const wildcard = this._listeners.get('*');
    if (wildcard) {
      for (const handler of [...wildcard]) handler(type, payload);
    }
  }

  clear() {
    this._listeners.clear();
  }

  listenerCount(type) {
    if (type) return this._listeners.get(type)?.size ?? 0;
    let total = 0;
    for (const set of this._listeners.values()) total += set.size;
    return total;
  }
}
