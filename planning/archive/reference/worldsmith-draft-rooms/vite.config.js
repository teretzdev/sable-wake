import { defineConfig } from "vite";
import { resolve } from "node:path";

// The park (index.html) and the new level draft (new-level.html) are both pages.
export default defineConfig({
  build: {
    rollupOptions: {
      input: {
        main: resolve(process.cwd(), "index.html"),
        newLevel: resolve(process.cwd(), "new-level.html"),
      },
    },
  },
});
