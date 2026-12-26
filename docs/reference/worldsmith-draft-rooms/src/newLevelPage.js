import mapUrl from "../worldsmith/maps/riverwatch-scrapring-klown-keep-run.png?url";
import { NEW_LEVEL, roomById, sceneById, crossingFor } from "./newLevel.js";
import { createNewLevelView, KIND_CSS } from "./newLevelBuild.js";

const KIND_SHORT = { plank: "planks", spring: "spring", slide: "tube", chute: "chute", coaster: "coaster" };

let view;

const SCENE_COLOURS = { 1: "#ffd24a", 2: "#ff8a3d", 3: "#22e6ff", 4: "#ff2fb4", 5: "#a6ff3d" };

const h = (tag, attrs = {}, children = []) => {
  const node = document.createElement(tag);
  for (const [k, v] of Object.entries(attrs)) {
    if (v === undefined || v === null || v === false) continue;
    if (k === "class") node.className = v;
    else if (k === "text") node.textContent = v;
    else if (k.startsWith("data-")) node.setAttribute(k, v);
    else if (k.startsWith("on") && typeof v === "function") node.addEventListener(k.slice(2), v);
    else node.setAttribute(k, v === true ? "" : v);
  }
  for (const child of [].concat(children).flat(Infinity)) {
    if (child === undefined || child === null || child === false) continue;
    node.append(child.nodeType ? child : document.createTextNode(String(child)));
  }
  return node;
};

const { w: IW, h: IH } = NEW_LEVEL.image;
const pct = (v, total) => `${((v / total) * 100).toFixed(2)}%`;

/* ------------------------------------------------------------ the lede */

const lede = document.getElementById("nlLede");
lede.textContent = `${NEW_LEVEL.tagline} A new 3D level built from the live WorldSmith session (5 scenes) and the live WorldSmith procgen map (10 rooms). The rooms are islands in a spiked pit, each built round one landmark from the session (the north gate, the three dark tents, the fighting bowl under the Grand Top, the Crooked House, the tilted teacup, the spiked pits, the Klownlock Gate mouth, the Showground Big Top with the key, the exit chute and the Klown Keep with the lime warden head). Rooms 3, 4, 5 and 8 reuse the park's own models: the Grand Top, the Crooked House, the Tilted Teacup Exchange and the Showground big top. You cannot walk between them: every link is a crossing — planks, spring pads, a funhouse tube, a coaster track or a service chute. Every island carries a scene board above its landmark with its scene name and objective, and every crossing has a floating badge with its type. Select a room to highlight its crossings, then click a crossing or its Cross button to ride across. Use Walk the route to ride the whole 18-step map walk. On the WorldSmith map the crossing types are drawn between the room markers. Status: draft-unapproved. The built park does not change.`;

/* ------------------------------------------------------- the map toggle */

const mapPanel = document.getElementById("nlMapPanel");
const mapToggle = document.getElementById("nlMapToggle");
mapToggle?.addEventListener("click", () => {
  const show = mapPanel.hidden;
  mapPanel.hidden = !show;
  mapToggle.classList.toggle("on", show);
  mapToggle.setAttribute("aria-pressed", String(show));
});

/* --------------------------------------------------------------- the map */

const mapWrap = document.getElementById("nlMap");
const mapImg = h("img", { class: "nl-map-img", src: mapUrl, alt: "WorldSmith procgen map: ten numbered rooms, rooms 7, 8 and 9 round, entry stairs at room 1", draggable: "false" });
mapWrap.append(mapImg);

// crossing lines and their type labels over the map, so the whole route reads at a glance
const SVG_NS = "http://www.w3.org/2000/svg";
const svgEl = (tag, attrs = {}, text) => {
  const node = document.createElementNS(SVG_NS, tag);
  for (const [k, v] of Object.entries(attrs)) node.setAttribute(k, v);
  if (text !== undefined) node.textContent = text;
  return node;
};
const mapSvg = svgEl("svg", { viewBox: `0 0 ${IW} ${IH}`, class: "nl-map-svg", "aria-hidden": "true" });
for (const c of NEW_LEVEL.crossings) {
  const a = roomById(c.from);
  const b = roomById(c.to);
  const colour = KIND_CSS[c.kind];
  const line = svgEl("line", {
    x1: a.x,
    y1: a.y,
    x2: b.x,
    y2: b.y,
    stroke: colour,
    "stroke-width": 9,
    "stroke-linecap": "round",
  });
  if (c.kind === "spring") line.setAttribute("stroke-dasharray", "4 20");
  if (c.kind === "coaster") line.setAttribute("stroke-dasharray", "24 12");
  mapSvg.append(line);
  const mx = (a.x + b.x) / 2;
  const my = (a.y + b.y) / 2;
  mapSvg.append(svgEl("text", { x: mx, y: my, "text-anchor": "middle", "dominant-baseline": "middle", fill: colour, class: "nl-map-kind" }, KIND_SHORT[c.kind].toUpperCase()));
}
mapWrap.append(mapSvg);

