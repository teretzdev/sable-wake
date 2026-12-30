import fs from 'node:fs';
import path from 'node:path';

const root = process.cwd();
const partsDir = path.join(root, 'data', 'parts');
const outJson = path.join(root, 'data', 'catalog.json');
const outMd = path.join(root, 'CATALOG.md');

const CATEGORIES = [
  { key: 'scenes', label: 'Scene Plates', order: 0 },
  { key: 'characters', label: 'Characters', order: 1 },
  { key: 'vehicles', label: 'Vehicles & Mechs', order: 2 },
  { key: 'weapons', label: 'Weapons & Tools', order: 3 },
  { key: 'buildings', label: 'Buildings', order: 4 },
  { key: 'environment', label: 'Environment & Flora', order: 5 },
  { key: 'props', label: 'Props & Set Dressing', order: 6 },
  { key: 'decals', label: 'Decals & FX', order: 7 }
];
const catOrder = Object.fromEntries(CATEGORIES.map(c => [c.key, c.order]));
const catLabel = Object.fromEntries(CATEGORIES.map(c => [c.key, c.label]));

const MASTER_PROMPT = `Stylized low-poly 3D game art in the POLYGON / Sci-Fi Frontier style. Build every object from chunky, faceted geometry with clear planar polygons and simplified, readable silhouettes. Exaggerate functional parts: thick barrels, oversized tools, broad hats, bold sign letters, chunky wheels and deep mechanical joints. Use matte painted metal, canvas, polymer and stylized skin with subtle edge wear, never photoreal micro-texture. Palette: burnt orange, harvest gold, sand cream and rust red, contrasted with teal, cyan, lime and violet on screens, plants, visors and alien technology. Lighting: strong warm directional sun, soft warm bounce, cool teal rim light, soft ambient occlusion under contact points and gentle depth haze. Camera: slightly elevated three-quarter view, 35–50 mm cinematic lens feel. Output crisp game-ready forms, clean edges and strong color blocking. No photoreal textures, no noisy grain, no thin fragile geometry, no realistic human proportions, no watermark.`;

const STYLE_RULES = [
  {
    title: 'Faceted, never noisy',
    body: 'Every surface is built from flat, readable planes. Use a few deliberate bevels and panel breaks, not surface grain or high-frequency detail.'
  },
  {
    title: 'Chunky toy-like proportions',
    body: 'Enlarge heads, hands, tools, handles, hat brims, wheels, sign letters and machine parts by 15–30 percent. Simplify limbs and connectors so silhouettes read at thumbnail size.'
  },
  {
    title: 'Warm desert vs. cool alien',
    body: 'Desert scenes live in orange, cream, rust and gold with turquoise sky and violet shadows. Alien forest scenes flip to deep teal and indigo with cyan, lime and amber bioluminescence.'
  },
  {
    title: 'Painted industrial frontier',
    body: 'Tech looks bolted together from prefab panels, cargo pods, trusses, pipes and tarps. Add hazard stripes, stencilled brands, exposed cables and scuffed matte paint.'
  },
  {
    title: 'Readable in-world brands',
    body: 'Use SYNCOMM, NERVE-NET, GRUB HUB and THE RUSTY AIRLOCK as diegetic stamps, signs and liveries. All alien writing is bold abstract glyph geometry, not a real alphabet.'
  },
  {
    title: 'Light does the storytelling',
    body: 'Warm key light, cool rim light, cyan emissive screens and beams, lime status lights, amber lanterns. Keep bloom soft and shadows clean. Never crush the scene into black.'
  }
];

const PALETTE = [
  { name: 'Burnt Orange', hex: '#E87524', use: 'Primary industrial paint, roofs, vehicles, signs' },
  { name: 'Harvest Gold', hex: '#F4B83F', use: 'Sunlight, grain, letters, warning warmth' },
  { name: 'Dust Cream', hex: '#F1E1C3', use: 'Hull panels, cloth, paper, highlights' },
  { name: 'Charcoal', hex: '#262A30', use: 'Rubber, frames, shadows, tech bodies' },
  { name: 'Slate Teal', hex: '#2E6470', use: 'Forest shadow, glass, secondary paint' },
  { name: 'Signal Cyan', hex: '#4CE3E8', use: 'Holograms, lasers, visors, HUD' },
  { name: 'Cactus Lime', hex: '#A7D23C', use: 'Status lights, alien life, neon' },
  { name: 'Rust Red', hex: '#B63C2A', use: 'Hazard, trucks, armor accents, posters' },
  { name: 'Violet Shadow', hex: '#5B3A7E', use: 'Night sky, canyon shadow, alien flora' },
  { name: 'Hot Magenta', hex: '#D946A8', use: 'Neon, night signage, rare accents' }
];

