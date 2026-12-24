// Browser network layer: one free option, PeerJS with its free public broker (0.peerjs.com, no key).
// Each location is its own server: one peer id per room code and location (blw-<CODE>-<location>).
// The host tab is the server for its session. No game rules live here: see ../game/net.

import Peer, { type DataConnection } from 'peerjs';
import { NET, type LocationId } from '../data/net';
import { serverNameFor } from '../game/net';

export interface NetHandlers {
  onPeers?: () => void; // a guest joined or left
  onMessage?: (from: string, msg: any) => void;
  onClosed?: (reason: string) => void;
}

export interface NetClient {
  role: 'host' | 'guest';
  code: string;
  selfId: string;
  location: LocationId;
  server: string;
  peerIds(): string[];
  guestName(id: string): string;
  /** Host: send to one guest. Guest: send to the host. */
  send(to: string, msg: unknown): void;
  /** Host: send to every guest. Guest: send to the host. */
  broadcast(msg: unknown): void;
  close(): void;
}

function randomCode(): string {
  const c = globalThis.crypto;
  const buf = new Uint8Array(NET.codeLen);
  if (c?.getRandomValues) c.getRandomValues(buf);
  else for (let i = 0; i < buf.length; i++) buf[i] = Math.floor(Math.random() * 256);
  let out = '';
  for (let i = 0; i < buf.length; i++) out += NET.codeChars[buf[i] % NET.codeChars.length];
  return out;
}

export function newRoomCode(): string {
  return randomCode();
}

function describeError(err: unknown): string {
  const e = err as { type?: string; message?: string } | null;
  if (e?.type === 'peer-unavailable') return 'not-found';
  if (e?.type === 'unavailable-id') return 'taken';
  if (e?.type === 'network' || e?.type === 'server-error' || e?.type === 'socket-error') return 'offline';
  return e?.type || e?.message || 'error';
}

export function netErrorText(reason: string): string {
  if (reason === 'not-found') return 'No server at that room code. Check the code and that the host tab is open.';
  if (reason === 'taken') return 'That room or public depot is already hosted here.';
  if (reason === 'offline') return 'The network is offline (free PeerJS broker not reachable).';
  if (reason === 'timeout') return 'The server did not answer in time. Check the code: a raid that already started has moved servers.';
  if (reason === 'closed') return 'The host closed the session.';
  return `Network error: ${reason}`;
}

interface HostConn {
  id: string;
  name: string;
  conn: DataConnection;
}

interface ServerEntry {
  location: LocationId;
  server: string;
  peer: Peer;
  conns: Map<string, HostConn>;
  names: Map<string, string>;
}

// ----- Host: the tab that runs one or more location servers for a room code -----

export class HostNet implements NetClient {
  role = 'host' as const;
  code: string;
  selfId = 'host';
  location: LocationId;
  name: string;
  servers = new Map<string, ServerEntry>();
  private handlers: NetHandlers;

  private constructor(code: string, location: LocationId, name: string, handlers: NetHandlers) {
    this.code = code;
    this.location = location;
    this.name = name;
    this.handlers = handlers;
  }

  static async start(code: string, location: LocationId, name: string, handlers: NetHandlers): Promise<HostNet> {
    const h = new HostNet(code, location, name, handlers);
    await h.openServer(location);
    return h;
  }

