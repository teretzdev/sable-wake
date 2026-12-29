#!/usr/bin/env node
// Publish the Unity WebGL build (Builds/WebGL) to OhMyGame as its own listing.
//
// The folder must come from the Unity build:
//   NODE_OPTIONS= unity build --target WebGL \
//     --execute-method Breachline.EditorTools.BuildScript.BuildWebGL .
// The build writes Builds/WebGL/index.html and Builds/WebGL/Build/.
//
// Usage:
//   node scripts/publish-unity-webgl.mjs                # preview: lists files, uploads nothing
//   node scripts/publish-unity-webgl.mjs --yes          # build, upload and list
//   node scripts/publish-unity-webgl.mjs --game <id>    # update an existing listing
// Flags: --dir <folder> (default Builds/WebGL), --title <text>, --description <text>.
//
// Why ohmygame.json is written into the build folder:
// Builds/WebGL sits inside the repo, which has package.json and .ohmygame/ at its root.
// `omg share publish` run in a plain subfolder resolves the root project and would rebuild
// and overwrite the Vite `dist/` listing. A local ohmygame.json marks the build folder as
// its own OhMyGame project, so omg shares the Unity files (index.html + Build/) instead.
// The marker file is never uploaded.

import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';

const args = process.argv.slice(2);
const opts = {
    dir: 'Builds/WebGL',
    title: 'Sable-Wake (Unity WebGL)',
    description: 'Unity WebGL build of Sable-Wake: junkyard, garage, arena and raid. First load is larger than the browser build.',
    yes: false,
    rest: []
};

for (let i = 0; i < args.length; i++)
{
    const a = args[i];
    if (a === '--yes') opts.yes = true;
    else if (a === '--dir') opts.dir = args[++i];
    else if (a === '--title') opts.title = args[++i];
    else if (a === '--description') opts.description = args[++i];
    else opts.rest.push(a); // e.g. --game <id>, passed to omg
}

const dir = resolve(opts.dir);
const index = join(dir, 'index.html');
const buildSub = join(dir, 'Build');

if (!existsSync(index) || !existsSync(buildSub))
{
    console.error('[unix-webgl] No Unity WebGL build found in ' + dir + '.');
    console.error('Build it first in Unity: NODE_OPTIONS= unity build --target WebGL --execute-method Breachline.EditorTools.BuildScript.BuildWebGL .');
    process.exit(1);
}

// Mark the build folder as its own OhMyGame project (see the note at the top).
const marker = join(dir, 'ohmygame.json');
if (!existsSync(marker)) writeFileSync(marker, '{"gen":{}}\n');
else
{
    try { JSON.parse(readFileSync(marker, 'utf8')); }
    catch { writeFileSync(marker, '{"gen":{}}\n'); }
}

const omgArgs = ['share', 'publish', '--title', opts.title, '--description', opts.description, ...opts.rest];
if (opts.yes) omgArgs.push('--yes');
console.log('[unix-webgl] omg ' + omgArgs.join(' ') + '  (in ' + dir + ')');

const res = spawnSync('omg', omgArgs, { cwd: dir, stdio: 'inherit' });
if (res.error)
{
    console.error('[unix-webgl] Could not run omg: ' + res.error.message);
    process.exit(1);
}
// omg exits 7 for a preview (no --yes); that is not an error.
const status = res.status ?? 1;
process.exit(!opts.yes && status === 7 ? 0 : status);
