# AI setup: OhMyGame + 9Router free models

Recorded Dec 23, 2026. Decision row 42 in `18-merge-decisions.md`.

The first try used Nous Research / Solar Mini 4.5 free. That needs a Nous
Portal API key, and the key was not available. The setup now uses 9Router
with the OpenCode Free provider. It needs no sign-up and no API key from the
user.

## What runs where

| Part | Where | Notes |
|---|---|---|
| OhMyGame engine and CLI (`omg`) | `~/.local/share/omg`, `~/.local/bin/omg` | Version 0.0.0-beta.6.3. Linux gets the CLI only. |
| 9Router gateway | `npm install -g --prefix "$HOME/.local" 9router` | Version 0.6.5. Listens on `http://127.0.0.1:20128/v1` only. |
| 9Router data | `~/.9router/` | SQLite database, `omg.key`, `cookies.txt`, `server.log`. |
| 9Router dashboard | `http://127.0.0.1:20128` | Local only. First-run password is `123456`. Change it in the dashboard. |
| OhMyGame provider `p9router` | `~/.ohmygame/providers.json` | Base URL `http://127.0.0.1:20128/v1`, key from the 9Router dashboard. |
| Pi agent | bundled with OhMyGame | Uses the `omg` provider list. |

The OhMyGame provider is named `9router`. OhMyGame adds a prefix because the
name starts with a digit, so the provider id is `p9router`.

## Free models

The free lane is OpenCode Free (`oc/` in 9Router). It has no auth. List the
models that are free now:

```bash
curl -sS https://opencode.ai/zen/v1/models -H 'x-opencode-client: desktop' \
  | node -e "let s='';process.stdin.on('data',d=>s+=d).on('end',()=>{const j=JSON.parse(s);const a=Array.isArray(j)?j:j.data;console.log(a.filter(m=>/-free$/.test(m.id)||['big-pickle','iceman-free'].includes(m.id)).map(m=>m.id).join('\n'))})"
```

Models added to OhMyGame on Dec 23, 2026 (all in `oc/`):

- `oc/deepseek-v4.1-flash-free` (default)
- `oc/mimo-v2.6-flash-free`
- `oc/big-pickle`
- `oc/iceman-free`
- `oc/nemotron-3.5-super-vl-free`
- `oc/jev-1.13-free`
- `oc/nemotron-3.5-lightning-free`
- `oc/hy4-flash-free`
- `oc/muse-ember-1.1-free`
- `oc/flint-v1.1-free`

The 9Router static `oc/` list was out of date. The model list from
`opencode.ai/zen` is the live one. Models marked dead there return
"Model is unavailable". If a model is gone, pick another from the live
list and add it with:

```bash
omg provider add 9router http://127.0.0.1:20128/v1 <model-id> ... --api openai-completions --auth api_key --key "$(cat ~/.9router/omg.key)"
```

Add all models again, because `provider add` replaces the list. Use
`omg provider update 9router --help` for a smaller change.

## Checked on Dec 23, 2026

- 9Router chat through `oc/deepseek-v4.1-flash-free` returned `OK`.
- `oc/mimo-v2.6-flash-free` returned `OK`.
- `omg provider list` shows `p9router   set`.
- `omg chat models` lists the 10 models and marks `DeepSeek V4.1 Flash` as
  default.
- `omg chat start` (no `--model`) started a chat on
  `oc/deepseek-v4.1-flash-free`, and `omg chat send` returned `READY`.
- The earlier `nous` provider was removed because no key was set.

## Checked on Dec 24, 2026

- File edit test: chat `d510f8f0` on the default free model edited a scratch file
  (`line two` -> `line two edited`). The chat asked yes/no for shell commands; file edits
  ran without a prompt in `accept-edits` mode. `omg chat undo 11` put the file back.
  See `27-raid-slice-handoff.md`.
- **Free usage limit hit.** All 10 `oc/` models (OpenCode Free lane) now answer
  `429 FreeUsageLimitError: Free usage limit reached`. New OhMyGame chats read files but
  then fail on this 429. The other 9Router models need provider credentials that are not
  connected. The first raid slice was therefore built directly by Buffy. The limit may
  reset over time; check with a one-line `OK` test through `http://127.0.0.1:20128/v1`.
  Long briefs also time out at 120 s on this lane; keep briefs short and use `--effort off`.