const markers = new Map();
for (const room of NEW_LEVEL.rooms) {
  const colour = SCENE_COLOURS[room.scene];
  const kinds = room.links.map((n) => KIND_SHORT[crossingFor(room.id, n).kind]).join(" · ");
  const marker = h(
    "button",
    {
      type: "button",
      class: "nl-marker",
      title: `Room ${room.id} · ${room.title} · crossings: ${kinds}`,
      "aria-label": `Room ${room.id}: ${room.title}. Scene ${room.scene}. Crossings: ${kinds}.`,
      style: `left:${pct(room.x, IW)};top:${pct(room.y, IH)};--sc:${colour}`,
      onclick: () => selectRoom(room.id),
    },
    [
      h("span", { class: "nl-marker-scene", text: `S${room.scene}` }),
      h("span", { class: "nl-marker-num", text: String(room.id) }),
      h("span", { class: "nl-marker-links", text: kinds }),
    ],
  );
  mapWrap.append(marker);
  markers.set(room.id, marker);
}

const legend = document.getElementById("nlLegend");
legend.append(
  h("span", { text: "Marker: room number, scene (S1–S5) and crossing types from that room." }),
  ...NEW_LEVEL.scenes.map((s) => h("span", { class: "nl-legend-item", style: `--sc:${SCENE_COLOURS[s.id]}` }, [h("i", {}), `Scene ${s.id}`])),
  ...Object.keys(KIND_SHORT).map((k) =>
    h("span", { class: "nl-kind-key", style: `--sc:${KIND_CSS[k]}` }, [h("i", {}), KIND_SHORT[k]]),
  ),
  h("span", { text: `Map: ${NEW_LEVEL.source.mapTitle} · ${NEW_LEVEL.source.mapSettings.layout} · rooms ${NEW_LEVEL.source.mapSettings.rooms} · ${NEW_LEVEL.source.mapSettings.circularChance} round rooms.` }),
);

/* --------------------------------------------------------- room details */

const roomCard = document.getElementById("nlRoom");
const travelEl = document.getElementById("nlTravel");
const KIND_LABEL = { plank: "Planks over pits", spring: "Spring pads", slide: "Funhouse tube", chute: "Service chute", coaster: "Coaster track" };
let selectedId = NEW_LEVEL.entry;
let travelTimer = 0;
const play = { active: false, index: 0, timer: 0 };
const playBtn = document.getElementById("nlPlay");

function setTravelText(text, hold = 3200) {
  if (!travelEl) return;
  travelEl.textContent = text || "";
  travelEl.classList.toggle("show", Boolean(text));
  clearTimeout(travelTimer);
  if (text && hold) {
    travelTimer = setTimeout(() => {
      if (!view?.traveling && !play.active) travelEl.classList.remove("show");
    }, hold);
  }
}

function stopPlay() {
  if (!play.active) return;
  play.active = false;
  clearTimeout(play.timer);
  playBtn?.classList.remove("on");
  if (playBtn) playBtn.textContent = "Walk the route (ride crossings)";
}

/** Ride one crossing from `from` to `to`, then select the room we reach. */
function travelTo(from, to, { onDone } = {}) {
  if (!view) return;
  const c = crossingFor(from, to);
  const ride = view.travel(from, to, {
    onArrive: (id) => {
      selectRoom(id, { fromPlay: true });
      setTravelText(`Arrived at room ${id}: ${roomById(id).title}.`, 2600);
      onDone?.(id);
    },
  });
  if (!ride) return;
  setTravelText(`Riding ${c.name} by ${KIND_LABEL[c.kind].toLowerCase()} to room ${to}: ${roomById(to).title}…`, 0);
}

