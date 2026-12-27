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
