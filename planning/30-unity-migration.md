# 30 — Unity migration: Breachline from three.js to Unity (Dec 25, 2026)

Decision by the user on Dec 25, 2026:

- Move the **whole Breachline game** from three.js to Unity (project `sable-wake`, Unity 6000.3.22f1).
- Use **Emerald AI 2025** (Unity asset, owned) for combat AI, including humanoid combatants.
- Use **Moveen** (Unity procedural animation asset) for movement animation. The user adds Moveen to
  the Unity project first. Until then, no walking animation work.
- Emerald AI 2025 is copied into this Unity project from `D:/0xx1-mkum8df9` (the 0xx1 arena project).

## Done (Dec 25, 2026)

- `Assets/Emerald AI/` copied from `D:/0xx1-mkum8df9/Assets/Emerald AI` with all `.meta` files (144 MB,
  771 meta files). Demo, Integrations, Combat Actions, Resources and Scripts are included.
- `Packages/manifest.json` adds `com.unity.animation.rigging` 1.4.1 and `com.unity.ugui` 2.0.0.
  Emerald AI needs Animation Rigging (`UnityEngine.Animations.Rigging`) and `UnityEngine.UI`.
- Unity batch import and compile: exit code 0, no compiler errors. The only log noise is demo avatar
  "Rig Error ... B_L_Thigh" import warnings from the Emerald demo models. `Library/PackageCache` holds
  `com.unity.animation.rigging` and `com.unity.ugui`.
- Check: run the batch mode import again after adding scripts:
  `Unity.exe -batchmode -nographics -quit -projectPath <sable-wake> -logFile Temp/unity-import.log`
  and look for `Exiting batchmode successfully` with no `error CS`.

## Default Moveen-style mecha (Dec 25, 2026)

- `Assets/Scripts/Mech/MoveenLegRig.cs`: procedural two-leg walk rig (Moveen-style). Feet stay
  planted in world space, a foot swings to a new spot when the body gets ahead, two-bone IK places
  thigh and shin, body bobs and rolls with the gait. No keyframes.
- `Assets/Scripts/Mech/DefaultMech.cs`: the default mecha, built from box parts in code (steel
  torso, cockpit visor, shoulders, arms, back pack, shoulder cannon, antenna). Every part has a
  BoxCollider on the `Mech` layer; root has a kinematic Rigidbody and a trigger BoardZone
  (radius 4.2 m, `Interact` layer). It walks a patrol line 26,-50 to 34,-50 near the player spawn.
- `DepotBootstrap.Build()` adds the mech to the Depot scene.
- `WorldBuild.Part()` added: mesh + BoxCollider, no Rigidbody, for animated parts.
- Unity batch compile passes. `MoveenLegRig` is a stand-in for the Moveen asset: the Moveen rig
  goes on the same six leg transforms later.

## What is in Unity now

| Area | State |
|---|---|
| Depot raid greybox | `Assets/Scenes/Depot.unity`, `Assets/Scripts/Raid/*.cs` (data, rules, AI, bootstrap). Ported Dec 24. |
| Data | `Assets/StreamingAssets/data/*.json` from `scripts/export-unity-data.ts` (raid, camp, net). |
| Render pipeline | Built-in (Standard shader). No URP package. |
| Emerald AI 2025 | Installed (this change). Not used by any scene yet. |
| Moveen | Not installed. User adds it first. |
| Town, Hinge lab, capers, shops, HUD, net, pinball, camp UI | Still three.js only (`src/scene`, `src/ui`, `src/main.ts`). |

## Migration map (three.js to Unity)

