// Headless check for the Garage screen, Ironhold roster configurator and GarageModel (T11).
// Covers the Garage.md test checklist: starter state, equip, league gates 0/18/28/40, bench
// 200/250/500, repair 60 scrap or 1 kit, New Game reset, the Ironhold mech kit (374 parts),
// the 46 roster mech choices (picker, kit mesh build), the rigged Moveen "2 leg robot" with all
// 460 attack loops (item 2: timing phases, hit event, target effectors, idle, loop wrap, attack
// panel) and the uGUI screen built from code in Assets/Scenes/Garage.unity.
// Run: NODE_OPTIONS= unity run . -- -nographics \
//        -executeMethod Breachline.EditorTools.GarageSelfTest.Run -logFile Temp/garage-selftest.log
// Prints GARAGE ALL PASS and exits 0 when every check passes. Exits 1 on a failure.
// In an open editor use the menu Breachline/Run Garage Self Test (it does not exit).

using System;
using System.Collections.Generic;
using System.Text;
using Breachline.Arena;
using Breachline.Garage;
using Breachline.Rules;
using Breachline.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.EditorTools
{
    public static class GarageSelfTest
    {
        static int failed;
        static int passed;
        public static string LastSummary = "";
        public static string LastLog = "";
        static readonly StringBuilder checkLog = new StringBuilder();

        static void Check(string name, bool cond, string extra = "")
        {
            string line = (cond ? "PASS " : "FAIL ") + name + (extra.Length > 0 ? " (" + extra + ")" : "");
            checkLog.AppendLine(line);
            if (cond)
            {
                passed++;
                Debug.Log(line);
            }
            else
            {
                failed++;
                Debug.LogError(line);
            }
        }

        static bool Near(float a, float b) => Math.Abs(a - b) < 0.01f;

        static bool NearColor(Color a, Color b)
        {
            return Near(a.r, b.r) && Near(a.g, b.g) && Near(a.b, b.b);
        }

        static string Label(Button b)
        {
            Text t = b != null ? b.GetComponentInChildren<Text>() : null;
            return t != null ? t.text : "";
        }

        static string[] TierIds(PartTier tier)
        {
            Mech m = Mech.AllTier(tier);
            var ids = new string[PartRules.SlotCount];
            for (int i = 0; i < ids.Length; i++) ids[i] = PartRules.PartId(m.Get((PartSlot)i));
            return ids;
        }

        [MenuItem("Breachline/Run Garage Self Test")]
        public static void RunMenu()
        {
            RunChecks();
        }

        public static void Run()
        {
            int failedChecks = RunChecks();
            EditorApplication.Exit(failedChecks == 0 ? 0 : 1);
        }

        /// <summary>Run every Garage check and return the failure count (does not exit the editor).</summary>
        public static int RunChecks()
        {
            failed = 0;
            passed = 0;
            checkLog.Length = 0;
            try
            {
                ModelChecks();
                BenchAndBlueprintChecks();
                RepairChecks();
                TestKeyChecks();
                SceneChecks();
            }
            catch (Exception e)
            {
                failed++;
                checkLog.AppendLine("FAIL exception: " + e);
                Debug.LogError("FAIL exception: " + e);
            }
            LastLog = checkLog.ToString();
            LastSummary = failed == 0
                ? "GARAGE ALL PASS " + passed + "/" + (passed + failed)
                : failed + " GARAGE FAILED (" + passed + " pass, " + failed + " fail)";
            Debug.Log(LastSummary);
            return failed;
        }

        // ----- GarageModel: starter state, equip, league gates -----

        static void ModelChecks()
        {
            var model = new GarageModel();
            Check("model: starter rating 12, fuel 2, scrap 0, kits 0, not wrecked, full mech",
                model.Rating == 12 && model.FuelCells == 2 && model.Scrap == 0 && model.RepairKits == 0
                && !model.Wrecked && model.Mech.IsFull && model.Mech.Rating == 12);
            Check("model: starter stash is empty", model.StashEntries().Count == 0);

            List<LeagueButton> starter = model.LeagueButtons();
            Check("leagues: 4 buttons in league order",
                starter.Count == 4 && starter[0].name == "Junkyard Bouts" && starter[1].name == "Circuit"
                && starter[2].name == "Prime Circuit" && starter[3].name == "Championship");
            Check("leagues at rating 12: Circuit/Prime/Championship locked 18/28/40",
                !starter[0].locked && starter[1].locked && starter[1].minRating == 18
                && starter[2].locked && starter[2].minRating == 28 && starter[3].locked && starter[3].minRating == 40
                && starter[1].label.Contains("LOCKED") && starter[1].label.Contains("18")
                && starter[2].label.Contains("28") && starter[3].label.Contains("40"));
            Check("leagues at 0 scrap: Junkyard Bouts open by rating but disabled (need 50 scrap)",
                starter[0].enabled == false && starter[0].reason == "Need 50 scrap" && starter[0].label.Contains("1 fuel"));
            Check("leagues: overdrive button label shows 2 fuel and needs 2 fuel",
                model.LeagueButtons(true)[0].fuelCost == 2 && model.LeagueButtons(true)[0].label.Contains("2 fuel"));
            List<LeagueButton> noWagerStarter = model.LeagueButtons(false, false);
            Check("leagues without the wager gate at 0 scrap: Junkyard Bouts enabled (1 fuel), Circuit still locked",
                noWagerStarter[0].enabled && noWagerStarter[0].reason == "" && noWagerStarter[0].label == "Junkyard Bouts (1 fuel)"
                && !noWagerStarter[1].enabled);

            // Raid gate: not wrecked, 1 fuel cell, a weapon in the loadout.
            var raidModel = new GarageModel();
            Check("raid: starter can raid (Pistol C + Armor Plate C in the stash, 2 fuel)",
                raidModel.RaidBlock() == "" && raidModel.CanRaid);
            raidModel.State.wrecked = true;
            Check("raid: a wrecked mech is blocked with Mech is wrecked",
                raidModel.RaidBlock() == "Mech is wrecked" && !raidModel.CanRaid);
            raidModel.State.wrecked = false;
            raidModel.State.fuelCells = 0;
            Check("raid: 0 fuel cells blocked with Need 1 fuel cell", raidModel.RaidBlock() == "Need 1 fuel cell");
            var unarmedModel = new GarageModel();
            unarmedModel.State.stash.gear.Remove("pistol");
            unarmedModel.State.stash.loadout = "";
            Check("raid: no weapon blocked with Pick a weapon", unarmedModel.RaidBlock() == "Pick a weapon");

            model.AddScrap(500);
            starter = model.LeagueButtons();
            Check("leagues at rating 12 + 500 scrap: only Junkyard Bouts enabled",
                starter[0].enabled && !starter[1].enabled && !starter[2].enabled && !starter[3].enabled);

            model.State.equipped = TierIds(PartTier.Uncommon);
            Check("equip all Uncommon: rating 18", model.Rating == 18);
            starter = model.LeagueButtons();
            Check("leagues at rating 18: Circuit enabled, Prime and Championship locked",
                !starter[1].locked && starter[1].enabled && starter[2].locked && starter[3].locked);

            model.State.equipped = TierIds(PartTier.Rare);
            Check("equip all Rare: rating 30", model.Rating == 30);
            starter = model.LeagueButtons();
            Check("leagues at rating 30: Prime enabled (200 wager), Championship locked",
                !starter[2].locked && starter[2].enabled && starter[3].locked && !starter[3].enabled);

            model.State.equipped = TierIds(PartTier.Epic);
            Check("equip all Epic: rating 48", model.Rating == 48);
            model.AddScrap(500);
            starter = model.LeagueButtons();
            Check("leagues at rating 48: Championship enabled",
                !starter[3].locked && starter[3].enabled);

            // Entry: 1 fuel + wager, overdrive 2 fuel.
            var entry = new GarageModel();
            entry.AddScrap(50);
            string msg;
            Check("entry: Junkyard Bouts takes 1 fuel and 50 scrap",
                entry.TryEnterLeague(0, false, out msg) && msg == "Enter Junkyard Bouts"
                && entry.FuelCells == 1 && entry.Scrap == 0);

            var freeEntry = new GarageModel();
            Check("entry: no wager Junkyard Bouts works at 0 scrap and takes 1 fuel only",
                freeEntry.TryEnterLeague(0, false, out msg, false) && freeEntry.FuelCells == 1 && freeEntry.Scrap == 0);
            var freeOver = new GarageModel();
            freeOver.State.fuelCells = 1;
            Check("entry: no wager overdrive still needs 2 fuel cells",
                !freeOver.TryEnterLeague(0, true, out msg, false) && msg == "Need 2 fuel cells" && freeOver.FuelCells == 1);

            var lockedEntry = new GarageModel();
            lockedEntry.AddScrap(500);
            Check("entry: locked Circuit refused with LOCKED and 18",
                !lockedEntry.TryEnterLeague(1, false, out msg) && msg.Contains("LOCKED") && msg.Contains("18")
                && lockedEntry.FuelCells == 2 && lockedEntry.Scrap == 500);

            var over = new GarageModel();
            over.State.fuelCells = 1;
            over.AddScrap(50);
            Check("entry: overdrive needs 2 fuel cells",
                !over.TryEnterLeague(0, true, out msg) && msg == "Need 2 fuel cells"
                && over.FuelCells == 1 && over.Scrap == 50);
            over.AddFuel(1);
            Check("entry: overdrive takes 2 fuel and 50 scrap",
                over.TryEnterLeague(0, true, out msg) && msg == "Enter Junkyard Bouts"
                && over.FuelCells == 0 && over.Scrap == 0);

            var wreck = new GarageModel();
            wreck.AddScrap(500);
            wreck.State.wrecked = true;
            wreck.State.wreckedLeague = 0;
            List<LeagueButton> wreckButtons = wreck.LeagueButtons();
            Check("wrecked: league buttons disabled and show Mech is wrecked",
                !wreckButtons[0].enabled && wreckButtons[0].label.Contains("Mech is wrecked")
                && !wreck.TryEnterLeague(0, false, out msg) && msg == "Mech is wrecked");

            // Equip from stash changes rating and old part returns to stash.
            var eq = new GarageModel();
            var legs = new PartDef(PartSlot.Legs, PartTier.Uncommon);
            GarageRules.AddPart(eq.State, legs);
            Check("stash: one Uncommon legs entry labelled",
                eq.StashEntries().Count == 1 && eq.StashEntries()[0].label == "Uncommon Legs"
                && eq.StashEntries()[0].rating == 3 && eq.StashEntries()[0].partId == "legs:uncommon");
            Check("equip: Uncommon legs raises rating 12 -> 13 and starter legs go to stash",
                eq.TryEquip("legs:uncommon") && eq.Rating == 13
                && eq.Mech.Get(PartSlot.Legs).tier == PartTier.Uncommon
                && eq.StashEntries().Count == 1 && eq.StashEntries()[0].partId == "legs:common");
            Check("equip: unknown part is refused", !eq.TryEquip("legs:epic") && !eq.TryEquip("") && eq.Rating == 13);
        }

        // ----- Part bench: Uncommon 200, Rare 250, Epic 500 -----

        static void BenchAndBlueprintChecks()
        {
            var model = new GarageModel();
            Check("bench: disabled at 0 scrap with Need 200 scrap",
                !model.BenchEnabled && model.BenchMessage == "Need 200 scrap"
                && GarageModel.CraftBlockMessage(CraftBlock.NeedScrap, PartTier.Uncommon) == "Need 200 scrap");
            Check("bench: 6 slots in order, labels, Phase A weapon families",
                GarageModel.BenchSlots.Length == 6
                && GarageModel.BenchSlotLabel(PartSlot.Chassis) == "Chassis"
                && GarageModel.BenchSlotLabel(PartSlot.WeaponL) == "Weapon L - Machine Gun"
                && GarageModel.BenchSlotLabel(PartSlot.WeaponR) == "Weapon R - Scatter Cannon"
                && GarageModel.BenchFamily(PartSlot.WeaponL) == WeaponFamily.MachineGun
                && GarageModel.BenchFamily(PartSlot.WeaponR) == WeaponFamily.ScatterCannon);
            Check("bench: cannot craft at 0 scrap", !model.TryCraftUncommon(PartSlot.Chassis) && model.Scrap == 0);

            model.AddScrap(100);
            Check("bench: still disabled at 100 scrap until 200", !model.BenchEnabled && model.Scrap == 100);
            model.AddScrap(100);
            Check("bench: enabled at 200 scrap, message clears", model.BenchEnabled && model.BenchMessage == "");

            Check("bench: Uncommon craft takes 200 scrap and adds part to stash",
                model.TryCraftUncommon(PartSlot.WeaponR) && model.Scrap == 0
                && model.StashEntries().Count == 1 && model.StashEntries()[0].partId == "weaponR:scatter-cannon:uncommon");
            model.AddScrap(400);
            Check("bench: Uncommon WeaponL makes a Machine Gun",
                model.TryCraftUncommon(PartSlot.WeaponL) && model.Scrap == 200
                && model.State.stash.parts.Contains("weaponL:machine-gun:uncommon"));

            // Rare blueprint: needs unlock, then 250 scrap.
            var rare = new GarageModel();
            Check("blueprints: Rare chassis blueprint locked with Need blueprint",
                rare.CanCraftBlueprint("rare:chassis", PartSlot.Chassis) == CraftBlock.NeedBlueprint
                && GarageModel.CraftBlockMessage(CraftBlock.NeedBlueprint, PartTier.Rare) == "Need blueprint"
                && !rare.TryCraftBlueprint("rare:chassis", PartSlot.Chassis));
            BlueprintRules.Unlock(rare.State, "rare:chassis");
            Check("blueprints: Rare unlocked at 0 scrap needs 250 scrap",
                rare.CanCraftBlueprint("rare:chassis", PartSlot.Chassis) == CraftBlock.NeedScrap
                && GarageModel.CraftBlockMessage(CraftBlock.NeedScrap, PartTier.Rare) == "Need 250 scrap");
            rare.AddScrap(250);
            Check("blueprints: Rare chassis crafts for 250 scrap and the blueprint stays",
                rare.TryCraftBlueprint("rare:chassis", PartSlot.Chassis) && rare.Scrap == 0
                && rare.State.stash.parts.Contains("chassis:rare") && BlueprintRules.IsUnlocked(rare.State, "rare:chassis"));
            Check("blueprints: wrong slot is InvalidPart",
                rare.CanCraftBlueprint("rare:chassis", PartSlot.Core) == CraftBlock.InvalidPart
                && !rare.TryCraftBlueprint("rare:chassis", PartSlot.Core));

            // Epic blueprint: needs unlock, then 500 scrap.
            var epic = new GarageModel();
            BlueprintRules.Unlock(epic.State, "epic:rocket-pod");
            Check("blueprints: Epic Rocket Pod at 0 scrap needs 500 scrap",
                epic.CanCraftBlueprint("epic:rocket-pod", PartSlot.WeaponL) == CraftBlock.NeedScrap
                && GarageModel.CraftBlockMessage(CraftBlock.NeedScrap, PartTier.Epic) == "Need 500 scrap");
            Check("blueprints: weapon blueprint refuses a non-weapon slot",
                epic.CanCraftBlueprint("epic:rocket-pod", PartSlot.Arms) == CraftBlock.InvalidPart);
            epic.AddScrap(500);
            Check("blueprints: Epic Rocket Pod crafts for 500 scrap",
                epic.TryCraftBlueprint("epic:rocket-pod", PartSlot.WeaponL) && epic.Scrap == 0
                && epic.State.stash.parts.Contains("weaponL:rocket-pod:epic"));
            Check("blueprints: bad blueprint id is InvalidPart",
                epic.CanCraftBlueprint("rare:nope", PartSlot.Chassis) == CraftBlock.InvalidPart
                && epic.CanCraftBlueprint(null, PartSlot.Chassis) == CraftBlock.InvalidPart);
            Check("bench: cost table 200/250/500", GarageRules.BenchUncommonCost == 200
                && GarageRules.BenchRareCost == 250 && GarageRules.BenchEpicCost == 500);
        }

        // ----- Repair: 60 scrap or 1 kit; repair cost by league 60/120/220/350 -----

        static void RepairChecks()
        {
            var model = new GarageModel();
            Check("repair: hidden when not wrecked", !model.ShowRepair && !model.TryRepair());

            model.State.wrecked = true;
            model.State.wreckedLeague = ArenaRules.JunkyardBouts;
            Check("repair: Junkyard wreck shows Repair (60 scrap)",
                model.ShowRepair && model.RepairCost == 60 && model.RepairLabel == "Repair (60 scrap)");
            model.AddScrap(59);
            Check("repair: refused at 59 scrap, still wrecked", !model.TryRepair() && model.Wrecked && model.Scrap == 59);
            model.AddScrap(1);
            Check("repair: 60 scrap repairs and clears the wreck",
                model.TryRepair() && !model.Wrecked && model.Scrap == 0 && model.State.wreckedLeague == -1
                && !model.ShowRepair);

            var kit = new GarageModel();
            kit.State.wrecked = true;
            kit.State.wreckedLeague = ArenaRules.Circuit;
            kit.State.repairKits = 1;
            Check("repair: kit first, label Repair (1 kit), no scrap needed",
                kit.RepairCost == 120 && kit.RepairLabel == "Repair (1 kit)");
            Check("repair: kit repairs for free",
                kit.TryRepair() && !kit.Wrecked && kit.RepairKits == 0 && kit.Scrap == 0);

            var costs = new[] { 60, 120, 220, 350 };
            bool costOk = true;
            for (int i = 0; i < costs.Length; i++)
            {
                var c = new GarageModel();
                c.State.wrecked = true;
                c.State.wreckedLeague = i;
                if (c.RepairCost != costs[i] || c.RepairLabel != "Repair (" + costs[i] + " scrap)") costOk = false;
            }
            Check("repair: league costs 60/120/220/350 scrap", costOk);

            var champ = new GarageModel();
            champ.State.wrecked = true;
            champ.State.wreckedLeague = ArenaRules.Championship;
            champ.AddScrap(60);
            Check("repair: Championship wreck refused at 60 scrap (needs 350)",
                !champ.TryRepair() && champ.Wrecked && champ.Scrap == 60);
            champ.AddScrap(290);
            Check("repair: Championship wreck repaired for 350 scrap",
                champ.TryRepair() && !champ.Wrecked && champ.Scrap == 0);
        }

        // ----- Test keys F1/F2/F3 via GarageModel -----

        static void TestKeyChecks()
        {
            var model = new GarageModel();
            var expectedIds = new[]
            {
                "chassis:uncommon", "core:uncommon", "legs:uncommon", "arms:uncommon",
                "weaponL:machine-gun:uncommon", "weaponR:scatter-cannon:uncommon",
            };
            bool cycleOk = true;
            for (int i = 0; i < 6; i++)
            {
                PartDef p = model.AddTestUncommonPart();
                if (p.Id != expectedIds[i]) cycleOk = false;
            }
            Check("F1: adds one Uncommon part per press, cycling all 6 slots", cycleOk && model.State.stash.parts.Count == 6);
            Check("F1: 7th press wraps back to chassis:uncommon", model.AddTestUncommonPart().Id == "chassis:uncommon");
            Check("F1: does not equip by itself (still rating 12)", model.Rating == 12);

            model.AddScrap(100);
            model.AddScrap(100);
            Check("F2: +100 scrap per press", model.Scrap == 200);
            model.AddFuel(1);
            Check("F3: +1 fuel cell per press", model.FuelCells == 3);
            model.AddScrap(-50);
            model.AddFuel(-5);
            Check("test keys: negative amounts ignored", model.Scrap == 200 && model.FuelCells == 3);

            // New Game reset.
            model.State.wrecked = true;
            model.State.repairKits = 3;
            model.NewGame();
            Check("New Game: starter rating 12, fuel 2, scrap 0, kits 0, not wrecked, empty parts stash, Pistol C + Armor Plate C",
                model.Rating == 12 && model.FuelCells == 2 && model.Scrap == 0 && model.RepairKits == 0
                && !model.Wrecked && model.StashEntries().Count == 0 && model.Mech.IsFull
                && model.State.stash.gear.Contains("pistol") && model.State.stash.gear.Contains("armor-plate-c"));
            Check("New Game: F1 cycle restarts at Chassis",
                model.AddTestUncommonPart().Id == "chassis:uncommon");
        }

        // ----- Scene, box mech and uGUI screen -----

        static void SceneChecks()
        {
            GarageSceneBuilder.Build();
            Check("scene: Garage.unity exists on disk", System.IO.File.Exists(GarageSceneBuilder.ScenePath));

            var scene = EditorSceneManager.OpenScene(GarageSceneBuilder.ScenePath, OpenSceneMode.Single);
            Check("scene: Garage.unity opened with a root object", scene.IsValid() && scene.rootCount > 0);

            GameObject root = GameObject.Find("GarageRoot");
            Check("scene: GarageRoot has GarageUI and a MoveenAttackRig child (no BoxMechView)", root != null
                && root.GetComponent<GarageUI>() != null
                && root.GetComponentInChildren<MoveenAttackRig>() != null
                && root.GetComponentInChildren<BoxMechView>() == null);
            if (root == null) return;

            var ui = root.GetComponent<GarageUI>();
            var rig = root.GetComponentInChildren<MoveenAttackRig>();
            Check("scene: GarageUI.robotRig points at the Moveen attack rig", rig != null && ui.robotRig == rig);
            Check("scene: the Moveen Mech Rig sits at the bay plate with the 2 leg robot prefab child facing the camera",
                rig != null && Near(rig.transform.localPosition.y, 0.04f)
                && Near(rig.transform.localPosition.x, 0f) && Near(rig.transform.localPosition.z, 0f)
                && rig.robot != null && rig.robot.name == "Moveen Robot"
                && Quaternion.Angle(rig.robot.localRotation, Quaternion.Euler(0f, 180f, 0f)) < 0.01f);
            Check("scene: the robot prefab has the Moveen Armature and IK foot targets plus Standard materials on the Mech layer",
                rig != null && rig.robot != null && rig.robot.gameObject.layer == Breachline.World.Layers.Mech
                && rig.robot.GetComponentInChildren<MeshRenderer>(true) != null
                && rig.robot.GetComponentInChildren<MeshRenderer>(true).sharedMaterials.Length > 0
                && rig.robot.GetComponentInChildren<MeshRenderer>(true).sharedMaterials[0] != null
                && rig.robot.GetComponentInChildren<MeshRenderer>(true).sharedMaterials[0].shader.name == "Standard"
                && rig.robot.GetComponentInChildren<Transform>(true) != null
                && System.Array.Exists(rig.robot.GetComponentsInChildren<Transform>(true), t => t.name == "Armature")
                && System.Array.Exists(rig.robot.GetComponentsInChildren<Transform>(true), t => t.name == "IK_target")
                && System.Array.Exists(rig.robot.GetComponentsInChildren<Transform>(true), t => t.name == "IK (1)_target"));
            IronholdKit kit = IronholdKit.EnsureLoaded();

            GameObject cam = GameObject.FindGameObjectWithTag("MainCamera");
            Check("scene: camera, light and Ground floor exist",
                cam != null && cam.GetComponent<Camera>() != null && cam.GetComponent<AudioListener>() != null
                && UnityEngine.Object.FindFirstObjectByType<Light>() != null
                && GameObject.Find("Garage Floor") != null
                && GameObject.Find("Garage Floor").layer == Breachline.World.Layers.Ground
                && GameObject.Find("Garage Floor").GetComponent<BoxCollider>() != null);

            // Ironhold kit data: 374 parts, 9 groups, 46 roster mechs, 460 attack loops.
            Check("ironhold: kit has 374 parts, 9 groups, 14 samples, 8 classes, 17 roster specs, 6 runners",
                IronholdKit.Loaded && kit != null && kit.Parts.Count == 374 && kit.GroupCount == 9
                && kit.Samples.Count == 14 && kit.Classes.Count == 8 && kit.RosterSpecs.Count == 17
                && kit.RunnerSpecs.Count == 6 && kit.MatColors.Count == 12 && kit.EmissiveColors.Count == 2);
            Check("ironhold: roster has 46 mechs with 10 attacks each (460 loops) and all 46 map to a kit spec",
                kit.Roster.Count == 46 && kit.AttackCount == 460 && kit.MappedSpecCount == 46);
            Check("ironhold: all 9 part groups are present, humanoid arms and runner legs included",
                kit.Groups.Count == 9 && kit.Groups[0].Id == "legs" && kit.Groups[8].Id == "extra"
                && kit.Parts.ContainsKey("legs_scout") && kit.Parts.ContainsKey("body_vanguard")
                && kit.Parts.ContainsKey("hu_arm_01") && kit.Parts.ContainsKey("hu_weaponarm_03")
                && kit.Parts.ContainsKey("hw_gatling") && kit.Parts.ContainsKey("gl_buzzsaw_03")
                && kit.Parts.ContainsKey("legs_runner_both"));
            bool partsResolve = true;
            foreach (KitSpec s in kit.Showcase)
                for (int i = 0; i < s.PartIds.Count; i++)
                    if (!kit.Parts.ContainsKey(s.PartIds[i])) partsResolve = false;
            foreach (KitSpec s in kit.RunnerSpecs)
                for (int i = 0; i < s.PartIds.Count; i++)
                    if (!kit.Parts.ContainsKey(s.PartIds[i])) partsResolve = false;
            Check("ironhold: every part id in the 39 showcase specs and 6 runner specs exists in the kit", partsResolve);

            // Build the UI in edit mode with a fresh model (Awake does not run in edit mode).
            ui.model = new GarageModel();
            ui.BuildUi();
            ui.Refresh();

            // Roster picker: 46 Ironhold roster mechs, first one shown on load.
            Check("roster ui: name KNUCKLEBOX, counter ROSTER 01 / 46, role, detail and design lines",
                ui.rosterNameText.text == "KNUCKLEBOX" && ui.rosterCounterText.text == "ROSTER 01 / 46"
                && ui.rosterRoleText.text == "Boxing brawler · biped · 3.4 m tall · mass 6 · speed 9 · armor 24"
                && ui.rosterDetailText.text == "AI loop brawler · 10 attacks · weapons: piston fists, reinforced forearms"
                && ui.rosterDesignText.text == "Light ring fighter with oversized hydraulic fists and a low boxer stance.");

            // Moveen attack rig: upper-body rig, roster scale, all 460 loops, phases, hits, effectors.
            Check("rig: Moveen 2 leg robot has the upper-body rig (torso pivot, 2 shoulder pads, 2 shoulders, elbows, hands)",
                rig != null && rig.RigBuilt && rig.TorsoPivot != null && rig.ShoulderL != null && rig.ShoulderR != null
                && rig.ElbowL != null && rig.ElbowR != null && rig.HandL != null && rig.HandR != null
                && rig.TorsoPivot.childCount >= 4);
            Check("roster rig: shows roster mech 1 Knucklebox with 10 attack loops at scale 0.8 * 3.4 / 3.6",
                rig != null && rig.ShownIndex == 0 && rig.ShownMechId == "knucklebox"
                && Near(rig.DisplayScale, 0.8f * 3.4f / 3.6f)
                && rig.AttackCount == 10 && rig.CurrentAttack != null && rig.CurrentAttack.Key == "piston-jab"
                && Near(rig.robot.localScale.x, rig.DisplayScale)
                && Near(rig.robot.localPosition.y, MoveenAttackRig.RobotFootLift * rig.DisplayScale));

            int attackRowsOk = 0, loopFlags = 0, missingTargets = 0, badFrames = 0;
            foreach (RosterMech rm in kit.Roster)
                foreach (RosterAttack at in rm.Attacks)
                {
                    if (!string.IsNullOrEmpty(at.Target) && !string.IsNullOrEmpty(at.AbilityCategory) && at.EventType == "CreateAbility") attackRowsOk++;
                    if (at.Loop) loopFlags++;
                    if (string.IsNullOrEmpty(at.Target)) missingTargets++;
                    if (at.Windup + at.Active + at.Recover <= 0 || at.Duration <= 0f || at.HitAt <= 0f || at.Fps != 30) badFrames++;
                }
            Check("rig data: all 460 attacks have an event target, ability category, timing frames, hit time and loop flag",
                attackRowsOk == 460 && loopFlags == 460 && missingTargets == 0 && badFrames == 0,
                "rows=" + attackRowsOk + " loops=" + loopFlags + " missing=" + missingTargets + " badFrames=" + badFrames);
            Check("rig: target mapping sends handR/handL to arms, footL/footR to legs, shoulder to body, muzzle to the right arm",
                MoveenAttackRig.EffectorFor("handR") == MoveenAttackRig.Effector.ArmR
                && MoveenAttackRig.EffectorFor("handL") == MoveenAttackRig.Effector.ArmL
                && MoveenAttackRig.EffectorFor("footR") == MoveenAttackRig.Effector.LegR
                && MoveenAttackRig.EffectorFor("footL") == MoveenAttackRig.Effector.LegL
                && MoveenAttackRig.EffectorFor("shoulder") == MoveenAttackRig.Effector.Body
                && MoveenAttackRig.EffectorFor("muzzle") == MoveenAttackRig.Effector.ArmR
                && MoveenAttackRig.EffectorFor("shield") == MoveenAttackRig.Effector.Body);

            // Piston Jab (Knucklebox 1): windup -> active (hit at 0.23 s) -> recover -> loop wrap -> stop.
            rig.ShowRoster(0);
            Quaternion armRest = rig.ShoulderR.localRotation;
            rig.PlayAttack(0);
            rig.Tick(0.05f);
            Check("rig: Piston Jab after 0.05 s is in WINDUP, hit not fired yet, right arm moved from rest",
                rig.Phase == MoveenAttackRig.AttackPhase.Windup && rig.PhaseName == "WINDUP" && rig.HitCount == 0
                && Quaternion.Angle(armRest, rig.ShoulderR.localRotation) > 0.5f);
            rig.Tick(0.16f);
            Check("rig: Piston Jab at 0.21 s is still WINDUP with 0 hits",
                rig.LoopTime < rig.HitAt && rig.Phase == MoveenAttackRig.AttackPhase.Windup && rig.HitCount == 0);
            rig.Tick(0.03f);
            Check("rig: Piston Jab at 0.24 s is ACTIVE, hit 1 fired with CreateAbility on handR (Piston Jab)",
                rig.Phase == MoveenAttackRig.AttackPhase.Active && rig.HitCount == 1 && rig.HitAt > 0f
                && rig.LastEvent.Contains("CreateAbility") && rig.LastEvent.Contains("handR") && rig.LastEvent.Contains("Piston Jab"));
            rig.Tick(0.20f);
            Check("rig: Piston Jab at 0.44 s is RECOVER and the right arm returns toward rest",
                rig.Phase == MoveenAttackRig.AttackPhase.Recover
                && Quaternion.Angle(armRest, rig.ShoulderR.localRotation) < 90f);
            rig.Tick(0.30f);
            Check("rig: Piston Jab past 0.67 s wraps and loops from WINDUP again (hit flag reset)",
                rig.IsPlaying && rig.LoopTime < 0.1f && rig.Phase == MoveenAttackRig.AttackPhase.Windup);
            rig.Tick(0.20f);
            Check("rig: second loop fires hit 2 at the same hit frame",
                rig.HitCount == 2 && rig.Phase == MoveenAttackRig.AttackPhase.Active);
            rig.StopAttack();
            Check("rig: StopAttack ends the loop, returns the arm to rest and clears the phase",
                !rig.IsPlaying && rig.Phase == MoveenAttackRig.AttackPhase.Idle
                && Quaternion.Angle(armRest, rig.ShoulderR.localRotation) < 0.01f);

            // Leg loop: Takedown Boot Stomp (footR) moves the right IK foot target while active.
            int legMech = 1, legAttack = -1;
            for (int i = 0; i < kit.Roster[legMech].Attacks.Count; i++)
                if (MoveenAttackRig.EffectorFor(kit.Roster[legMech].Attacks[i].Target) == MoveenAttackRig.Effector.LegR)
                { legAttack = i; break; }
            rig.ShowRoster(legMech);
            bool legOk = legAttack >= 0 && rig.PlayAttack(legAttack);
            Vector3 legRest = rig.IkRestR, legStart = rig.IkTargetR.localPosition;
            float legGuard = 0f;
            if (legOk)
                while (rig.Phase != MoveenAttackRig.AttackPhase.Active && legGuard < 3f) { rig.Tick(0.01f); legGuard += 0.01f; }
            Check("rig: a footR attack (Takedown loop " + (legAttack + 1) + ") kicks the right Moveen IK foot target in ACTIVE",
                legOk && rig.Phase == MoveenAttackRig.AttackPhase.Active
                && Vector3.Distance(rig.IkTargetR.localPosition, legRest) > 0.2f,
                "legMoved=" + Vector3.Distance(rig.IkTargetR.localPosition, legRest).ToString("0.00") + " m");
            rig.StopAttack();
            Check("rig: stopping the leg loop puts the right IK foot target back at rest",
                Vector3.Distance(rig.IkTargetR.localPosition, legRest) < 0.001f && Vector3.Distance(legStart, legRest) < 0.001f);
            rig.ShowRoster(0);

            // All 460 attack loops: show each roster mech, play each attack, tick to its hit, wrap once.
            int loopsPlayed = 0, hitsFired = 0, armLoops = 0, legLoops = 0, bodyLoops = 0;
            string badAttack = "";
            for (int mi = 0; mi < kit.Roster.Count; mi++)
            {
                rig.ShowRoster(mi);
                RosterMech rm = kit.Roster[mi];
                if (rig.ShownMechId != rm.Id || rig.AttackCount != rm.Attacks.Count)
                {
                    badAttack += rm.Id + ":show ";
                    continue;
                }
                for (int ai = 0; ai < rm.Attacks.Count; ai++)
                {
                    RosterAttack at = rm.Attacks[ai];
                    if (!rig.PlayAttack(ai)) { badAttack += rm.Id + "/" + ai + ":play "; continue; }
                    loopsPlayed++;
                    MoveenAttackRig.Effector ef = MoveenAttackRig.EffectorFor(at.Target);
                    if (ef == MoveenAttackRig.Effector.LegL || ef == MoveenAttackRig.Effector.LegR) legLoops++;
                    else if (ef == MoveenAttackRig.Effector.ArmL || ef == MoveenAttackRig.Effector.ArmR) armLoops++;
                    else bodyLoops++;
                    float guard = 0f;
                    while (rig.HitCount == 0 && guard < 6f) { rig.Tick(0.01f); guard += 0.01f; }
                    if (rig.HitCount < 1 || string.IsNullOrEmpty(rig.LastEvent) || !rig.LastEvent.Contains(at.Target))
                        badAttack += rm.Id + "/" + ai + ":hit ";
                    else hitsFired++;
                    rig.Tick(at.Duration);
                    if (!rig.IsPlaying) badAttack += rm.Id + "/" + ai + ":stop ";
                    rig.StopAttack();
                }
            }
            Check("rig: all 46 roster mechs select on the rig with 10 attack loops each (460 loops played)",
                loopsPlayed == 460, "loops=" + loopsPlayed + " bad=" + badAttack);
            Check("rig: every loop fires its hit event at hitAt, sets LastEvent and keeps looping",
                hitsFired == 460 && badAttack.Length == 0, "hits=" + hitsFired + " bad=" + badAttack);
            Check("rig: effectors cover arms, legs and body",
                armLoops > 0 && legLoops > 0 && bodyLoops > 0,
                "arms=" + armLoops + " legs=" + legLoops + " body=" + bodyLoops);
            rig.ShowRoster(0);

            bool allBuild = true, allParts = true;
            string badMechs = "";
            for (int i = 0; i < kit.Roster.Count; i++)
            {
                KitSpec spec = kit.SpecForRoster(i);
                bool resolved = spec != null && spec.PartIds.Count > 0;
                if (resolved)
                    for (int p = 0; p < spec.PartIds.Count; p++)
                        if (!kit.Parts.ContainsKey(spec.PartIds[p])) { resolved = false; break; }
                if (!resolved) allParts = false;
                GameObject go = spec != null ? kit.Build(spec, 0.5f, null, "RosterCheck_" + i) : null;
                MeshFilter f = go != null ? go.GetComponent<MeshFilter>() : null;
                MeshRenderer r = go != null ? go.GetComponent<MeshRenderer>() : null;
                if (go == null || f == null || f.sharedMesh == null || f.sharedMesh.vertexCount == 0
                    || r == null || r.sharedMaterials.Length != f.sharedMesh.subMeshCount)
                {
                    allBuild = false;
                    badMechs += kit.Roster[i].Id + " ";
                }
                if (go != null)
                {
                    Mesh m = f != null ? f.sharedMesh : null;
                    UnityEngine.Object.DestroyImmediate(go);
                    if (m != null) UnityEngine.Object.DestroyImmediate(m);
                }
            }
            Check("roster: all 46 roster mechs resolve to kit parts and build a mesh", allParts && allBuild, badMechs);

            ui.rosterNextButton.onClick.Invoke();
            Check("roster next: index 2 TAKEDOWN, counter 02 / 46, the rig shows Takedown with its 10 loops",
                ui.RosterIndex == 1 && ui.rosterNameText.text == "TAKEDOWN" && ui.rosterCounterText.text == "ROSTER 02 / 46"
                && rig.ShownIndex == 1 && rig.ShownMechId == "takedown" && rig.AttackCount == 10
                && rig.AttackIndex == 0 && ui.AttackIndex == 0 && !rig.IsPlaying);
            ui.rosterPrevButton.onClick.Invoke();
            ui.rosterPrevButton.onClick.Invoke();
            Check("roster prev: wraps from the first mech to the last (46 / 46 BLINKSTEP, 10 loops on the rig)",
                ui.RosterIndex == 45 && ui.rosterNameText.text == "BLINKSTEP" && ui.rosterCounterText.text == "ROSTER 46 / 46"
                && rig.ShownIndex == 45 && rig.ShownMechId == "blinkstep" && rig.AttackCount == 10);
            ui.SelectRoster(4);
            Check("roster select: index 5 PEACOCK with its role and weapons; rig shows peacock",
                ui.RosterIndex == 4 && ui.rosterNameText.text == "PEACOCK"
                && ui.rosterRoleText.text.StartsWith("Showman duelist") && ui.rosterDetailText.text.Contains("parade sabre")
                && rig.ShownMechId == "peacock" && kit.SpecForRoster(4).Name == "specter");
            ui.SelectRoster(-1);
            Check("roster select: negative index wraps to the last mech",
                ui.RosterIndex == 45 && ui.rosterNameText.text == "BLINKSTEP" && rig.ShownMechId == "blinkstep");
            ui.SelectRoster(0);
            Check("roster: keyboard menu lists the roster Prev and Next buttons and the attack Prev / Next / Play buttons",
                Array.IndexOf(ui.menu.buttons, ui.rosterPrevButton) >= 0 && Array.IndexOf(ui.menu.buttons, ui.rosterNextButton) >= 0
                && Array.IndexOf(ui.menu.buttons, ui.attackPrevButton) >= 0 && Array.IndexOf(ui.menu.buttons, ui.attackNextButton) >= 0
                && Array.IndexOf(ui.menu.buttons, ui.attackPlayButton) >= 0);

            // Attack panel: 10 attack loops of the shown mech, play / stop drives the robot rig.
            Check("attack ui: Knucklebox PISTON JAB, ATTACK 01 / 10, info line with target, ability and frames, PLAY LOOP",
                ui.attackNameText.text == "PISTON JAB" && ui.attackCounterText.text == "ATTACK 01 / 10"
                && ui.attackInfoText.text.Contains("handR") && ui.attackInfoText.text.Contains("Melee Damage")
                && ui.attackInfoText.text.Contains("windup 7") && ui.attackInfoText.text.Contains("active 4")
                && ui.attackInfoText.text.Contains("recover 9") && Label(ui.attackPlayButton) == "PLAY LOOP"
                && ui.attackPlayButton.interactable);
            ui.attackNextButton.onClick.Invoke();
            Check("attack ui: Next picks CROSS COUNTER 02 / 10 on the rig (not playing)",
                ui.AttackIndex == 1 && ui.attackNameText.text == "CROSS COUNTER" && ui.attackCounterText.text == "ATTACK 02 / 10"
                && rig.AttackIndex == 1 && rig.CurrentAttack.Key == "cross-counter" && !rig.IsPlaying);
            ui.attackPrevButton.onClick.Invoke();
            ui.attackPrevButton.onClick.Invoke();
            Check("attack ui: Prev wraps to ATTACK 10 / 10 (PISTON BARRAGE)",
                ui.AttackIndex == 9 && ui.attackCounterText.text == "ATTACK 10 / 10"
                && rig.AttackIndex == 9 && rig.CurrentAttack.Key == kit.Roster[0].Attacks[9].Key);
            ui.attackPlayButton.onClick.Invoke();
            Check("attack ui: PLAY LOOP starts the loop on the rig and the button reads STOP",
                rig.IsPlaying && Label(ui.attackPlayButton) == "STOP" && rig.CurrentAttack.Key == kit.Roster[0].Attacks[9].Key);
            rig.Tick(0.01f);
            ui.RefreshAttack();
            Check("attack ui: while playing the info line shows the phase and hit count",
                ui.attackInfoText.text.StartsWith("WINDUP") && ui.attackInfoText.text.Contains("HIT 0"));
            Check("attack ui: RefreshAttack keeps the running loop and the roster choice",
                rig.IsPlaying && ui.RosterIndex == 0 && rig.ShownIndex == 0 && ui.AttackIndex == 9);
            ui.attackNextButton.onClick.Invoke();
            Check("attack ui: Next while playing switches to attack 01 and keeps playing",
                rig.IsPlaying && rig.AttackIndex == 0 && ui.AttackIndex == 0
                && ui.attackNameText.text == "PISTON JAB" && Label(ui.attackPlayButton) == "STOP");
            ui.attackPlayButton.onClick.Invoke();
            Check("attack ui: STOP ends the loop and the button reads PLAY LOOP",
                !rig.IsPlaying && rig.Phase == MoveenAttackRig.AttackPhase.Idle && Label(ui.attackPlayButton) == "PLAY LOOP");
            ui.attackPlayButton.onClick.Invoke();
            ui.rosterNextButton.onClick.Invoke();
            Check("roster next while playing stops the loop and resets the attack panel to 01 / 10 for Takedown",
                !rig.IsPlaying && rig.ShownMechId == "takedown" && rig.AttackIndex == 0 && ui.AttackIndex == 0
                && ui.attackCounterText.text == "ATTACK 01 / 10"
                && ui.attackNameText.text == kit.Roster[1].Attacks[0].Name.ToUpperInvariant()
                && Label(ui.attackPlayButton) == "PLAY LOOP");
            ui.SelectRoster(0);
            ui.RefreshAttack();

            Check("ui: top bar shows RATING 12 / SCRAP 0 / FUEL 2 / KITS 0",
                ui.ratingText.text == "RATING 12" && ui.scrapText.text == "SCRAP 0"
                && ui.fuelText.text == "FUEL 2" && ui.kitsText.text == "KITS 0");
            Check("ui: buttons Junkyard run, 4 leagues, Part bench (200 scrap), New Game",
                Label(ui.junkyardButton) == "Junkyard run" && ui.leagueButtons.Length == 4
                && Label(ui.benchButton) == "Part bench (200 scrap)" && Label(ui.newGameButton) == "New Game");
            Check("ui: buttons Raid (1 fuel cell), Loadout and Craft (blueprints) exist",
                Label(ui.raidButton) == "Raid (1 fuel cell)" && ui.raidButton.interactable
                && Label(ui.loadoutButton) == "Loadout" && Label(ui.craftButton) == "Craft (blueprints)");
            Check("ui: league labels at starter: Junkyard Bouts (1 fuel), Circuit LOCKED (18+), Prime LOCKED (28+), Championship LOCKED (40+)",
                ui.leagueTexts[0].text == "Junkyard Bouts (1 fuel)" && ui.leagueTexts[1].text == "Circuit LOCKED (18+)"
                && ui.leagueTexts[2].text == "Prime Circuit LOCKED (28+)" && ui.leagueTexts[3].text == "Championship LOCKED (40+)");
            Check("ui: at 0 scrap Junkyard Bouts is open (it opens the League screen) and the locked gates are not interactable",
                ui.leagueButtons[0].interactable && !ui.leagueButtons[1].interactable
                && !ui.leagueButtons[2].interactable && !ui.leagueButtons[3].interactable);
            Check("ui: bench disabled at 0 scrap with message Need 200 scrap",
                !ui.benchButton.interactable && ui.benchMessageText.text == "Need 200 scrap");
            Check("ui: repair hidden, bench panel closed, stash empty text shown",
                !ui.repairButton.gameObject.activeSelf && !ui.benchPanel.activeSelf
                && ui.stashEmptyText.gameObject.activeSelf && ui.stashList.childCount == 0);

            // Junkyard run button loads the Junkyard scene.
            var loaded = new List<string>();
            Action<string> oldLoad = SableUi.LoadScene;
            SableUi.LoadScene = s => loaded.Add(s);
            try { ui.junkyardButton.onClick.Invoke(); }
            finally { SableUi.LoadScene = oldLoad; }
            Check("ui: Junkyard run button loads Junkyard", loaded.Count == 1 && loaded[0] == "Junkyard");

            // Raid button: enabled at starter (Pistol C + 2 fuel) -> loads Raid; blocked states show the reason.
            loaded.Clear();
            oldLoad = SableUi.LoadScene;
            SableUi.LoadScene = s => loaded.Add(s);
            try { ui.raidButton.onClick.Invoke(); }
            finally { SableUi.LoadScene = oldLoad; }
            Check("ui raid: Raid button loads the Raid scene", loaded.Count == 1 && loaded[0] == "Raid");
            ui.model.State.fuelCells = 0;
            ui.Refresh();
            Check("ui raid: 0 fuel disables the button and shows Need 1 fuel cell",
                !ui.raidButton.interactable && Label(ui.raidButton) == "Raid: Need 1 fuel cell");
            ui.model.State.fuelCells = 2;
            ui.model.State.stash.gear.Remove("pistol");
            ui.model.State.stash.loadout = "";
            ui.Refresh();
            Check("ui raid: no weapon disables the button and shows Pick a weapon",
                !ui.raidButton.interactable && Label(ui.raidButton) == "Raid: Pick a weapon");
            ui.model.State.stash.gear.Add("pistol");
            ui.Refresh();

            // F1 + equip Uncommon chassis -> rating 13, chassis box green.
            PartDef added = ui.AddTestUncommonPart();
            Check("ui F1: adds chassis:uncommon to the stash as one row",
                added.Id == "chassis:uncommon" && ui.stashList.childCount == 1
                && ui.stashEquipButtons.Count == 1 && !ui.stashEmptyText.gameObject.activeSelf);
            ui.stashEquipButtons[0].onClick.Invoke();
            Check("ui equip: rating 13 and stash holds the old chassis:common",
                ui.model.Rating == 13 && ui.ratingText.text == "RATING 13" && ui.stashList.childCount == 1
                && ui.model.State.stash.parts.Contains("chassis:common") && ui.messageText.text.Contains("Equipped"));
            Check("ui equip: the robot rig stays on Knucklebox and the picker keeps its choice",
                rig.ShownMechId == "knucklebox" && rig.AttackCount == 10
                && ui.RosterIndex == 0 && ui.rosterNameText.text == "KNUCKLEBOX");

            // F2 x2 -> 200 scrap -> bench enabled -> open bench -> craft Uncommon chassis.
            ui.AddTestScrap();
            ui.AddTestScrap();
            Check("ui F2: 200 scrap enables the bench and clears the message",
                ui.model.Scrap == 200 && ui.scrapText.text == "SCRAP 200"
                && ui.benchButton.interactable && ui.benchMessageText.text == "");
            ui.benchButton.onClick.Invoke();
            Check("ui bench: panel opens with 6 slot buttons",
                ui.benchPanel.activeSelf && ui.benchSlotButtons.Length == 6
                && ui.benchSlotTexts[0].text == "Chassis (200 scrap)"
                && ui.benchSlotButtons[0].interactable);
            ui.benchSlotButtons[0].onClick.Invoke();
            Check("ui bench: crafting Uncommon chassis takes 200 scrap and adds a stash row",
                ui.model.Scrap == 0 && ui.scrapText.text == "SCRAP 0"
                && ui.model.State.stash.parts.Contains("chassis:uncommon") && ui.stashList.childCount == 2
                && !ui.benchButton.interactable && !ui.benchSlotButtons[0].interactable
                && ui.messageText.text.Contains("Crafted Chassis"));

            // New Game asks for confirm first, then resets the screen and the box mech.
            ui.newGameButton.onClick.Invoke();
            Check("ui New Game: button opens the confirm dialog and keeps the Garage as it is",
                SableConfirm.IsOpen && ui.confirm != null && ui.confirm.titleText.text == GarageUI.NewGameTitle
                && ui.confirm.bodyText.text == GarageUI.NewGameBody && Label(ui.confirm.confirmButton) == "New Game"
                && Label(ui.confirm.cancelButton) == "Cancel" && ui.model.StashEntries().Count == 2 && ui.benchPanel.activeSelf);
            ui.confirm.cancelButton.onClick.Invoke();
            Check("ui New Game: Cancel closes the dialog and changes nothing",
                !SableConfirm.IsOpen && ui.model.StashEntries().Count == 2 && ui.benchPanel.activeSelf);
            ui.newGameButton.onClick.Invoke();
            ui.confirm.confirmButton.onClick.Invoke();
            Check("ui New Game: Confirm resets rating 12, 2 fuel, 0 scrap, empty stash, bench closed",
                !SableConfirm.IsOpen && ui.model.Rating == 12 && ui.ratingText.text == "RATING 12" && ui.scrapText.text == "SCRAP 0"
                && ui.fuelText.text == "FUEL 2" && ui.kitsText.text == "KITS 0"
                && ui.stashList.childCount == 0 && ui.stashEmptyText.gameObject.activeSelf
                && !ui.benchPanel.activeSelf && ui.messageText.text == "New game");
            Check("ui New Game: the robot rig is still on Knucklebox with its 10 loops",
                rig.ShownMechId == "knucklebox" && rig.AttackCount == 10 && rig.CurrentAttack != null);

            // F3 fuel cell button update.
            ui.AddTestFuel();
            ui.Refresh();
            Check("ui F3: fuel goes to 3", ui.model.FuelCells == 3 && ui.fuelText.text == "FUEL 3");

            // Loadout screen over the Garage.
            ui.loadoutButton.onClick.Invoke();
            Check("ui loadout: button opens LoadoutUI with the Garage save and default Pistol + Armor Plate C",
                ui.loadoutUi != null && ui.loadoutUi.gameObject.activeSelf && ui.loadoutUi.state == ui.model.State
                && ui.loadoutUi.model.loadout.weaponKey == "pistol" && ui.loadoutUi.model.loadout.armorKey == "armor-plate-c"
                && !ui.menu.enabled);
            ui.loadoutUi.SaveAndClose();
            Check("ui loadout: Save and close writes the loadout, closes the screen and restores the menu",
                !ui.loadoutUi.gameObject.activeSelf && ui.menu.enabled
                && !string.IsNullOrEmpty(ui.model.State.stash.loadout));

            // Craft screen over the Garage.
            ui.craftButton.onClick.Invoke();
            Check("ui craft: button opens CraftUI with no blueprint rows and a Close button",
                ui.craftUi != null && ui.craftUi.gameObject.activeSelf && ui.craftUi.state == ui.model.State
                && ui.craftUi.rows.Count == 0 && ui.craftUi.closeButton != null && !ui.menu.enabled);
            ui.model.State.stash.blueprints.Add(BlueprintRules.Id(PartTier.Rare, "legs"));
            ui.model.AddScrap(250);
            ui.craftUi.Refresh();
            Check("ui craft: one unlocked blueprint shows one craft row for the target slot",
                ui.craftUi.rows.Count == 1 && ui.craftUi.rows[0].entry.slot == PartSlot.Legs
                && ui.craftUi.rows[0].button.interactable);
            ui.craftUi.rows[0].button.onClick.Invoke();
            Check("ui craft: CRAFT takes 250 scrap, adds Rare Legs to the stash and saves",
                ui.model.Scrap == 0 && ui.model.State.stash.parts.Contains("legs:rare")
                && ui.scrapText.text == "SCRAP 0" && ui.craftUi.messageText.text.Contains("Crafted"));
            ui.craftUi.closeButton.onClick.Invoke();
            Check("ui craft: Close hides CraftUI and restores the Garage menu",
                !ui.craftUi.gameObject.activeSelf && ui.menu.enabled);
            ui.model.State.stash.parts.Clear();
            ui.model.State.stash.blueprints.Clear();
            ui.Refresh();

            // League gates on screen: 12 / 18 / 28 / 40.
            ui.model.AddScrap(1000);
            ui.Refresh();
            Check("ui leagues at 12: only Junkyard Bouts interactable",
                ui.leagueButtons[0].interactable && !ui.leagueButtons[1].interactable
                && !ui.leagueButtons[2].interactable && !ui.leagueButtons[3].interactable);
            // League button opens the League screen (fight setup); Back closes it and gives the focus back.
            ui.leagueButtons[0].onClick.Invoke();
            Check("ui league screen: league button opens LeagueUI for Junkyard Bouts and pays nothing yet",
                ui.leagueUi != null && ui.leagueUi.gameObject.activeSelf && ui.leagueUi.league == 0
                && ui.leagueUi.state == ui.model.State && !ui.menu.enabled
                && ui.model.FuelCells == 3 && ui.model.Scrap == 1000 && ui.model.Rating == 12);
            ui.leagueUi.backButton.onClick.Invoke();
            Check("ui league screen: Back closes it and the Garage menu is back",
                !ui.leagueUi.gameObject.activeSelf && ui.menu.enabled && ui.model.FuelCells == 3 && ui.model.Scrap == 1000);

            // No wager: the League screen enters with 1 fuel only, carries the choice and loads Arena.
            var arenaLoaded = new List<string>();
            Action<string> oldArenaLoad = SableUi.LoadScene;
            SableUi.LoadScene = s => arenaLoaded.Add(s);
            try
            {
                ui.leagueButtons[0].onClick.Invoke();
                ui.leagueUi.ToggleWager();
                ui.leagueUi.enterButton.onClick.Invoke();
            }
            finally { SableUi.LoadScene = oldArenaLoad; }
            Check("ui league screen: no-wager entry takes 1 fuel only and loads Arena",
                arenaLoaded.Count == 1 && arenaLoaded[0] == "Arena"
                && ui.model.FuelCells == 2 && ui.model.Scrap == 1000
                && ArenaSession.HasEntry && ArenaSession.League == 0 && !ArenaSession.WagerOn
                && ArenaSession.RivalIndex == -1 && !ArenaSession.Overdrive);
            ui.CloseOverlay();
            ArenaSession.Clear();
            Check("ui league screen: closing the screen restores the Garage menu",
                ui.menu.enabled && !ui.leagueUi.gameObject.activeSelf);
            int rustfang = -1;
            for (int i = 0; i < RivalRoster.All.Length; i++) if (RivalRoster.All[i].name == "Rustfang") rustfang = i;
            Check("ui league screen: rival name maps to the RivalRoster.All index; Random gives -1",
                rustfang >= 0 && GarageUI.RivalIndexByName("Rustfang") == rustfang && GarageUI.RivalIndexByName("") == -1
                && GarageUI.RivalIndexByName("Nobody") == -1);

            ui.model.State.equipped = TierIds(PartTier.Uncommon);
            ui.Refresh();
            Check("ui leagues at 18: Circuit opens (1 fuel), Prime and Championship still locked",
                ui.ratingText.text == "RATING 18" && ui.leagueButtons[1].interactable
                && ui.leagueTexts[1].text == "Circuit (1 fuel)"
                && !ui.leagueButtons[2].interactable && ui.leagueTexts[2].text == "Prime Circuit LOCKED (28+)"
                && !ui.leagueButtons[3].interactable);
            Check("ui refresh at rating 18: the robot rig stays on Knucklebox with its rig intact",
                rig.ShownIndex == 0 && rig.ShownMechId == "knucklebox" && rig.TorsoPivot != null && rig.AttackCount == 10);

            ui.model.State.equipped = TierIds(PartTier.Rare);
            ui.Refresh();
            Check("ui leagues at 30: Prime Circuit opens, Championship locked",
                ui.ratingText.text == "RATING 30" && ui.leagueButtons[2].interactable
                && ui.leagueTexts[2].text == "Prime Circuit (1 fuel)" && !ui.leagueButtons[3].interactable);
            Check("ui refresh at rating 30: the robot rig stays on Knucklebox with its rig intact",
                rig.ShownIndex == 0 && rig.ShownMechId == "knucklebox" && rig.TorsoPivot != null && rig.AttackCount == 10);

            ui.model.State.equipped = TierIds(PartTier.Epic);
            ui.Refresh();
            Check("ui leagues at 48: Championship opens",
                ui.ratingText.text == "RATING 48" && ui.leagueButtons[3].interactable
                && ui.leagueTexts[3].text == "Championship (1 fuel)");
            Check("ui refresh at rating 48: the robot rig stays on Knucklebox with its rig intact",
                rig.ShownIndex == 0 && rig.ShownMechId == "knucklebox" && rig.TorsoPivot != null && rig.AttackCount == 10);

            // Repair on screen: 60 scrap or 1 kit, buttons blocked while wrecked.
            ui.newGameButton.onClick.Invoke();
            ui.confirm.confirmButton.onClick.Invoke();
            ui.model.State.wrecked = true;
            ui.model.State.wreckedLeague = ArenaRules.JunkyardBouts;
            ui.model.AddScrap(60);
            ui.Refresh();
            Check("ui repair: button appears with Repair (60 scrap)",
                ui.repairButton.gameObject.activeSelf && Label(ui.repairButton) == "Repair (60 scrap)");
            Check("ui wrecked: league buttons disabled with Mech is wrecked, bench disabled at 0 spare scrap",
                !ui.leagueButtons[0].interactable && ui.leagueTexts[0].text == "Junkyard Bouts - Mech is wrecked"
                && !ui.leagueButtons[3].interactable && ui.leagueTexts[3].text == "Championship LOCKED (40+)"
                && !ui.benchButton.interactable && ui.benchMessageText.text == "Need 200 scrap");
            ui.repairButton.onClick.Invoke();
            Check("ui repair: 60 scrap repairs, button hides, scrap 0",
                !ui.model.Wrecked && ui.model.Scrap == 0 && ui.scrapText.text == "SCRAP 0"
                && !ui.repairButton.gameObject.activeSelf && ui.messageText.text == "Mech repaired");

            ui.model.State.wrecked = true;
            ui.model.State.wreckedLeague = ArenaRules.Circuit;
            ui.model.State.repairKits = 1;
            ui.Refresh();
            Check("ui repair: Repair (1 kit) label with a kit and 0 scrap",
                ui.repairButton.gameObject.activeSelf && Label(ui.repairButton) == "Repair (1 kit)"
                && ui.kitsText.text == "KITS 1");
            ui.repairButton.onClick.Invoke();
            Check("ui repair: kit used, wreck cleared, kits 0",
                !ui.model.Wrecked && ui.model.RepairKits == 0 && ui.kitsText.text == "KITS 0"
                && !ui.repairButton.gameObject.activeSelf);

            // Leave no dirty scene behind.
            if (rig != null) rig.StopAttack();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

    }
}
