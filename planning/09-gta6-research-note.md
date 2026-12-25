# 09 — GTA 6 research note (why we build original)

We checked the web on 2026-12-20. These facts answer the early question: "can we refactor GTA 6 into a fantasy version?"

- GTA 6 is closed-source, proprietary software owned by Take-Two / Rockstar. No code is available to refactor.
- GTA 6 launched on November 19, 2026, on PS5 and Xbox Series X|S only. No PC version, no official mod support at that date.
- Rockstar's terms ban decompiling, reverse engineering, modifying, and making derivative works.
- Rockstar's Mod Guidelines (September 10, 2026) ban mods that change or expand official storylines, missions, characters, or assets.
- Take-Two sent GitHub 22 takedown notices between November 24 and December 3, 2026, against projects that decompiled leaked console builds into an unofficial PC build.
- IP lawyers quoted by the BBC say decompiling for redistribution is "largely illegal".

**Decision:** we do not use Rockstar code or assets. We build an original game: one map, three layers (Modern, Sci-fi, Fantasy), with our own rules. See `01-concept-and-decisions.md`.

**Sources**
- Take-Two release: http://www.take2games.com/ir/news/rockstar-games-announces-grand-theft-auto-vi-now-available
- Rockstar legal terms: https://www.rockstargames.com/legal
- Mod guidelines coverage: http://www.gamedeveloper.com/production/-do-not-rockstar-outlines-modding-rules-before-gta-vi-touches-down
- BBC on decompilation: https://www.bbc.com/news/articles/c64gn8pe5eeqo
- PC Gamer on takedowns: https://www.pcgamer.com/games/grand-theft-auto/while-issuing-takedowns-against-thousands-of-unofficial-gta-6-port-projects-online-take-two-casually-confirmed-its-own-commercial-release-of-gta-6-on-pc
- GitHub DMCA notice: https://github.com/github/dmca/blob/master/2026/12/2026-12-15-take-two.md
