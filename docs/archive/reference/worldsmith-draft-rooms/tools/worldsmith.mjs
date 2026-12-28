import { mkdirSync, writeFileSync } from "node:fs";
import { WORLDSMITH_PARTS, BASELINE_TEMPLATE, worldsmithPack } from "../src/worldsmith.js";
import { GENERATED } from "./generated-output.mjs";

mkdirSync("worldsmith/generators", { recursive: true });
writeFileSync("worldsmith/parts.json", JSON.stringify(worldsmithPack(), null, 2) + "\n");

const baseline = `## Baseline template (start every generation from this)

- **Theme:** ${BASELINE_TEMPLATE.theme}
- **Look, day:** ${BASELINE_TEMPLATE.look.day}
- **Look, dusk:** ${BASELINE_TEMPLATE.look.dusk}
- **Palette:** ${BASELINE_TEMPLATE.look.palette.join(" ")}
- **Scale rule:** ${BASELINE_TEMPLATE.scaleRule}
- **Graphics baseline:** ${BASELINE_TEMPLATE.graphics.join(", ")}
- **Model baseline:** ${BASELINE_TEMPLATE.model}
- **Numbers:** ${BASELINE_TEMPLATE.numbers}
- **Safety rule:** ${BASELINE_TEMPLATE.approvalRule}
`;

for (const p of WORLDSMITH_PARTS) {
  const md = `# Generator copy — ${p.name}

- **Part id:** \`${p.id}\`
- **Kind:** ${p.kind}
- **Status:** ${p.status}
- **WorldSmith generator:** \`https://www.worldsmith.io/generator/${p.generator}\`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x ${p.anchor.x}, z ${p.anchor.z}
- **Size:** ${p.size}
- **Strange scale:** ${p.oddScale}

${baseline}
## Prompt

${p.prompt}

## Output from WorldSmith

${GENERATED[p.id] || (p.id === "teacup-shop" ? GENERATED.exchange : "") || "_Not generated in the browser yet. Open the generator link above, paste this prompt, generate, then copy the result here._"}
`;
  writeFileSync(`worldsmith/generators/${p.id}.md`, md);
}

// attractions list
const group = (status) => WORLDSMITH_PARTS.filter((p) => p.status === status);
const row = (p) => `| ${p.name} | ${p.kind} | (${p.anchor.x}, ${p.anchor.z}) | ${p.size} | ${p.oddScale} |`;
let at = `# Riverwatch Scrapring — attractions and what is going on

Every attraction in the park, where it stands on the pad (metres, x and z), and what happens there.
The draft expansion is marked **draft**. Nothing existing was moved or replaced.

## Built park

| Attraction | Kind | Place (x, z) | Size | What happens / strange scale |
| --- | --- | --- | --- | --- |
${group("existing").map(row).join("\n")}

## Draft expansion — not approved yet

| Attraction | Kind | Place (x, z) | Size | What happens / strange scale |
| --- | --- | --- | --- | --- |
${group("draft-unapproved").map(row).join("\n")}

## Things going on in the park

- **24 s loop (src/motion.js)** — Grand Top roof, rings and hoops turn; the big wheel turns and its cars stay upright; flags and streamers flap; bulbs and UV tubes chase; cranes slew and hooks swing; flame jets flicker.
- **Clicks** — big wheel, wall of death, Grand Top and the big tents answer a click; the helter-skelter and mirror tunnel start camera rides; the draft key, gate, pits, warden head and teacup shop answer clicks too.
- **Camera rides** — the helter-skelter follows the slide round the ring and ends on the mat; the mirror tunnel ride bends into the big top and stops at the centre, beside the key crate.
- **Guided tour** — button or T: nine views with a 5.2 s pause; drag or Escape stops it.
- **Visitors** — walkers on the midway, queues at the four slide stops, groups round the bowl (live only).
- **Dusk** — N or ?dusk=1: a 1.5 s fade to violet night, moon and stars, six blacklight lamps.
- **Klown Keep quest** — click the locked Klown Gate: the Klownlock riddle panel opens ("I laugh without lungs, bite without hunger, and open only for the one who carries me home."). A wrong answer or picking the lock trips the teeth trap: the gate bites, honks and sulks for a minute. Take the oversized key from the crate under the big top, answer "The key", and the gate swings open with a 300 gp neon stash in the threshold. Click the open gate again: the hidden mechanism seals it with barred teeth for 10 minutes. Each click on the lime warden head rolls a d20 attack against AC 12 (12 or more hits, a natural 1 misses, a natural 20 hits); the head has 24 hp and takes 8 damage a hit. A miss deals no damage and triggers no save. Every hit or the breaking hit triggers Warden Morale, a DC 13 Wisdom save (+1) for each klown that can see or hear it. A klown that fails panics for 1 minute, moves toward the nearest exit on its turn (or attacks the nearest non-klown creature if no exit is open) and repeats the save at the end of each 6 s turn.
- **The Tilted Teacup Exchange** — a draft 30 ft cracked porcelain teacup shop at (-42, 43), west of the keep: chain-ladder, tilted shelves, 12 ft counter with bucket and pulley, 4 ft teaspoon door bar, neon fungus, violet lanterns, and aisles of ride-cars, mannequins, signs and wind-up klown heads.
- **Audio** — off until S or the Sound button: crowd murmur, calliope, bass and a klaxon every 32 steps.
- **Outer coasters** — two neon blacklight figure-eight coasters run outside the moat (east and south-west), two three-car trains each.
`;
writeFileSync("worldsmith/ATTRACTIONS.md", at);
console.log("wrote", WORLDSMITH_PARTS.length, "parts and generator copies");
