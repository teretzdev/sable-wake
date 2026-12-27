// Headless save checks (T14): load/save file, starter default, bad file, missing version.
//   NODE_OPTIONS= unity run . -- -nographics -executeMethod Breachline.EditorTools.SaveSelfTest.Run

using System.IO;
using Breachline.Rules;
using Breachline.Save;
using UnityEngine;

namespace Breachline.EditorTools
{
    public static class SaveSelfTest
    {
        static int pass;
        static int fail;

        static void Check(bool ok, string name)
        {
            if (ok) pass++;
            else { fail++; Debug.LogError("[SaveSelfTest] FAIL " + name); }
        }

        public static void Run()
        {
            pass = 0;
            fail = 0;

            SaveStore.Delete();
            SaveData fresh = SaveStore.Load();
            Check(fresh != null && SaveRules.BuildMech(fresh).Rating == 12, "missing file gives starter save");
            Check(fresh.fuelCells == 2 && fresh.scrap == 0 && !fresh.wrecked, "starter fields");

            fresh.scrap = 777;
            fresh.fuelCells = 5;
            fresh.wrecked = true;
            fresh.wreckedLeague = 1;
            Check(SaveStore.Save(fresh), "save writes the file");
            Check(File.Exists(SaveStore.FullPath), "save file exists");
            SaveData again = SaveStore.Load();
            Check(again.scrap == 777 && again.fuelCells == 5 && again.wrecked && again.wreckedLeague == 1, "save round trip");

            // Bad file starts a new save.
            File.WriteAllText(SaveStore.FullPath, "not json at all");
            SaveData bad = SaveStore.Load();
            Check(bad.scrap == 0 && bad.fuelCells == 2 && !bad.wrecked, "bad file starts new save");

            // Wrong version and missing version start a new save.
            Check(SaveRules.Parse("{\"saveVersion\": 99, \"scrap\": 5}") == null, "wrong version rejected");
            Check(SaveRules.Parse("{\"scrap\": 5}") == null, "missing version rejected");
            SaveData parsed = SaveRules.Parse("{\"saveVersion\": 1, \"scrap\": 42}");
            Check(parsed != null && parsed.scrap == 42 && parsed.fuelCells == 2, "missing fields get defaults");

            SaveStore.Delete();
            Check(!File.Exists(SaveStore.FullPath), "delete removes the file");

            Debug.Log("[SaveSelfTest] " + (fail == 0 ? "SAVE ALL PASS" : "SAVE FAIL") + " pass=" + pass + " fail=" + fail);
        }
    }
}
