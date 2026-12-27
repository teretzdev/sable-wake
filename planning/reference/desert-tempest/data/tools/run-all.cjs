// Runs the rebuild scripts in order: analyze -> compile -> viewer data.
// Usage: node tools/run-all.cjs (from the DesertTempest folder, or any folder)
const { execFileSync } = require('child_process');
const path = require('path');
const steps = ['analyze.cjs', 'compile.cjs', 'build-viewer-data.cjs'];
for (const s of steps) {
  console.log('\n=== ' + s);
  execFileSync(process.execPath, [path.join(__dirname, s)], { stdio: 'inherit' });
}
console.log('\nAll done.');
