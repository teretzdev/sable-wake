// Checks raw/NN_*.json against worldsmith-plan.json and rebuilds raw/_index.json.
// Usage: node tools/analyze.cjs
const fs = require('fs');
const path = require('path');
const base = path.join(__dirname, '..');
const rawDir = path.join(base, 'raw');
const plan = JSON.parse(fs.readFileSync(path.join(base, 'worldsmith-plan.json'), 'utf8'));
const planByFile = Object.fromEntries(plan.entries.map((e) => [e.file, e]));
const files = fs.readdirSync(rawDir).filter((f) => /^\d\d_.*\.json$/.test(f)).sort();
const problems = [];
const titles = new Map();
for (const f of files) {
  const j = JSON.parse(fs.readFileSync(path.join(rawDir, f), 'utf8'));
  const name = f.replace(/\.json$/, '');
  const first = (j.text || '').split('\n').map((s) => s.trim()).find(Boolean) || '';
  const p = planByFile[name];
  if (!p) problems.push('not in plan: ' + name);
  if (!j.text || j.text.length < 200) problems.push('short text: ' + name + ' (' + (j.text || '').length + ')');
  if (j.name !== name) problems.push('name mismatch: ' + f + ' -> ' + j.name);
  if (p && j.generator !== p.generator) problems.push('generator mismatch: ' + name + ' ' + j.generator + ' vs ' + p.generator);
  if (/^(error|something went wrong)/i.test(j.text || '') || /undefined undefined/.test(j.text || '')) problems.push('suspicious text: ' + name);
  const key = first.toLowerCase();
  if (titles.has(key)) problems.push('duplicate title: ' + name + ' = ' + titles.get(key)); else titles.set(key, name);
}
const have = new Set(files.map((f) => f.replace(/\.json$/, '')));
const missing = plan.entries.filter((e) => !have.has(e.file)).map((e) => e.file);
const index = files.map((f) => {
  const j = JSON.parse(fs.readFileSync(path.join(rawDir, f), 'utf8'));
  const first = (j.text || '').split('\n').map((s) => s.trim()).find(Boolean) || '';
  return { file: f.replace(/\.json$/, ''), generator: j.generator, title: first, chars: (j.text || '').length, capturedAt: j.capturedAt };
});
fs.writeFileSync(path.join(rawDir, '_index.json'), JSON.stringify(index, null, 2) + '\n');
console.log('files:', files.length, 'plan:', plan.entries.length, 'missing:', missing.join(',') || 'none');
console.log('problems:', problems.length);
for (const p of problems) console.log('  ! ' + p);
const tot = index.reduce((a, r) => a + r.chars, 0);
console.log('total chars:', tot, 'avg:', Math.round(tot / index.length), 'min:', Math.min(...index.map((r) => r.chars)), 'max:', Math.max(...index.map((r) => r.chars)));
console.log('wrote raw/_index.json (' + index.length + ' rows)');