## Checked on Dec 24, 2026 (later)

- The 9Router home install was gone after a restore. Reinstalled it with the
  `npm install -g --prefix "$HOME/.local" 9router` command below and started it again.
- The free lane works again. `oc/deepseek-v4.1-flash-free` answered `OK` (finish
  `stop`), and `oc/big-pickle` returned a reply. No 429. The live OpenCode list
  still shows 10 free models.

## Checked on Dec 24, 2026 (evening)

- The free lane worked for three OhMyGame turns (chat `e5e3636f` two turns, chat `eef371ae`
  one turn), then hit `429 FreeUsageLimitError` again on all `oc/` models at about 17:20
  (tested `oc/deepseek-v4.1-flash-free`, `oc/big-pickle`, `oc/mimo-v2.6-flash-free`).
  The 4th turn stopped with no file changes. Wait for the limit to reset and test with a
  one-line `OK` call before sending more.

## After a restore

Processes and home installs do not stay after an archive restore. Run these
steps again in the VM home:

```bash
export PATH="$HOME/.local/bin:$PATH"

# 1. Install 9Router (OhMyGame home install is the same as before if it is gone).
npm install -g --prefix "$HOME/.local" 9router

# 2. Start 9Router, local only. wreq-js is an optional dependency for the
#    OpenCode free lane; install it in the runtime folder.
(cd ~ && nohup setsid 9router --no-browser --skip-update --host 127.0.0.1 --log >> ~/.9router/server.log 2>&1 < /dev/null &)
cd ~/.9router/runtime && npm install wreq-js && cd -

# 3. Restart once after the wreq-js install, so the server finds it.
```

If `~/.9router/db` is gone, log in to the dashboard with password `123456`,
create a new API key (name `omg`), save it in `~/.9router/omg.key` with mode
600, and set it on the provider without printing it:

```bash
omg provider add 9router http://127.0.0.1:20128/v1 <the 10 model ids> \
  --api openai-completions --auth api_key --key "$(cat ~/.9router/omg.key)"
```

The key and the chat database live only in the VM home, not in the repo.

## Checked on Dec 27, 2026 (restore + retry)

- After the restore, 9Router and pi were symlinks only. Reinstalled:
  `npm install -g --prefix "$HOME/.local" 9router` and
  `npm install -g --prefix "$HOME/.local" @earendil-works/pi-coding-agent` (OhMyGame's pi fork, version 1.12.0;
  `@mariozechner/pi-coding-agent` is not the one `omg` looks for).
- `omg` resolves the pi package from the engine folder, so link it there:
  `mkdir -p ~/.local/share/omg/lib/node_modules/@earendil-works && ln -sfn ~/.local/lib/node_modules/@earendil-works/pi-coding-agent ~/.local/share/omg/lib/node_modules/@earendil-works/pi-coding-agent`.
  Then `omg chat agents` shows `pi  OhMyGame  1.12.0  (new chats)`.
- Start 9Router from the home folder: `(cd ~ && nohup setsid 9router --no-browser --skip-update --host 127.0.0.1 --log >> ~/.9router/server.log 2>&1 < /dev/null &)`.
  Do not kill it with `pkill -f 9router`: the pattern matches your own shell command line. Use `~/.9router/launcher.pid`.
- Free lane check: `oc/deepseek-v4.1-flash-free`, `oc/big-pickle` and `oc/mimo-v2.6-flash-free` all answered
  `OK` (0.7-1.9 s, finish `stop`), no 429. Use `max_tokens` 400 for the one-line test; 8 tokens is all reasoning
  and returns empty content.
- OhMyGame chat `4cca9540` ran fix batch 8 (room guards) in one turn: edits, `tsc`, `build` and its own esbuild
  check all passed.

## Checked on Dec 29, 2026 — OhMyGame publish and Freebuff provider

The user asked to push the project to OhMyGame and to use Freebuff as the OhMyGame model
provider. The official Freebuff API key (`https://api.freebuff.page/v1`, freebuff.com/account/api)
is not free: it spends paid plan hours. The free lane is the Freebuff account login through the
MIT third-party bridge `fb9r` (github.com/Godde3s/freebuff-9router-provider v1.2.0), run on this
computer only.

### Freebuff provider (local bridge, not in the repo)

