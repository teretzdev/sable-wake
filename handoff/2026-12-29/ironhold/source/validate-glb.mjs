import fs from 'node:fs';
import validator from 'gltf-validator';

/* Official Khronos glTF Validator, run against the exported binaries.
     node validate-glb.mjs scrapyard-yard-full.glb scrapyard-slice.glb           */

for (const file of process.argv.slice(2)) {
  const bytes = new Uint8Array(fs.readFileSync(file));
  const r = await validator.validateBytes(bytes, { maxIssues: 100 });
  const i = r.issues;
  console.log(`\n== ${file} ==`);
  console.log('validator', r.validatorVersion, '| mime', r.mimeType);
  if (r.info) {
    console.log('verts', r.info.totalVertexCount, '| tris', r.info.totalTriangleCount,
      '| materials', r.info.materialCount, '| images', r.info.imageCount);
  }
  console.log('errors', i.numErrors, '| warnings', i.numWarnings, '| infos', i.numInfos, '| hints', i.numHints);
  for (const m of i.messages) console.log(' ', m.severity, m.code, m.pointer, '—', m.message);
  if (i.truncated) console.log('  (messages truncated)');
}
