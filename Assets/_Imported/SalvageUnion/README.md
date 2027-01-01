# SalvageUnion

## Source

- Handoff repo: `https://github.com/teretzdev/sci-fi-frontier-and-salvage-union-handoff.git`, cloned to a temp folder outside this Unity project and removed after import. The repo tracks no `.glb` files; it holds the viewer source and handoff docs.
- Gap fill: the 51-chassis preview site `https://salvage-union-mechs-41c7cb-preview.freebuff.site/` was opened in headless Chrome. Its "Download all as .zip" export made one GLB per chassis. The 51 GLBs in this folder are those exports, all named by chassis slug (for example `aegis.glb`, `mule.glb`, `carrier.glb`).

## GDD job

The **Salvage Union frame line** (GDD section 5): 4–6 unlockable specialist chassis built from these models, plus visual bases for Prime parts, so the mech in the bay looks built from the world. They are static models with no rigs.

## Import state

51 static GLB files. All 51 pass Khronos glTF validation with 0 errors. Unity Editor import and prefab setup are not done yet.