```bash
# 1. Bridge source and login (once). Login is the official freebuff.com browser code flow.
git clone --depth 1 https://github.com/Godde3s/freebuff-9router-provider.git \
  ~/.local/share/freebuff-9router-provider
cd ~/.local/share/freebuff-9router-provider && node bin/fb9r.js login
# Login is kept in ~/.config/freebuff-9router/credentials.json (0600), account stldeveloper@gmail.com.

# 2. Start it. The old default host codebuff.com now answers HTTP 405 on the API paths;
#    www.codebuff.com answers. Helper script: ~/.local/bin/freebuff-provider
FB9R_API_BASE=https://www.codebuff.com setsid node bin/fb9r.js serve > /tmp/fb9r-serve.log 2>&1 < /dev/null &

# 3. OhMyGame provider "freebuff" -> http://127.0.0.1:8787/v1, no local key; default model
#    freebuff/z-ai/glm-5.3-flash. Old p9router (9Router on 127.0.0.1:20128, not running) disabled.
omg provider add freebuff http://127.0.0.1:8787/v1 z-ai/glm-5.3-flash deepseek/deepseek-v4-flash \
  mimo/mimo-v2.5 upstage/solar-mini4 upstage/solar-pro4 minimax/minimax-m3 openai/gpt-6-luna \
  stealth/space-bunny-alpha google/gemini-3.8-flash --api openai-completions --auth none
omg provider enable p9router --no-enabled
```

- pi 1.12.0 reinstalled and linked as on Dec 27 (`omg chat models --agent pi` lists the 9
  `freebuff/...` models, `freebuff/z-ai/glm-5.3-flash` is default).
- **Live test Dec 29:** `omg chat start --agent pi --model freebuff/z-ai/glm-5.3-flash --mode ask`
  then `omg chat send` reached Freebuff and got HTTP 429 `rate_limited` (pool Freebucks, limit 20,
  recentCount 125, period pacific_day, resetAt 2026-12-30T06:00:00Z). The path works, but no
  reply came back in this session. Retry after the reset.
- Processes and home installs do not survive an archive restore: repeat the clone, login, start
  and provider-add steps above.

### Published to OhMyGame

```bash
omg account login teretz@gmail.com            # emails a 6-digit code; then --code <code>
omg share publish --yes --title "Sable-Wake" \
  --description "Scavenge the junkyard, build a mech in the garage, take the arena, and run the raid for rare parts. Browser build."
```

- Account: Jason James (teretz@gmail.com). Share id `71864bec-4e15-4f6d-a183-66324ebee76c`,
  link https://ohmygame.ai/g/y9phbg (HTTP 200). Listing title `Sable-Wake`.
- Shared from the web project in the repo root (`package.json` -> `npm run build` -> `dist/`,
  the Three.js browser game, 5 files, 1.5 MB). This is **not** the Unity build.
  Republish with the same command after changes. `.ohmygame/share.json` holds the link (untracked).

## Checked on Dec 29, 2026 (later) — 9Router back, Freebuff format check, WebGL publish

### 9Router is available again

- After the restore, `~/.local/bin/9router` was a broken link (`~/.local/lib/node_modules/9router`
  was gone) and nothing listened on 20128. Reinstalled with
  `npm install -g --prefix "$HOME/.local" 9router` (0.6.5) and started it with the command in
  "After a restore".
- `omg provider enable p9router` turned the `p9router` provider back on. Both custom providers are
  now enabled: `p9router   set` and `freebuff   not set`.
  `freebuff` shows `not set` because it needs no key (`--auth none`); it is set up and enabled.
- Checked: `oc/big-pickle` through `http://127.0.0.1:20128/v1` returned `OK` (1.6 s). OhMyGame
  chat `50989718` (`omg chat start --agent pi --model p9router/oc/big-pickle --mode ask`) replied
  `READY` to `omg chat send "Reply with the single word: READY"`.
- `omg chat models --agent pi` lists the 10 `p9router/...` models and the 9 `freebuff/...` models.

### Freebuff bridge does NOT speak the current request format

Checked `fb9r` v1.2.0 source (Oct 2026) against the current official Freebuff CLI 0.2.39
(npm `freebuff`, binary of Dec 11, 2026) and live calls to `https://www.codebuff.com`:

