# 31 — Collider plan for the Unity move (Dec 25, 2026)

How we add colliders to "everything" when Breachline moves from three.js to Unity.
Colliders decide where the player, the guards, the mechs, shots, loot and doors can go.
One rule: the **same data record that builds the view also builds the collider**. Never place
colliders by hand in the Editor, because the scenes are rebuilt from data.

## Done (Dec 25, 2026)

- `ProjectSettings/TagManager.asset`: layers 8–16 are `Ground`, `Wall`, `Cover`, `Door`, `Character`,
  `Mech`, `Interact`, `Breach`, `Debris`.
- `Assets/Scripts/World/WorldBuild.cs`: `Layers` (numbers and masks), `WorldPhysics.Setup()` (trigger
  layers ignore all collisions) and `WorldBuild.Box / Cyl / Mesh` (mesh + collider + layer + static or
  kinematic Rigidbody + trigger, in one call).
- Unity batch compile: exit code 0, no compiler errors. No scene uses the helper yet.

## 1. Build helper (one place makes both)

Add `Assets/Scripts/World/WorldBuild.cs` with helpers used by every scene builder:

```csharp
public static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, float yaw,
    Material mat, Layers layer, bool isStatic = true, bool isTrigger = false)
```

The helper creates the mesh renderer, adds a `BoxCollider` with the same size, sets the layer,
sets `isStatic` and `isTrigger`, and returns the GameObject. All builders (town, depot, lab,
mechs) call this helper. If code needs to move a block later (door, gate, parked mech, lift),
it passes `isStatic: false` and gets a `Rigidbody` with `isKinematic = true`.

For round or odd shapes add `Cyl(...)` (CapsuleCollider or box fit) and `Mesh(...)`
(only for static, non-moving shapes; see section 5).

## 2. Layers and what hits what

Create these layers in `ProjectSettings/TagManager.asset` (index numbers are free, assign once):

| Layer | Holds | Collider |
|---|---|---|
| `Ground` | ground, floors, stairs, mech pad | BoxCollider (or MeshCollider for slopes) |
| `Wall` | building walls, fences, solid landmarks, closed gates | BoxCollider, static |
| `Cover` | crates, tanks, pipes, low walls | BoxCollider, static (small crates: kinematic Rigidbody) |
| `Door` | moving doors, lifts, drawbridges | BoxCollider on the moving part |
| `Character` | player, guards, NPCs, humanoids | CapsuleCollider + CharacterController or NavMeshAgent |
| `Mech` | mechs, vehicles, big robots | 3–6 BoxColliders per mech (section 4) |
| `Interact` | loot, exits, shops, dials, vats, use spots | Trigger only, no physics push |
| `Breach` | gate volumes, layer doors, hazards | Trigger only |
| `Debris` | loose loot, casings | small BoxCollider, no gameplay effect |

Collision matrix:

- `Character` ↔ `Ground`, `Wall`, `Cover`, `Door`, `Mech` — yes. `Character` ↔ `Character` — yes for the player vs guards block (or off if NavMesh handles it). `Interact` and `Breach` are overlap-only.
- `Mech` ↔ `Ground`, `Wall`, `Door`, `Cover` (heavy cover only) — yes. Mechs do not walk on `Cover` crates.
- Shots (raycast or SphereCast): hit `Ground`, `Wall`, `Cover`, `Door`, `Character`, `Mech`. Skip `Interact`, `Breach`, `Debris`.
- Noise circles, action prompts, shop reach: use `Physics.OverlapSphere` on `Interact` / `Breach` only. No collider for noise itself.

## 3. Collider by object type

| Object | Collider | Layer | Notes |
|---|---|---|---|
| Ground | one flat BoxCollider per ground block (or MeshCollider for ramps) | Ground | 120 × 120 m depot ground = one box |
| Data walls (`RAID_WALLS`) | one BoxCollider per wall rectangle | Wall | use `x1,z1,x2,z2,h`; thickness 0.4 / 0.8 m as drawn today |
| Gates | two pillar boxes + top bar while closed; disable the collider when open | Wall | gate state lives in rules; toggle `collider.enabled` |
| Cover (`RAID_COVER`) | one BoxCollider per cover record, rotated by `rot` | Cover | broken wall, crates, tank, pipe = boxes |
| Vents | BoxCollider for the walls; vent itself = Breach trigger | Breach | man-sized check by capsule |
| Loot | SphereCollider radius 0.6, `isTrigger` | Interact | pickup uses overlap, not physics |
| Exits | BoxCollider trigger, size as drawn (6×3.2 or 2.2×3.2) | Interact | heavy exit also checks mech size in rules |
| Shop / dial / vat / use spot | SphereCollider or box trigger | Interact | one per data spot |
| Breach gates (B01…B12) | BoxCollider trigger | Breach | timed/keyed state in rules |
| Player (foot) | CapsuleCollider r 0.4, h 1.8 + CharacterController (or Rigidbody) | Character | keep radius in data (`radius`) |
| Player (mech) | 3–4 BoxColliders on the mech root | Mech | one trigger box for boarding |
| Guards / humanoids | CapsuleCollider r 0.4, h 1.8 (or BoxCollider like Emerald demo) + NavMeshAgent + Emerald AI | Character | Emerald adds its own AI/health; keep one body collider |
| Mechs (all classes) | compound: torso, hips, left leg, right leg, optional arms/weapons | Mech | 3–6 boxes per mech, not one hull mesh |
| Buildings (town, Hinge) | BoxCollider per wall and floor block; landmarks = compound boxes | Wall / Ground | door openings = gap in boxes, not a cut mesh |
| Landmark meshes (lighthouse, tower) | compound boxes (4–10 per landmark) | Wall | MeshCollider only if boxes look wrong |
| Props (bench, lamp, sign) | one BoxCollider, or none if small and non-blocking | Cover / none | small clutter gets no collider |
| Projectiles / tracers | no collider | — | ray/sphere cast only |
| Pickups that fly (loot blast) | small BoxCollider | Debris | no rule effect |

