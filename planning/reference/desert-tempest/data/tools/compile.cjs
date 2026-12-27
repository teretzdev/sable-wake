// Rebuilds desert-tempest.md (the readable guide) from worldsmith-plan.json and raw/NN_*.json.
// Usage: node tools/compile.cjs
const fs = require('fs');
const path = require('path');
const base = path.join(__dirname, '..');
const rawDir = path.join(base, 'raw');
const plan = JSON.parse(fs.readFileSync(path.join(base, 'worldsmith-plan.json'), 'utf8'));
const locName = Object.fromEntries(plan.locations.map((l) => [l.id, l.name]));
const labels = { npc: 'NPCs', shop: 'Shops', group: 'Groups', encounter: 'Events', dungeon: 'Dungeons', treasure: 'Treasures', trap: 'Traps', quest: 'Quests', story: 'Story', monster: 'Monsters' };
const order = ['npc', 'shop', 'group', 'encounter', 'dungeon', 'treasure', 'trap', 'quest', 'story', 'monster'];
const entries = plan.entries.map((e) => {
  const j = JSON.parse(fs.readFileSync(path.join(rawDir, e.file + '.json'), 'utf8'));
  const title = j.text.split('\n').map((s) => s.trim()).find(Boolean);
  return { ...e, j, title };
});
let md = '';
md += '# DesertTempest - generated content guide\n\n';
md += '> **Status:** ' + entries.length + ' of ' + plan.entries.length + ' WorldSmith entries generated on 20 Dec 2026 (waves 1–3). Canon rulings are confirmed - see [`canon.md`](canon.md); locations are still **draft** (6 site ids kept, more may be added). Untouched generator output lives in [`raw/`](raw/) (file names match the entry ids below); the run sheet is [`worldsmith-plan.json`](worldsmith-plan.json) and the world brief is [`world.md`](world.md).\n\n';
md += '## Contents\n\n| # | Title (generated) | Generator | Location | Chars |\n| --- | --- | --- | --- | --- |\n';
for (const e of entries) md += '| ' + e.file.slice(0, 2) + ' | ' + e.title.replace(/\|/g, '/') + ' | ' + e.generator + ' | ' + locName[e.location] + ' | ' + e.j.text.length + ' |\n';
md += '\n';
for (const g of order) {
  const block = entries.filter((e) => e.generator === g);
  md += '## ' + labels[g] + ' (' + block[0].file.slice(0, 2) + '-' + block[block.length - 1].file.slice(0, 2) + ')\n';
  for (const e of block) {
    md += '\n### ' + e.file.slice(0, 2) + ' - ' + e.title + '\n\n';
    md += '`' + e.file + '` - generator: **' + e.generator + '** - location: `' + e.location + '` (' + locName[e.location] + ') - WorldSmith: <' + e.j.url + '>\n\n';
    md += e.j.text.trim() + '\n';
  }
}
fs.writeFileSync(path.join(base, 'desert-tempest.md'), md);
console.log('wrote desert-tempest.md', md.length, 'chars; entries', entries.length);
