// Minimal static file server for the VerdantAI Three.js demo.
// Usage: node tools/serve.mjs [port]   (default 5173, or PORT env var)
// If the port is already in use, it tries the next port (up to 20 tries).
// Binds to 127.0.0.1 only.

import http from 'node:http';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readFile, stat } from 'node:fs/promises';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const host = '127.0.0.1';
const startPort = Number(process.argv[2] ?? process.env.PORT ?? 5173);
const maxTries = 20;

const MIME = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'text/javascript; charset=utf-8',
  '.mjs': 'text/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.json': 'application/json; charset=utf-8',
  '.map': 'application/json; charset=utf-8',
  '.svg': 'image/svg+xml',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.webp': 'image/webp',
  '.ico': 'image/x-icon',
  '.wasm': 'application/wasm',
  '.woff': 'font/woff',
  '.woff2': 'font/woff2',
  '.txt': 'text/plain; charset=utf-8',
  '.md': 'text/markdown; charset=utf-8'
};

function send(res, status, body, headers = {}) {
  res.writeHead(status, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store', ...headers });
  res.end(body);
}

const server = http.createServer(async (req, res) => {
  if (req.method !== 'GET' && req.method !== 'HEAD') {
    send(res, 405, 'Method not allowed\n', { Allow: 'GET, HEAD' });
    return;
  }

  let pathname;
  try {
    pathname = decodeURIComponent(new URL(req.url, `http://${host}`).pathname);
  } catch {
    send(res, 400, 'Bad request\n');
    return;
  }

  if (pathname === '/') pathname = '/demo/index.html';

  if (pathname === '/favicon.ico') {
    res.writeHead(204, { 'Cache-Control': 'no-store' });
    res.end();
    return;
  }

  const target = path.resolve(root, `.${pathname}`);
  if (target !== root && !target.startsWith(root + path.sep)) {
    send(res, 403, 'Forbidden\n');
    return;
  }

  try {
    const info = await stat(target);
    if (info.isDirectory()) {
      send(res, 404, 'Not found\n');
      return;
    }
    const data = await readFile(target);
    const type = MIME[path.extname(target).toLowerCase()] ?? 'application/octet-stream';
    res.writeHead(200, {
      'Content-Type': type,
      'Content-Length': data.length,
      'Cache-Control': 'no-store'
    });
    res.end(req.method === 'HEAD' ? undefined : data);
  } catch {
    send(res, 404, 'Not found\n');
  }
});

function listen(port, triesLeft) {
  const onError = (error) => {
    server.off('listening', onListening);
    if (error.code === 'EADDRINUSE' && triesLeft > 0) {
      console.warn(`Port ${port} is already in use, trying ${port + 1}...`);
      listen(port + 1, triesLeft - 1);
      return;
    }
    if (error.code === 'EADDRINUSE') {
      console.error(`Ports ${startPort}-${port} are already in use. Try: node tools/serve.mjs ${port + 1}`);
    } else {
      console.error(error);
    }
    process.exit(1);
  };
  const onListening = () => {
    server.off('error', onError);
    console.log(`VerdantAI tiny-folk diorama: http://${host}:${port}/`);
  };
  server.once('error', onError);
  server.once('listening', onListening);
  server.listen(port, host);
}

listen(startPort, maxTries);