const files = fs.readdirSync(partsDir).filter(f => f.endsWith('.json')).sort();
const all = [];
for (const file of files) {
  const rows = JSON.parse(fs.readFileSync(path.join(partsDir, file), 'utf8'));
  for (const row of rows) all.push({ ...row, _file: file });
}

const ids = new Set();
const errors = [];
for (const row of all) {
  for (const field of ['id', 'kind', 'category', 'name', 'tagline', 'summary', 'prompt', 'details', 'palette', 'avoid', 'tags']) {
    if (!row[field]) errors.push(`${row.id || '(no id)'} missing ${field}`);
  }
  if (ids.has(row.id)) errors.push(`duplicate id ${row.id}`);
  ids.add(row.id);
  if (!(row.category in catOrder)) errors.push(`${row.id} unknown category ${row.category}`);
  if (row.palette.some(h => !/^#[0-9A-Fa-f]{6}$/.test(h))) errors.push(`${row.id} bad palette hex`);
}
for (const row of all) {
  if (row.kind === 'asset' && !all.some(p => p.id === row.ref && p.kind === 'plate')) errors.push(`${row.id} bad ref ${row.ref}`);
  if (row.kind === 'plate' && !row.image) errors.push(`${row.id} missing image`);
  if (row.kind === 'plate' && !row.sourceUrl) errors.push(`${row.id} missing sourceUrl`);
}
if (errors.length) {
  console.error('VALIDATION FAILED');
  for (const e of errors) console.error(' -', e);
  process.exit(1);
}

const plates = all.filter(r => r.kind === 'plate').sort((a, b) => a.id.localeCompare(b.id));
const assets = all.filter(r => r.kind === 'asset').sort((a, b) => {
  const c = catOrder[a.category] - catOrder[b.category];
  return c !== 0 ? c : a.id.localeCompare(b.id, undefined, { numeric: true });
});
const entries = [...plates, ...assets];
const counts = {
  total: entries.length,
  plates: plates.length,
  assets: assets.length,
  scenePlates: plates.filter(p => p.category === 'scenes').length,
  byCategory: Object.fromEntries(CATEGORIES.map(c => [c.key, entries.filter(e => e.category === c.key).length]))
};

const catalog = {
  meta: {
    title: 'Sci-Fi Frontier Regeneration Catalog',
    subtitle: 'A visual regeneration guide for the POLYGON — Sci-Fi Frontier gallery',
    sourceUrl: 'https://syntystore.com/products/polygon-sci-fi-frontier',
    sourceTitle: 'POLYGON - Sci-Fi Frontier — Synty Store',
    compiled: '2026-12-29',
    version: '1.2',
    note: 'This is an unofficial reference catalog. All artwork and trademarks belong to Synty Studios. Prompts describe observed visual traits so an image generator can recreate the look; they do not grant rights to the original models or art. Plates and v1.0/v1.1 assets are observed in the gallery images; the 400 assets added in v1.2 are extrapolations beyond those 33 plates.',
    counts,
    categories: CATEGORIES,
    palette: PALETTE,
    styleRules: STYLE_RULES,
    masterPrompt: MASTER_PROMPT
  },
  entries
};

fs.writeFileSync(outJson, JSON.stringify(catalog, null, 2) + '\n');
fs.writeFileSync(path.join(root, 'data', 'catalog.js'), 'window.CATALOG_DATA = ' + JSON.stringify(catalog) + ';\n');

// ---------- Markdown export ----------
const esc = s => String(s).replace(/\|/g, '\\|').replace(/\n+/g, ' ');
const slug = s => String(s).toLowerCase().replace(/[^a-z0-9\s-]/g, '').trim().replace(/\s/g, '-');
const out = [];
const line = (s = '') => out.push(s);
const bulletList = arr => arr.forEach(v => line(`- ${v}`));
const tagList = arr => line(arr.map(t => `\`${t}\``).join(' · '));
const swatches = arr => line(arr.map(h => `\`${h}\``).join(' '));
const promptBlock = p => { line('```text'); line(p); line('```'); };

line('# Sci-Fi Frontier Regeneration Catalog');
line();
line('**A visual regeneration guide for the POLYGON — Sci-Fi Frontier gallery**');
line();
line(`- **Source gallery:** [${catalog.meta.sourceTitle}](${catalog.meta.sourceUrl})`);
line('- **Compiled:** 2026-12-29 · **Version:** 1.2');
line(`- **Coverage:** ${counts.plates} reference plates + ${counts.assets} individual asset targets = **${counts.total} catalog entries**`);
line(`- **Breakdown:** ${CATEGORIES.map(c => `${c.label} ${counts.byCategory[c.key]}`).join(' · ')}`);
line();
line('> **Rights note:** This is an unofficial reference catalog. All original artwork, models and trademarks belong to Synty Studios. The prompts describe observed visual traits so an image generator can approximate the look. They do not grant rights to the original models or art.');
line();
line('## How to use this catalog');
line();
line('1. Start with the **Master style prompt** below, then append one entry prompt. For scene plates, use the prompt as written. For an individual asset, add your preferred output format (single isolated object, transparent background, 3/4 view).');
line('2. Attach the matching reference plate from `assets/images/` when your image tool supports image references. Text prompts get close to the style; a reference image gets closer to the exact composition and colors.');
line('3. Check the result against the **Must-have details** list. Fix missed traits by naming them explicitly in a short follow-up prompt.');
line('4. Use the **Avoid** list as a negative prompt or as correction notes.');
line('5. For consistent sets, reuse the palette hex values and keep the same lighting description across entries.');
line();
line('## Visual DNA');
line();
for (const r of STYLE_RULES) { line(`### ${r.title}`); line(); line(r.body); line(); }
line('### Core palette');
line();
line('| Color | Hex | Use |');
line('| --- | --- | --- |');
for (const p of PALETTE) line(`| ${p.name} | \`${p.hex}\` | ${p.use} |`);
line();
line('### Master style prompt');
line();
promptBlock(MASTER_PROMPT);
line();
line('## Contents');
line();
line('- [Reference plates](#part-1--reference-plates)');
line('- [Individual asset regeneration targets](#part-2--individual-asset-targets)');
for (const c of CATEGORIES) line(`  - [${c.label}](#${c.key === 'scenes' ? 'part-1--reference-plates' : slug(c.label)})`);
line();
line('---');
line();
line('# Part 1 — Reference plates');
line();
line('Each plate entry describes one gallery image as a whole. Paths are relative to this file. The `sourceFile` link points to the original CDN image.');
line();
for (const p of plates) {
  line(`## ${p.id} — ${esc(p.name)}`);
  line();
  line(`*${esc(p.plateType)} · ${esc(catLabel[p.category])} · ${esc(p.sourceFile)}*`);
  line();
  line(`![${esc(p.name)}](${p.image})`);
  line();
  line(`**Tagline:** ${esc(p.tagline)}`);
  line();
  line(`**Summary:** ${esc(p.summary)}`);
  line();
  line('**Regeneration prompt:**');
  line();
  promptBlock(p.prompt);
  line();
  line('**Must-have details:**');
  bulletList(p.details);
  line();
  line('**Palette:**'); swatches(p.palette); line();
  line('**Avoid:** ' + p.avoid.map(esc).join('; '));
  line();
  line('**Tags:** ' + p.tags.map(t => `\`${t}\``).join(' '));
  line();
  line(`[Original image](${p.sourceUrl})`);
  line();
  line('---');
  line();
}
line('# Part 2 — Individual asset targets');
line();
line('Entries through v1.1 isolate characters, vehicles, weapons, buildings, plants, props and effects observed across the plates. The 400 entries added in v1.2 are extrapolations beyond the 33 plates: they reuse a plate as a style reference, but the asset itself is not observed in that plate. Asset prompts assume a clean studio-style presentation unless the entry says otherwise; the `ref` plate shows the style reference.');
line();
for (const c of CATEGORIES) {
  const items = assets.filter(a => a.category === c.key);
  if (!items.length) continue;
  line(`## ${c.label}`);
  line();
  line(`*${items.length} entries*`);
  line();
  for (const a of items) {
    line(`### ${a.id} — ${esc(a.name)}`);
    line();
    line(`*Ref: ${a.ref} · ${esc(catLabel[a.category])}*`);
    line();
    line(`**One-line visual:** ${esc(a.tagline)}`);
    line();
    line(`**Description:** ${esc(a.summary)}`);
    line();
    line('**Regeneration prompt:**');
    line();
    promptBlock(a.prompt);
    line();
    line('**Must-have details:**');
    bulletList(a.details);
    line();
    line('**Palette:**'); swatches(a.palette); line();
    line('**Avoid:** ' + a.avoid.map(esc).join('; '));
    line();
    line('**Tags:** ' + a.tags.map(t => `\`${t}\``).join(' '));
    line();
  }
  line('---');
  line();
}
line('## Source plate quick index');
line();
line('| Plate | Title | Type | File |');
line('| --- | --- | --- | --- |');
for (const p of plates) line(`| [${p.id}](#${slug(`${p.id} — ${p.name}`)}) | ${esc(p.name)} | ${esc(p.plateType)} | \`${esc(p.sourceFile)}\` |`);
line();
fs.writeFileSync(outMd, out.join('\n'));

console.log(`Built ${outJson}`);
console.log(`Built ${outMd}`);
console.log('Built data/catalog.js');
console.log(`Counts: ${JSON.stringify(counts)}`);