## 4. Mechs and humanoids

- Humanoid mechs: root has a kinematic Rigidbody; child boxes for legs, torso, arms. Add one
  `WeakSpot` box (head/cockpit) if hits must count more there.
- Humanoid characters (Emerald AI): one body collider on the root, `NavMeshAgent` on the same
  object, `EmeraldSystem` plus the required Emerald components. No collider on each bone.
  Emerald's own hit boxes (head, body) replace the single box only when needed.
- Mechs vs Moveen: Moveen moves bones, so the bones must not carry colliders. Keep colliders on
  the rigid body-part groups that Moveen drives (foot, shin, thigh groups), not on the leaf bones.
- NavMesh: bake from `Ground`, `Wall`, `Cover`, `Door` with `com.unity.ai.navigation`. Do the
  bake in the scene builder or a menu step, and repeat it after any map rebuild. Never bake
  `Interact`, `Breach`, `Debris`.

## 5. MeshCollider rules

- Only `isStatic = true` objects. Mark as non-convex so physics cost stays low.
- Use for: sloped ground, curved landmark shells where compound boxes fail, stairs if needed.
- Do not use for: doors, lifts, mechs, humanoids, anything that moves.
- Budget: aim for fewer than 50 MeshColliders per scene. Measure in the Profiler before adding more.

## 6. Best course to add colliders (do it in this order)

1. **Helper first.** Write `WorldBuild.Box/Cyl/Mesh` with layer, static, trigger and collider
   options. Every later step uses it. Check: a test cube gets a matching BoxCollider, layer and
   static flag.
2. **Layers and matrix.** Add the 9 layers from section 2 to `TagManager.asset`, and set
   `Physics.IgnoreLayerCollision` in one `WorldPhysics.Setup()` called at scene start (or set the
   matrix once in Project Settings).
3. **Depot raid.** Replace the greybox `Box(...)` calls in `DepotBootstrap.cs` with
   `WorldBuild.Box`: ground, walls, gates, cover, exits, loot become solid/trigger. Turn the
   player and guard blocks into capsule + CharacterController / NavMeshAgent. Retire the 2D
   rule collision (`RaidRules.RaidBlocked`) once Unity collision matches it; keep a self-test
   that checks a few walk points (blocked by wall, open at a doorway, picked loot in reach).
   Note: the WebGL build earlier stripped the physics module; once scripts add colliders Unity
   keeps the module. Re-check the WebGL build.
4. **Humanoid prefab + Emerald AI.** One base humanoid prefab (capsule collider, NavMeshAgent,
   Animator, Emerald AI components, animation profile). Place guards from data. Check patrol,
   investigate (noise), chase, attack. Then make the humanoid mechs use the same base prefab.
5. **Moveen.** When the user adds Moveen, attach it to the humanoid skeleton only. Colliders
   stay on the body parts, as in section 4.
6. **Town and landmarks.** Build Grayhaven (then the other two layer skins) with
   `WorldBuild.Box`. Floors, walls, shop counters, breach gates. Add the player controller and
   NavMesh there. Check: walk the 8 landmarks, enter a shop, stand in a breach gate.
7. **Hinge, lab, raid views.** Walls, doors, the Room Dial, vats, Mother's vat, the Stitched
   Colossus, the theatre. Each interactive gets an `Interact` trigger.
8. **Doors and gates.** Door = kinematic Rigidbody + BoxCollider, moves on state change. Gates
   toggle the collider with the rule state. No hidden blockers.
9. **Performance pass.** Count colliders per scene, set static flags, test walk-through and a
   fight in the Profiler. Remove colliders from small clutter. Target: under 1,500 colliders per
   scene, no per-frame allocations in raycast loops.

## 7. Checks (definition of done for colliders)

- A self-test in the editor (like `RaidSelfTest`) checks: walls block a 0.4 m capsule, doorways
  pass, cover stops a shot ray, loot and exits fire their triggers, gate collider matches gate
  open/closed state.
- WebGL build: physics module present, no `missing collider class` errors.
- No collider is set by hand in `Assets/Scenes/*.unity`; all come from the builders.
- Same data record gives the same shape and position for view and collider (visual test).
