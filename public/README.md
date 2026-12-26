# public — assets that ship with the game

Vite serves this folder at the site root and copies it into `dist/` on build. Put only files the game uses here.

## Folders

| Folder | Holds | Formats |
|---|---|---|
| `public/models/` | 3D models | `.glb` first; also `.gltf`, `.obj` + `.mtl` |
| `public/textures/` | Textures, signs, sprites, palettes | `.png`, `.jpg`, `.webp` |
| `public/audio/` | Music and sound | `.ogg` first, `.mp3` fallback |
| `public/fonts/` | Web fonts | `.woff2` |

Each folder has a `.gitkeep` so it exists in git. Keep it, or leave it while the folder is empty.

## Rules

- **No file yet** (Dec 23, 2026). The game draws its textures on canvas and loads no outside asset.
- Name files in lowercase with hyphens, no spaces. Example: `colossus-idle.glb`, not `Colossus Idle (1).glb`.
- In code, use the URL without `public`. Example: `/models/colossus-idle.glb`.
- Add every asset to `src/assets.ts` (key, path, source, licence) and to the chat's `manifest.json` in `planning/chats/<slug>/`.
- Keep each file under about 2 MB unless the user agrees. Big media stays on Drive or a GitHub Release and is linked in the manifest.
- Check the licence first (rule W6). If the licence is unknown, do not ship the file. Log it in `planning/18-merge-decisions.md`.
- Use an open format that loads in the browser. Leave source files (`.blend`, `.psd`, Unity projects) out of `public/`.

## Not here

| What | Goes to |
|---|---|
| Screenshots and reference images | `docs/screenshots/` |
| Other projects for look only | `docs/reference/` |
| Large raw dumps from chats | `raw/chats/<slug>/` |