| three.js | Lines | Unity target | Phase |
|---|---|---|---|
| `src/data/*.ts` (raid, world, town, lab, shops, jobs, palettes, camp, net, pinball) | ~2300 | StreamingAssets JSON via `scripts/export-unity-data.ts` (add the rest) | 1 |
| `src/game/*.ts` (rules, clock, heat, inventory, lock, capers, save, raid, net, pinball) | ~2240 | C# under `Assets/Scripts/` (raid rules already ported) | 1–2 |
| `src/scene/world.ts`, `landmarks.ts`, `textures.ts` | ~2500 | Unity town scene and materials (code-built, no downloaded art) | 2 |
| `src/scene/player.ts`, `guards.ts` | ~470 | Player controller + humanoid guard/enemy prefabs with Emerald AI | 2 |
| `src/scene/hinge.ts`, `lab.ts`, `markers.ts` | ~2400 | Unity Hinge and lab scenes | 3 |
| `src/scene/raid.ts`, `pinball.ts` | ~1070 | Depot scene (raid view is greybox in Unity now) + pinball | 3 |
| `src/ui/*`, `src/style.css`, `index.html`, `src/main.ts` HUD | ~5800 | Unity UI (uGUI) and input | 2–4 |
| Network (`src/net`, PeerJS in browser) | ~700 | Not decided: keep browser relay, or Unity Netcode / other | 4 |
| Moveen animation | — | Wait for the user to add Moveen, then hook it to character rigs | 2 |

## Phases

1. **Data and rules in Unity.** Export the remaining data to StreamingAssets. Port the engine-free
   rules to C# with self-tests in the editor (like `RaidSelfTest`).
2. **Town and humanoids in Unity.** Build Grayhaven, Neon Grid and Marrowhold from data. Add the
   player and humanoid guards. Put Emerald AI 2025 on the guards, enemies and mech rivals. Add Moveen
   when the user has installed it.
3. **Hinge, lab, capers, raid and pinball.** Move the remaining scenes and their views.
4. **UI and network.** Move the overlays and HUD. Decide the network approach.
5. **Retire the three.js build** when Unity reaches parity.

## Best course, step by step

Do not start with the whole town. Prove one fight end to end first, then widen.

| Step | Work | Done when |
|---|---|---|
| 0 | `WorldBuild` helper + 9 layers + collision matrix (`31-collider-plan.md`) | **DONE** (Dec 25, 2026): helper and layers compile; no scene uses them yet |
| 1 | **One humanoid prefab** on a code-built bone rig, with a capsule/box collider, NavMeshAgent, Animator and Emerald AI 2025 (patrol, investigate, chase, attack) | one guard chases and fights a capsule player in a test scene |
| 2 | **Moveen** (waiting on user) on the humanoid rig | the humanoid walks with Moveen feet and keeps Emerald AI |
| 3 | **Depot raid in Unity with colliders**: replace greybox boxes with `WorldBuild.Box`, walls/gates/cover/loot/exits get colliders, player = CharacterController, guards = humanoid prefab | walk, loot, start/board mech, fight guards, exit — checked in WebGL build |
| 4 | **Mech prefab**: compound BoxColliders, board/drive, Moveen-style leg IK on the rig where possible | player boards and drives a mech that collides and hits |
| 5 | **Data export**: town, world, lab, shops, jobs, palettes, pinball to StreamingAssets; rules to C# with self-tests | self-test covers all ported rules |
| 6 | **Town**: Grayhaven, Neon Grid, Marrowhold built by `WorldBuild.Box` with colliders | walk all 8 landmarks, enter shops, stand in breach gates |
| 7 | **Hinge, lab, capers, pinball** with colliders and triggers | capers 1–2 playable in Unity |
| 8 | **UI and network** | HUD and overlays in uGUI; network approach decided |

## Open points

- **Humanoid models for Emerald AI:** Emerald AI 2025 needs a rigged character with an Animator,
  NavMeshAgent, colliders and an Animation Profile. The current mechs and humanoids are boxes built
  in code with no skeleton. Plan: build a humanoid bone rig in Unity code (also the base for Moveen),
  or decide to use rigged character models. Planning decision 2 (Dec 23) said "all art stays
  generated in code, no downloaded art" — confirm if that still holds for rigged humans.
- **Render pipeline:** the project is Built-in. Emerald AI works there, but URP gives closer look to
  the three.js game (bloom, fog, shadows). Switching to URP is a separate decision; the greybox shader
  and materials would change.
- **Emerald AI setup helpers:** `D:/0xx1-mkum8df9/Assets/EmeraldSetup` has project-specific scripts
  (Siege*, LLMController). Only the generic patterns were copied in the mind, not in the project. New
  Breachline setup scripts go under `Assets/Scripts/Ai/`.
- **Moveen:** not on this PC. Do not write walking code until the user adds it.