function stepPlay(delay) {
  clearTimeout(play.timer);
  play.timer = setTimeout(() => {
    if (!play.active) return;
    if (play.index >= NEW_LEVEL.route.length - 1) {
      const last = NEW_LEVEL.route[NEW_LEVEL.route.length - 1];
      stopPlay();
      setTravelText(`End of the walk: room ${last}, ${roomById(last).title}.`, 3400);
      return;
    }
    const from = NEW_LEVEL.route[play.index];
    const to = NEW_LEVEL.route[play.index + 1];
    play.index += 1;
    travelTo(from, to, {
      onDone: () => {
        if (play.active) stepPlay(1000);
      },
    });
  }, delay);
}

function startPlay() {
  play.active = true;
  play.index = 0;
  if (view?.traveling) view.stopTravel();
  if (playBtn) {
    playBtn.classList.add("on");
    playBtn.textContent = "Stop the walk";
  }
  selectRoom(NEW_LEVEL.route[0], { fromPlay: true });
  setTravelText("Walking the map from room 1. Riding each crossing in turn.", 0);
  stepPlay(1300);
}

playBtn?.addEventListener("click", () => (play.active ? stopPlay() : startPlay()));

function selectRoom(id, { fromPlay = false } = {}) {
  if (!fromPlay) stopPlay();
  selectedId = id;
  const room = roomById(id);
  view?.focusRoom(id);
  view?.highlightRoom(id);
  for (const [rid, m] of markers) {
    m.classList.toggle("on", rid === id);
    m.setAttribute("aria-pressed", String(rid === id));
  }
  const colour = SCENE_COLOURS[room.scene];
  const scene = sceneById(room.scene);
  roomCard.replaceChildren(
    h("p", { class: "nl-eyebrow", style: `color:${colour}`, text: `Room ${room.id} · ${room.role}` }),
    h("h2", { text: room.title }),
    h("p", { class: "nl-small" }, [
      `${room.shape === "circle" ? "Round room" : "Square room"}. Joined to `,
      ...room.links.map((n, i) => {
        const linkRoom = roomById(n);
        return [
          i ? ", " : "",
          h("button", { type: "button", class: "nl-chip", onclick: () => selectRoom(n), text: `room ${n} · ${linkRoom.title}` }),
        ];
      }),
      ".",
    ]),
    h("p", { class: "nl-small" }, ["Part of ", h("a", { href: `#scene-${scene.id}`, text: `Scene ${scene.id}: ${scene.title}` }), "."]),
    h("ul", { class: "nl-crossings-list" }, room.links.map((n) => {
      const c = crossingFor(room.id, n);
      const other = roomById(n);
      return h("li", {}, [
        h("span", { class: "nl-kind", style: `--sc:${colour}`, text: c.kind }),
        " ",
        h("strong", { text: c.name }),
        ` to room ${n} (${other.title}): ${c.note}`,
        h("br", {}),
        h("button", {
          type: "button",
          class: "nl-go",
          onclick: () => {
            stopPlay();
            travelTo(room.id, n);
          },
          text: `Cross to room ${n} →`,
        }),
      ]);
    })),
    h("ul", { class: "nl-points" }, room.points.map((p) => h("li", { text: p }))),
  );
}

/* ------------------------------------------------------------- the walk */

const walk = document.getElementById("nlWalk");
document.getElementById("nlWalkNote").textContent = `Entry at room ${NEW_LEVEL.entry}. Each step is a link on the map. Branch rooms are walked out and back.`;
NEW_LEVEL.route.forEach((rid, i) => {
  const room = roomById(rid);
  walk.append(
    h("li", {}, [
      h(
        "button",
        { type: "button", class: "nl-walk-btn", style: `--sc:${SCENE_COLOURS[room.scene]}`, onclick: () => selectRoom(rid) },
        [
          h("span", { class: "nl-walk-step", text: String(i + 1) }),
          h("span", { class: "nl-walk-room", text: `Room ${rid}` }),
          h("span", { class: "nl-walk-title", text: room.title }),
          h("span", { class: "nl-walk-scene", text: `S${room.scene}` }),
        ],
      ),
    ]),
  );
});

/* -------------------------------------------------------------- scenes */

const scenesEl = document.getElementById("nlScenes");
scenesEl.append(h("h2", { class: "nl-scenes-head", text: "The five scenes, mapped onto the rooms" }));