  /** Open the server for a location while other servers stay up. Returns the server name. */
  openServer(location: LocationId): Promise<string> {
    const server = serverNameFor(this.code, location);
    const existing = this.servers.get(server);
    if (existing) {
      this.location = location;
      return Promise.resolve(server);
    }
    return new Promise((resolve, reject) => {
      const peer = new Peer(server);
      const conns = new Map<string, HostConn>();
      const names = new Map<string, string>();
      const entry: ServerEntry = { location, server, peer, conns, names };
      let ready = false;
      const t = setTimeout(() => {
        if (!ready) reject(new Error('timeout'));
      }, 12000);
      peer.on('open', () => {
        ready = true;
        clearTimeout(t);
        this.servers.set(server, entry);
        this.location = location;
        resolve(server);
      });
      peer.on('error', (err) => {
        if (!ready) {
          clearTimeout(t);
          reject(new Error(describeError(err)));
        } else {
          this.handlers.onClosed?.(describeError(err));
        }
      });
      peer.on('connection', (conn) => {
        conn.on('data', (data) => {
          const msg = data as any;
          if (msg && msg.type === 'hello') {
            const id = String(msg.id || '').slice(0, 24);
            if (!id) return;
            const name = String(msg.name || '').slice(0, NET.maxName) || 'Breacher';
            names.set(id, name);
            conns.set(id, { id, name, conn });
            this.handlers.onPeers?.();
          }
          const owner = [...conns.values()].find((g) => g.conn === conn);
          if (owner) this.handlers.onMessage?.(owner.id, msg);
        });
        conn.on('close', () => {
          const owner = [...conns.values()].find((g) => g.conn === conn);
          if (!owner) return;
          conns.delete(owner.id);
          if (this.currentServer === server) this.handlers.onPeers?.();
        });
      });
    });
  }

  get server(): string {
    return serverNameFor(this.code, this.location);
  }

  /** Close an old server after every guest has moved to the new one. */
  closeServer(server: string): void {
    const entry = this.servers.get(server);
    if (!entry || server === this.server) return;
    for (const g of entry.conns.values()) {
      try {
        g.conn.close();
      } catch {
        /* already closed */
      }
    }
    try {
      entry.peer.destroy();
    } catch {
      /* already destroyed */
    }
    this.servers.delete(server);
  }

  get currentServer(): string | null {
    const entry = [...this.servers.values()].find((s) => s.location === this.location);
    return entry?.server ?? null;
  }

  private entry(): ServerEntry | null {
    for (const s of this.servers.values()) if (s.location === this.location) return s;
    return null;
  }

  peerIds(): string[] {
    return [...(this.entry()?.conns.keys() ?? [])];
  }

  guestName(id: string): string {
    for (const s of this.servers.values()) {
      const n = s.names.get(id);
      if (n) return n;
    }
    return 'Breacher';
  }

  send(to: string, msg: unknown): void {
    // A guest may still be on the old server during a location switch: look in every open server.
    for (const s of this.servers.values()) {
      const g = s.conns.get(to);
      if (!g) continue;
      try {
        g.conn.send(msg);
      } catch {
        /* connection dropped */
      }
      return;
    }
  }

  broadcast(msg: unknown): void {
    for (const g of this.entry()?.conns.values() ?? []) {
      try {
        g.conn.send(msg);
      } catch {
        /* connection dropped */
      }
    }
  }

  /** Send to every guest still on an older server (used for the move message during a location switch). */
  broadcastOn(server: string, msg: unknown): void {
    const entry = this.servers.get(server);
    if (!entry) return;
    for (const g of entry.conns.values()) {
      try {
        g.conn.send(msg);
      } catch {
        /* connection dropped */
      }
    }
  }

  close(): void {
    for (const entry of this.servers.values()) {
      for (const g of entry.conns.values()) {
        try {
          g.conn.close();
        } catch {
          /* already closed */
        }
      }
      try {
        entry.peer.destroy();
      } catch {
        /* already destroyed */
      }
    }
    this.servers.clear();
  }
}

// ----- Guest: connects to the host's server for one location -----

export class GuestNet implements NetClient {
  role = 'guest' as const;
  code: string;
  selfId: string;
  name: string;
  location: LocationId;
  server: string;
  peer: Peer;
  conn: DataConnection | null = null;
  private handlers: NetHandlers;
  private peerError: ((err: unknown) => void) | null = null;

  private constructor(code: string, location: LocationId, selfId: string, name: string, handlers: NetHandlers, peer: Peer) {
    this.code = code;
    this.location = location;
    this.selfId = selfId;
    this.name = name;
    this.handlers = handlers;
    this.peer = peer;
    this.server = serverNameFor(code, location);
  }