- **Bridge (old, per-model flow):** no catalog headers; sends the legacy model id in
  `x-freebuff-model` and in the chat body `model`; uses root agent `base3-free-<model>`.
- **Current Freebuff (catalog mode):**
  1. `GET /api/v1/freebuff/models` with `Authorization`, `x-freebuff-catalog-protocol: 1`,
     `x-freebuff-client: cli`, `x-freebuff-client-version: 0.2.39` -> rows with `key`, `handle`
     (`fbm1....`), `displayName`, `access`, `legacyDigests`, and a `fetchId`.
  2. `POST /api/v1/freebuff/session/admission` with `x-freebuff-model: <handle>`,
     `x-freebuff-catalog-protocol: 1`, `x-freebuff-catalog-fetch: <fetchId>`,
     `x-freebuff-wallet-spend-limit: session`, `x-freebuff-client-version: 0.2.39`.
  3. `POST /api/v1/agent-runs {action:"START", agentId:"base3-free-catalog"}` with the catalog
     headers.
  4. `POST /api/v1/chat/completions` with body `model: <handle>`, first system message
     `You are Buffy, the coding agent behind Codebuff.`, headers `x-freebuff-catalog-protocol`,
     `x-freebuff-catalog-fetch`, `x-freebuff-model: <handle>`, `x-freebuff-instance-id`,
     `x-freebuff-acting-user-id`, `x-freebuff-client-version: 0.2.39` and `x-freebuff-env`;
     `codebuff_metadata` carries `run_id`, `cost_mode: "free"`, `freebuff_instance_id`,
     `freebuff_client_env`.
- **Why the 429 named deepseek, not GLM:** the current catalog (14 rows today) no longer has
  `z-ai/glm-5.3-flash`. Freebuff silently resolves the unknown legacy id to its default
  `DeepSeek V4.1 Flash Fast`, so the error body names `deepseek/deepseek-v4-flash`. Open models
  today: DeepSeek V4.1 Flash Fast, DeepSeek V4.1 Flash, DeepSeek V4.1 Flash Efficient, Solar Mini
  4.5, Solar Pro 4, Glyph Cluster, Nemotron 3.5 Lightning, Beam 1.0, Flint 1.1. Locked (paid
  plan): GPT-6 Luna, Muse Spark 1.3, GPT-6.1 Terra, Claude Haiku 5.5, Muse Ember. MiMo 2.5,
  MiniMax M3, Gemini 3.8 Flash and Space Bunny are gone. The OhMyGame `freebuff` model list is
  stale for the same reason.
- **The 429 is the account daily pool, not the format:** `freebucks` daily limit 20, spent 125
  at 15:18 UTC (140 after two catalog admission probes — do not send more admission calls
  before the reset), reset `2026-12-30T06:00:00Z`. A catalog admission for `Solar Pro 4` (price
  0) did succeed (`200 active`), but the chat call then hit `409 session_superseded` ("Only one
  instance per account is allowed") because the same account has another active Freebuff
  session, and `428 waiting_room_required` when no seat is held. No Freebuff reply is verified.
- **To fix:** update the bridge (or replace it with one that speaks catalog mode). `fb9r`
  stays as is for now. Do not present the paid official API key as free. After the daily reset,
  check the format against `fb9r` on an idle account with no other Freebuff session.

### Unity WebGL build -> OhMyGame

- `Assets/Editor/BuildScript.BuildWebGL` builds the scenes in Build Settings (MainMenu, Garage,
  Junkyard, Raid) to `Builds/WebGL` (uncompressed, `index.html` + `Build/`).
- `scripts/publish-unity-webgl.mjs` (`npm run publish:webgl`) previews the upload;
  `node scripts/publish-unity-webgl.mjs --yes` publishes. It writes a local `ohmygame.json` in
  `Builds/WebGL` so `omg` shares the Unity build as its own game. Without that marker, `omg share
  publish` run inside the repo resolves the root `package.json` and re-uploads the Vite `dist/`
  game to `Sable-Wake` instead. Default listing title: `Sable-Wake (Unity WebGL)`. Pass
  `--game <id>` to update an existing listing.
- Tested without a build: a stub folder previewed as 2 files (`index.html`, `Build/test.wasm`);
  missing folder exits 1. The Unity build itself was **not** run here: this VM has no Unity
  Editor, and the user PC Unity MCP server was not connected in this session.