const section = (title, items) => (items && items.length ? [h("h4", { text: title }), items] : null);
const list = (items) => h("ul", { class: "nl-list" }, items.map((t) => h("li", { text: t })));

for (const scene of NEW_LEVEL.scenes) {
  const colour = SCENE_COLOURS[scene.id];
  const card = h("article", { class: "nl-scene", id: `scene-${scene.id}`, style: `--sc:${colour}` }, [
    h("header", {}, [
      h("p", { class: "nl-scene-kicker", text: `Scene ${scene.id}` }),
      h("h3", { text: scene.title }),
      h("p", { class: "nl-scene-sub", text: scene.subtitle }),
      h("p", { class: "nl-scene-rooms" }, [
        "Rooms: ",
        ...scene.rooms.map((rid) => {
          const room = roomById(rid);
          return h("button", { type: "button", class: "nl-chip", onclick: () => selectRoom(rid), text: `Room ${rid} · ${room.title}` });
        }),
      ]),
    ]),
    h("p", { class: "nl-objective" }, [h("strong", { text: "Objective. " }), scene.objective]),
    scene.readAloud ? [h("h4", { text: "Set the scene" }), h("blockquote", { class: "nl-read", text: scene.readAloud })] : null,
    scene.features && scene.features.length
      ? [
          h("h4", { text: "Key features" }),
          h(
            "dl",
            { class: "nl-features" },
            scene.features.flatMap((f) => [h("dt", { text: f.name }), h("dd", { text: f.text })]),
          ),
        ]
      : null,
    h("div", { class: "nl-facts" }, [
      section("Monsters", scene.monsters.length ? list(scene.monsters.map((m) => `${m.name} — AC ${m.ac}, HP ${m.hp}`)) : null),
      section("NPCs", scene.npcs.length ? list(scene.npcs) : null),
      section("Traps", scene.traps.length ? list(scene.traps) : null),
      section("Puzzles", scene.puzzles.length ? list(scene.puzzles) : null),
      section("Loot", scene.loot.length ? list(scene.loot) : null),
    ]),
  ]);
  scenesEl.append(card);
}

/* ----------------------------------------------- crossings and 3D view */

const crossingsEl = document.getElementById("nlCrossings");
crossingsEl.append(
  h(
    "span",
    {},
    [
      h("strong", { text: "Crossings (you cannot walk across the pit): " }),
      ...NEW_LEVEL.crossings.map((c, i) => [
        i ? " · " : "",
        h(
          "button",
          {
            type: "button",
            class: "nl-chip",
            title: `Ride ${c.name} from room ${c.from} to room ${c.to}`,
            onclick: () => {
              stopPlay();
              travelTo(c.from, c.to);
            },
          },
          [`${KIND_LABEL[c.kind]}: ${c.name} (${c.from}–${c.to})`],
        ),
      ]),
    ],
  ),
);

document.querySelectorAll(".nl-views [data-view]").forEach((btn) => {
  btn.addEventListener("click", () => {
    stopPlay();
    view?.stopTravel();
    document.querySelectorAll(".nl-views [data-view]").forEach((b) => b.classList.toggle("on", b === btn));
    view?.setView(btn.dataset.view);
  });
});

/* ---------------------------------------------------------------- foot */

const foot = document.getElementById("nlFoot");
foot.append(
  h("p", {
    text: `Sources: WorldSmith session saved as ${NEW_LEVEL.source.session}; WorldSmith procgen map saved as ${NEW_LEVEL.source.mapImage} (${NEW_LEVEL.source.mapTitle}); map notes ${NEW_LEVEL.source.mapNotes}. Both generated live on ${NEW_LEVEL.source.sessionGenerator} and ${NEW_LEVEL.source.mapGenerator} and saved to My Creations.`,
  }),
  h("ul", { class: "nl-list" }, NEW_LEVEL.notes.map((n) => h("li", { text: n }))),
);

selectRoom(NEW_LEVEL.entry);
view = createNewLevelView(document.getElementById("nl3d"), {
  onSelect: (id) => selectRoom(id),
  onCrossing: (cid) => {
    const c = NEW_LEVEL.crossings.find((x) => x.id === cid);
    if (!c) return;
    stopPlay();
    const from = selectedId === c.to ? c.to : c.from;
    const to = from === c.from ? c.to : c.from;
    travelTo(from, to);
  },
});
view.highlightRoom(NEW_LEVEL.entry);