  static async join(code: string, location: LocationId, name: string, handlers: NetHandlers, selfId?: string): Promise<GuestNet> {
    const id = selfId ?? `g${Math.random().toString(36).slice(2, 8)}`;
    const peer = new Peer();
    await new Promise<void>((resolve, reject) => {
      const t = setTimeout(() => reject(new Error('timeout')), 12000);
      peer.on('open', () => {
        clearTimeout(t);
        resolve();
      });
      const onErr = (err: unknown) => {
        clearTimeout(t);
        reject(new Error(describeError(err)));
      };
      peer.on('error', onErr);
    });
    const g = new GuestNet(code, location, id, name, handlers, peer);
    await g.connectTo(serverNameFor(code, location));
    return g;
  }

  private connectTo(server: string): Promise<void> {
    return new Promise((resolve, reject) => {
      const conn = this.peer.connect(server, { reliable: true });
      this.conn = conn;
      this.server = server;
      let opened = false;
      const t = setTimeout(() => {
        if (!opened) reject(new Error('timeout'));
      }, 12000);
      this.peerError = (err: unknown) => {
        const reason = describeError(err);
        if (!opened) {
          clearTimeout(t);
          reject(new Error(reason));
        } else if (this.conn === conn) {
          this.handlers.onClosed?.(reason);
        }
      };
      this.peer.removeAllListeners('error');
      this.peer.on('error', this.peerError);
      conn.on('open', () => {
        opened = true;
        clearTimeout(t);
        conn.send({ type: 'hello', id: this.selfId, name: this.name });
        resolve();
      });
      conn.on('data', (data) => {
        if (this.conn === conn) this.handlers.onMessage?.(server, data);
      });
      conn.on('close', () => {
        if (opened && this.conn === conn) this.handlers.onClosed?.('closed');
      });
    });
  }

  /** Move to the new server the host opened (location switch). The player id stays the same. */
  async moveTo(location: LocationId, server: string): Promise<void> {
    const old = this.conn;
    this.location = location;
    await this.connectTo(server);
    try {
      old?.close();
    } catch {
      /* already closed */
    }
    this.handlers.onPeers?.();
  }

  peerIds(): string[] {
    return [this.selfId];
  }

  guestName(): string {
    return this.name;
  }

  send(_to: string, msg: unknown): void {
    try {
      this.conn?.send(msg);
    } catch {
      /* connection dropped */
    }
  }

  broadcast(msg: unknown): void {
    this.send('host', msg);
  }

  close(): void {
    try {
      this.conn?.close();
    } catch {
      /* already closed */
    }
    try {
      this.peer.destroy();
    } catch {
      /* already destroyed */
    }
    this.conn = null;
  }
}

// ----- Public depots (PvPvE): try to join the first taken public slot, else host the first free one -----

export interface PublicMatch {
  net: NetClient;
  code: string; // public slot name
}

export async function matchPublicRaid(
  location: LocationId,
  name: string,
  handlers: NetHandlers,
): Promise<{ ok: boolean; match?: PublicMatch; reason?: string }> {
  let lastReason = 'offline';
  for (const slot of NET.publicSlots) {
    try {
      const guest = await GuestNet.join(slot, location, name, handlers);
      return { ok: true, match: { net: guest, code: slot } };
    } catch (e) {
      const reason = (e as Error).message;
      lastReason = reason;
      if (reason === 'not-found') {
        // Nobody hosts this slot: host it. If the id is taken in the race, try the next slot.
        try {
          const host = await HostNet.start(slot, location, name, handlers);
          return { ok: true, match: { net: host, code: slot } };
        } catch (e2) {
          lastReason = (e2 as Error).message;
          continue;
        }
      }
      if (reason === 'taken') continue;
      if (reason === 'offline' || reason === 'timeout') return { ok: false, reason };
    }
  }
  return { ok: false, reason: lastReason };
}
