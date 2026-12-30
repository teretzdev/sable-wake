import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import type { Plugin } from 'vite';

// Builds the "where the work is" data for the task dashboard from local sources:
//   commit   - git log subjects and bodies that name a task ID (T00, T22, ...)
//   decision - rows of planning/32-decisions-log.md that name a task ID
//   chat     - chat logs in .ohmygame/chats/*.jsonl
//   session  - .session/sessions/*.md notes of the Freebuff desktop project folders

export interface Activity {
  source: 'commit' | 'decision' | 'chat' | 'session';
  date: string;
  title: string;
  detail: string;
  ref: string;
  tasks: string[];
}

const VIRTUAL_ID = 'virtual:sable-activity';
const RESOLVED_ID = `\0${VIRTUAL_ID}`;

function clip(s: string, n: number): string {
  const t = s.trim();
  return t.length > n ? `${t.slice(0, n - 1).trimEnd()}…` : t;
}

function clean(s: string): string {
  return s.replace(/`/g, '').replace(/\*\*/g, '').replace(/\s+/g, ' ').trim();
}

function idsIn(text: string, known: Set<string>): string[] {
  const out = new Set<string>();
  for (const m of text.matchAll(/\bT\d{2}\b/g)) if (known.has(m[0])) out.add(m[0]);
  return [...out].sort();
}

function localDate(ms: number): string {
  const d = new Date(ms);
  const p = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`;
}

function knownTaskIds(root: string): Set<string> {
  const ids = new Set<string>();
  try {
    const md = fs.readFileSync(path.join(root, 'TASKS.md'), 'utf8');
    for (const m of md.matchAll(/^\|\s*(T\d{2})\s*\|/gm)) ids.add(m[1]);
  } catch {
    // TASKS.md is missing: no IDs can match.
  }
  return ids;
}

function commitActivity(root: string, known: Set<string>): Activity[] {
  const out: Activity[] = [];
  let raw = '';
  try {
    raw = execFileSync('git', ['log', '-n', '200', '--date=short', '--pretty=format:%h%x1f%ad%x1f%s%x1f%b%x1e'], {
      cwd: root,
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'ignore'],
    });
  } catch {
    return out;
  }
  for (const rec of raw.split('\x1e')) {
    const [hash, date, subject, body = ''] = rec.replace(/^\r?\n/, '').split('\x1f');
    if (!hash || !subject) continue;
    const tasks = idsIn(`${subject}\n${body}`, known);
    if (tasks.length === 0) continue;
    const firstLine = clean(body.split(/\r?\n/).find((l) => l.trim().length > 0) ?? '');
    out.push({
      source: 'commit',
      date: (date ?? '').trim(),
      title: clean(subject),
      detail: clip(firstLine, 180),
      ref: hash.trim(),
      tasks,
    });
  }
  return out;
}

function decisionActivity(root: string, known: Set<string>): Activity[] {
  const out: Activity[] = [];
  let raw = '';
  try {
    raw = fs.readFileSync(path.join(root, 'planning/32-decisions-log.md'), 'utf8');
  } catch {
    return out;
  }
  const seen = new Map<string, number>();
  for (const line of raw.split(/\r?\n/)) {
    const m = /^\|\s*(\d+)\s*\|\s*([\d-]+)\s*\|/.exec(line);
    if (!m) continue;
    const cells = line.replace(/^\|/, '').replace(/\|$/, '').split('|').map((c) => c.trim());
    const num = m[1];
    const n = (seen.get(num) ?? 0) + 1;
    seen.set(num, n);
    const tasks = idsIn(line, known);
    if (tasks.length === 0) continue;
    const area = clean(cells[2] ?? '');
    const decision = clean(cells[3] ?? '');
    out.push({
      source: 'decision',
      date: m[2],
      title: area || clip(decision, 60),
      detail: clip(decision, 200),
      ref: n > 1 ? `#${num}.${n}` : `#${num}`,
      tasks,
    });
  }
  return out;
}

