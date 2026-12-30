import { fileURLToPath } from 'node:url';
import { defineConfig } from 'vite';
import { activityPlugin } from './scripts/vite-activity-plugin';

const ROOT = fileURLToPath(new URL('.', import.meta.url));

const allowedHosts = [
  '9qh7iefcks-3000.agent37.app',
  'pv-193c0c48eb18-agent37-c6e71699-0a66-4225-94aa-2f30fa91d9b4.freebuff.site',
  'pv-d671637d94bf-agent37-65b59980-6190-45a3-bfa6-ffc8f6b091f4.freebuff.site',
  'd9wki9pglg-3000.agent37.app',
];

// Two pages: index.html is the Sable-Wake task dashboard (the default page), demo.html is the
// three.js Breachline demo slice. The activity plugin adds the "where the work is" data from
// git, the decisions log, the .ohmygame chats and the .session notes.
export default defineConfig({
  plugins: [activityPlugin(ROOT)],
  server: { host: '0.0.0.0', port: 3000, allowedHosts },
  preview: { host: '0.0.0.0', port: 3000, allowedHosts },
  build: {
    rollupOptions: {
      input: {
        dashboard: fileURLToPath(new URL('./index.html', import.meta.url)),
        demo: fileURLToPath(new URL('./demo.html', import.meta.url)),
      },
    },
  },
});
