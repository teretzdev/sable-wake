import { defineConfig } from 'vite';

const allowedHosts = [
  '9qh7iefcks-3000.agent37.app',
  'pv-193c0c48eb18-agent37-c6e71699-0a66-4225-94aa-2f30fa91d9b4.freebuff.site',
  'pv-d671637d94bf-agent37-65b59980-6190-45a3-bfa6-ffc8f6b091f4.freebuff.site',
  'd9wki9pglg-3000.agent37.app',
];

export default defineConfig({
  server: { host: '0.0.0.0', port: 3000, allowedHosts },
  preview: { host: '0.0.0.0', port: 3000, allowedHosts },
});
