import { cpSync, existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

// Preview hostnames are supplied at runtime so they never land in the repo.
// Comma-separated: only these exact hosts are allowed.
const previewHosts = (process.env.PREVIEW_HOST ?? '')
  .split(',')
  .map((h) => h.trim())
  .filter(Boolean);

// The dungeon gallery and its 3D viewer are plain HTML beside their own images
// and GLBs, so they are not part of the app graph. The build copies that folder
// in whole; every link inside it is relative, so it works at any base path.
const gallery = fileURLToPath(new URL('./files', import.meta.url));
const galleryOut = fileURLToPath(new URL('./dist/files', import.meta.url));

const galleryPlugin = {
  name: 'copy-gallery',
  apply: 'build' as const,
  closeBundle() {
    if (!existsSync(gallery)) return;
    cpSync(gallery, galleryOut, { recursive: true });
  },
};

export default defineConfig({
  plugins: [react(), galleryPlugin],
  server: {
    host: '0.0.0.0',
    port: 3000,
    // Only the exact preview hostname is allowed; no blanket allowance.
    allowedHosts: previewHosts.length ? previewHosts : undefined,
  },
  test: {
    // The imported scenes carry their own node:test files; they are not ours to run.
    exclude: ['**/node_modules/**', '**/dist/**', 'vendor/**'],
  },
});