function chatActivity(root: string, known: Set<string>): Activity[] {
  const out: Activity[] = [];
  const dir = path.join(root, '.ohmygame/chats');
  let files: string[] = [];
  try {
    files = fs.readdirSync(dir).filter((f) => f.endsWith('.jsonl'));
  } catch {
    return out;
  }
  for (const file of files) {
    let text = '';
    try {
      text = fs.readFileSync(path.join(dir, file), 'utf8');
    } catch {
      continue;
    }
    let id = file.replace(/\.jsonl$/, '');
    let metaTitle = '';
    let model = '';
    const userTexts: { text: string; at: string }[] = [];
    let latestAt = 0;
    for (const line of text.split(/\r?\n/)) {
      if (!line.trim()) continue;
      let obj: any;
      try {
        obj = JSON.parse(line);
      } catch {
        continue;
      }
      if (obj.meta) {
        if (typeof obj.meta.id === 'string' && obj.meta.id) id = obj.meta.id;
        if (typeof obj.meta.title === 'string') metaTitle = obj.meta.title;
        if (typeof obj.meta.model === 'string') model = obj.meta.model;
      }
      const item = obj.item;
      if (item && typeof item.at === 'string') {
        const ms = Date.parse(item.at);
        if (!Number.isNaN(ms) && ms > latestAt) latestAt = ms;
        if (item.kind === 'user' && typeof item.text === 'string') userTexts.push({ text: item.text, at: item.at });
      }
    }
    if (latestAt === 0) {
      try {
        latestAt = fs.statSync(path.join(dir, file)).mtimeMs;
      } catch {
        latestAt = 0;
      }
    }
    const first = clean(userTexts[0]?.text ?? '');
    const last = clean(userTexts[userTexts.length - 1]?.text ?? '');
    out.push({
      source: 'chat',
      date: latestAt > 0 ? localDate(latestAt) : '',
      title: clip(first || clean(metaTitle) || `Chat ${id}`, 70),
      detail: clip(last ? `Last message: ${last}` : model ? `Model: ${model}` : '', 160),
      ref: id,
      tasks: idsIn(text, known),
    });
  }
  return out;
}

function sessionActivity(known: Set<string>): Activity[] {
  const out: Activity[] = [];
  const base = path.join(os.homedir(), '.config', 'freebuff-desktop', 'local-projects');
  let projects: string[] = [];
  try {
    // statSync follows links: some project folders are links to another folder.
    projects = fs.readdirSync(base).filter((name) => {
      try {
        return fs.statSync(path.join(base, name)).isDirectory();
      } catch {
        return false;
      }
    });
  } catch {
    return out;
  }
  for (const project of projects) {
    const folder = path.join(base, project);
    // Only the desktop workspaces of this game: they hold TASKS.md or the Sable-Wake planning docs.
    const isSable = fs.existsSync(path.join(folder, 'TASKS.md')) || fs.existsSync(path.join(folder, 'planning', '01-concept-and-decisions.md'));
    if (!isSable) continue;
    const dir = path.join(folder, '.session', 'sessions');
    let files: string[] = [];
    try {
      files = fs.readdirSync(dir).filter((f) => f.endsWith('.md'));
    } catch {
      continue;
    }
    for (const file of files) {
      let text = '';
      try {
        text = fs.readFileSync(path.join(dir, file), 'utf8');
      } catch {
        continue;
      }
      const head: Record<string, string> = {};
      for (const line of text.split(/\r?\n/).slice(0, 12)) {
        const m = /^([a-z]+):\s*(.+)$/.exec(line.trim());
        if (m) head[m[1]] = m[2].trim();
        if (line.startsWith('#')) break;
      }
      const date = (head.updated ?? '').slice(0, 10);
      if (!date && !head.task) continue;
      out.push({
        source: 'session',
        date,
        title: head.task ? clean(head.task) : `Session ${head.session ?? file.replace(/\.md$/, '')}`,
        detail: [head.status ? `Status: ${head.status}` : '', head.chat ? `Chat ${head.chat}` : ''].filter(Boolean).join(' · '),
        ref: head.chat ?? head.session ?? project.slice(0, 8),
        tasks: idsIn(text, known),
      });
    }
  }
  return out;
}

function collectActivity(root: string): Activity[] {
  const known = knownTaskIds(root);
  const all = [...commitActivity(root, known), ...decisionActivity(root, known), ...chatActivity(root, known), ...sessionActivity(known)];
  all.sort((a, b) => (a.date < b.date ? 1 : a.date > b.date ? -1 : 0));
  return all;
}

export function activityPlugin(root: string): Plugin {
  return {
    name: 'sable-activity',
    resolveId(id) {
      if (id === VIRTUAL_ID) return RESOLVED_ID;
      return undefined;
    },
    load(id) {
      if (id === RESOLVED_ID) return `export default ${JSON.stringify(collectActivity(root))};`;
      return undefined;
    },
    configureServer(server) {
      const refresh = (file: string) => {
        if (!/(\.ohmygame[\\/]chats[\\/]|32-decisions-log\.md$|\.session[\\/]sessions[\\/])/.test(file)) return;
        const mod = server.moduleGraph.getModuleById(RESOLVED_ID);
        if (mod) server.moduleGraph.invalidateModule(mod);
        server.ws.send({ type: 'full-reload' });
      };
      try {
        server.watcher.add(path.join(root, '.ohmygame/chats'));
      } catch {
        // The chats folder may not exist.
      }
      server.watcher.on('add', refresh);
      server.watcher.on('change', refresh);
      server.watcher.on('unlink', refresh);
    },
  };
}
