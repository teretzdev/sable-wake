import fs from 'node:fs';
import sharp from 'sharp';

/* Generic GLB writer shared by the ring and Hub & Spoke levels. A material can
   carry textures on baseColorTexture, emissiveTexture, normalTexture and
   metallicRoughnessTexture, and per-vertex COLOR_0 colours (mat.vertexColor,
   from bag.col). Materials with mat.uvWorld get world-space tiled UVs (metres
   per tile) from vertex position and normal; other textured materials use the
   bag UVs (atlas cells or decals). No three.js or canvas needed.

   Size choices:
   - Each PNG texture is compared with a high-quality JPEG (quality 90, 4:4:4,
     mozjpeg) and the smaller file is embedded; flat images such as the
     emissive atlas stay PNG.
   - COLOR_0 is stored as normalized bytes (4 per vertex, 0..1), a core glTF
     format, instead of 4 floats.
   - Indices use 16 bits when a primitive has at most 65,535 vertices.
   - Mesh attributes are quantized with KHR_mesh_quantization: positions are
     normalized 16-bit integers over one box that covers the whole level (the
     node translation and uniform scale restore metres), normals and tangents
     are normalized 8-bit integers. Vertex strides are padded to 4 bytes. */

const ALIGN = 4;
const pad = (n) => (ALIGN - (n % ALIGN)) % ALIGN;

async function encodeTexture(imgPath) {
  const orig = fs.readFileSync(imgPath);
  const pngName = imgPath.split(/[\\/]/).pop();
  if (!/\.png$/i.test(pngName)) return { buf: orig, mimeType: 'image/png', name: pngName };
  const jpg = await sharp(orig).jpeg({ quality: 90, chromaSubsampling: '4:4:4', mozjpeg: true }).toBuffer();
  if (jpg.length < orig.length) return { buf: jpg, mimeType: 'image/jpeg', name: pngName.replace(/\.png$/i, '.jpg') };
  return { buf: orig, mimeType: 'image/png', name: pngName };
}

export async function writeSceneGlb(file, prims, { generator = 'ring-3d builder', name = 'ironhold-mecha-depot-ring' } = {}) {
  const chunks = [];
  let binLen = 0;
  const bufferViews = [];
  const accessors = [];
  const materials = [];
  const textures = [];
  const images = [];
  const texByPath = new Map();

  const addView = (buf, target, extra = {}) => {
    const p = pad(binLen);
    if (p) { chunks.push(Buffer.alloc(p)); binLen += p; }
    const view = { buffer: 0, byteOffset: binLen, byteLength: buf.length, ...extra };
    if (target) view.target = target;
    bufferViews.push(view);
    chunks.push(buf);
    binLen += buf.length;
    return bufferViews.length - 1;
  };

  const addAccessor = (view, componentType, count, type, extra = {}) => {
    accessors.push({ bufferView: view, componentType, count, type, ...extra });
    return accessors.length - 1;
  };

  const encoded = new Map();
  for (const { mat } of prims) {
    for (const p of [mat.texture, mat.emissiveTexture, mat.roughnessTexture, mat.normalTexture]) {
      if (p && !encoded.has(p)) encoded.set(p, await encodeTexture(p));
    }
  }
  const addTexture = (imgPath) => {
    if (texByPath.has(imgPath)) return texByPath.get(imgPath);
    const enc = encoded.get(imgPath);
    const view = addView(enc.buf);
    images.push({ bufferView: view, mimeType: enc.mimeType, name: enc.name });
    textures.push({ source: images.length - 1, sampler: 0 });
    const i = textures.length - 1;
    texByPath.set(imgPath, i);
    return i;
  };

  // one quantization box for the whole level: uniform scale keeps normals exact
  const items = [];
  let gmin = [Infinity, Infinity, Infinity], gmax = [-Infinity, -Infinity, -Infinity];
  for (const { bag, mat } of prims) {
    if (!bag || !bag.vertices) continue;
    if (bag.pos.length % 3) throw new Error(`bad position array in material ${mat.name}`);
    for (let i = 0; i < bag.pos.length; i += 3) {
      for (let k = 0; k < 3; k++) {
        const v = bag.pos[i + k];
        if (!Number.isFinite(v)) throw new Error(`non-finite vertex in ${mat.name}`);
        if (v < gmin[k]) gmin[k] = v;
        if (v > gmax[k]) gmax[k] = v;
      }
    }
    items.push({ bag, mat });
  }
  const center = gmin.map((v, k) => (v + gmax[k]) / 2);
  const half = Math.max(0.001, ...gmin.map((v, k) => (gmax[k] - v) / 2), 0.5) * 1.0001;
  const QQ = 32767, QB = 127;

  const primitives = [];
  for (const { bag, mat } of items) {
    if (bag.nrm.length !== bag.pos.length) throw new Error(`bad normal array in material ${mat.name}`);
    const n = bag.vertices;
    // positions: normalized signed short, 4th slot padding, stride 8
    const pos = new Int16Array(n * 4);
    const qmin = [QQ, QQ, QQ], qmax = [-QQ, -QQ, -QQ];
    for (let i = 0; i < n; i++) {
      for (let k = 0; k < 3; k++) {
        const q = Math.round(Math.max(-1, Math.min(1, (bag.pos[i * 3 + k] - center[k]) / half)) * QQ);
        pos[i * 4 + k] = q;
        if (q < qmin[k]) qmin[k] = q;
        if (q > qmax[k]) qmax[k] = q;
      }
    }
    const pv = addView(Buffer.from(pos.buffer, pos.byteOffset, pos.byteLength), 34962, { byteStride: 8 });
    // normals: normalized signed byte, stride 4
    const nrm = new Int8Array(n * 4);
    for (let i = 0; i < n; i++) {
      for (let k = 0; k < 3; k++) {
        nrm[i * 4 + k] = Math.round(Math.max(-1, Math.min(1, bag.nrm[i * 3 + k])) * QB);
      }
    }
    const nv = addView(Buffer.from(nrm.buffer, nrm.byteOffset, nrm.byteLength), 34962, { byteStride: 4 });
    const wideIdx = n > 65535;
    const idx = wideIdx ? new Uint32Array(bag.idx) : new Uint16Array(bag.idx);
    const iv = addView(Buffer.from(idx.buffer, idx.byteOffset, idx.byteLength), 34963);
    const attributes = {
      POSITION: addAccessor(pv, 5122, n, 'VEC3', {
        normalized: true,
        min: qmin, max: qmax,
      }),
      NORMAL: addAccessor(nv, 5120, n, 'VEC3', { normalized: true }),
    };
    if (mat.vertexColor) {
      if (!bag.col || bag.col.length !== n * 4) throw new Error(`missing vertex colours for material ${mat.name}`);
      const col = new Uint8Array(n * 4);
      for (let i = 0; i < col.length; i++) {
        const v = bag.col[i];
        if (!(v >= 0 && v <= 1)) throw new Error(`vertex colour out of 0..1 range in material ${mat.name}`);
        col[i] = Math.round(v * 255);
      }
      const cv = addView(Buffer.from(col.buffer, col.byteOffset, col.byteLength), 34962);
      attributes.COLOR_0 = addAccessor(cv, 5121, n, 'VEC4', { normalized: true });
    }
    if (mat.tangent) {
      if (!mat.normalTexture) throw new Error(`material ${mat.name} asks for tangents without a normal map`);
      if (!bag.tan || bag.tan.length !== n * 4) throw new Error(`missing tangents for material ${mat.name}`);
      const tan = new Int8Array(n * 4);
      for (let i = 0; i < tan.length; i++) {
        tan[i] = Math.round(Math.max(-1, Math.min(1, bag.tan[i])) * QB);
      }
      const tv = addView(Buffer.from(tan.buffer, tan.byteOffset, tan.byteLength), 34962, { byteStride: 4 });
      attributes.TANGENT = addAccessor(tv, 5120, n, 'VEC4', { normalized: true });
    }
    const usesTexture = !!(mat.texture || mat.emissiveTexture || mat.normalTexture || mat.roughnessTexture);
    if (usesTexture) {
      let uv;
      if (mat.uvWorld && mat.texture) {
        uv = new Float32Array(n * 2);
        const s = 1 / mat.uvWorld;
        for (let i = 0; i < n; i++) {
          const p = i * 3;
          const ax = Math.abs(bag.nrm[p]), ay = Math.abs(bag.nrm[p + 1]), az = Math.abs(bag.nrm[p + 2]);
          let u, v;
          if (ay >= ax && ay >= az) { u = bag.pos[p] * s; v = bag.pos[p + 2] * s; }
          else if (ax >= az) { u = bag.pos[p + 2] * s; v = bag.pos[p + 1] * s; }
          else { u = bag.pos[p] * s; v = bag.pos[p + 1] * s; }
          uv[i * 2] = u;
          uv[i * 2 + 1] = v;
        }
      } else {
        if (bag.uv.length !== n * 2) throw new Error(`missing UVs for textured material ${mat.name}`);
        uv = new Float32Array(bag.uv);
      }
      const uvView = addView(Buffer.from(uv.buffer, uv.byteOffset, uv.byteLength), 34962);
      attributes.TEXCOORD_0 = addAccessor(uvView, 5126, n, 'VEC2');
    }
    const indexAcc = addAccessor(iv, wideIdx ? 5125 : 5123, bag.idx.length, 'SCALAR');

    const base = (mat.base || [0.5, 0.5, 0.5, 1]).slice(0, 4);
    const material = {
      name: mat.name,
      pbrMetallicRoughness: {
        baseColorFactor: base,
        metallicFactor: mat.metallic ?? 0,
        roughnessFactor: mat.roughness ?? 0.85,
      },
    };
    if (mat.emissive) material.emissiveFactor = mat.emissive;
    if (mat.doubleSided) material.doubleSided = true;
    if (mat.alpha != null) {
      base[3] = mat.alpha;
      material.alphaMode = 'BLEND';
    }
    if (mat.texture) material.pbrMetallicRoughness.baseColorTexture = { index: addTexture(mat.texture), texCoord: 0 };
    if (mat.emissiveTexture) material.emissiveTexture = { index: addTexture(mat.emissiveTexture), texCoord: 0 };
    if (mat.roughnessTexture) material.pbrMetallicRoughness.metallicRoughnessTexture = { index: addTexture(mat.roughnessTexture), texCoord: 0 };
    if (mat.normalTexture) material.normalTexture = { index: addTexture(mat.normalTexture), texCoord: 0, scale: mat.normalScale ?? 1 };
    materials.push(material);
    primitives.push({
      attributes,
      indices: indexAcc,
      material: materials.length - 1,
      mode: 4,
    });
  }

  const binBuf = (() => {
    let b = Buffer.concat(chunks, binLen);
    const p = pad(b.length);
    if (p) b = Buffer.concat([b, Buffer.alloc(p)]);
    return b;
  })();

  const gltf = {
    asset: { version: '2.0', generator },
    extensionsUsed: ['KHR_mesh_quantization'],
    extensionsRequired: ['KHR_mesh_quantization'],
    scene: 0,
    scenes: [{ nodes: [0], name }],
    nodes: [{ mesh: 0, name, translation: center, scale: [half, half, half] }],
    meshes: [{ name, primitives }],
    materials,
    accessors,
    bufferViews,
    buffers: [{ byteLength: binBuf.length }],
  };
  if (textures.length) {
    gltf.textures = textures;
    gltf.images = images;
    gltf.samplers = [{ magFilter: 9729, minFilter: 9987, wrapS: 10497, wrapT: 10497 }];
  }

  let jsonBuf = Buffer.from(JSON.stringify(gltf), 'utf8');
  const jsonPad = pad(jsonBuf.length);
  if (jsonPad) jsonBuf = Buffer.concat([jsonBuf, Buffer.alloc(jsonPad, 0x20)]);
  const header = Buffer.alloc(12);
  header.writeUInt32LE(0x46546c67, 0);
  header.writeUInt32LE(2, 4);
  header.writeUInt32LE(12 + 8 + jsonBuf.length + 8 + binBuf.length, 8);
  const jh = Buffer.alloc(8);
  jh.writeUInt32LE(jsonBuf.length, 0);
  jh.writeUInt32LE(0x4e4f534a, 4);
  const bh = Buffer.alloc(8);
  bh.writeUInt32LE(binBuf.length, 0);
  bh.writeUInt32LE(0x004e4942, 4);
  fs.writeFileSync(file, Buffer.concat([header, jh, jsonBuf, bh, binBuf]));
  let vertices = 0, tris = 0;
  for (const pr of primitives) {
    vertices += accessors[pr.attributes.POSITION].count;
    tris += accessors[pr.indices].count / 3;
  }
  return {
    file, primitives: primitives.length, materials: materials.length, vertices, tris, bytes: fs.statSync(file).size,
    images: images.map((im) => `${im.name} (${im.mimeType})`),
  };
}
