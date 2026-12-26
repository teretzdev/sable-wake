// Breachline game root: boots in any scene with no inspector setup, owns the camp state,
// and switches between the Camp, Hangar and Raid screens.

using Breachline.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Breachline.UnityRuntime
{
    public sealed class BreachlineGame : MonoBehaviour
    {
        public static BreachlineGame Instance;

        public Camera Cam;
        public CampState Camp;

        private enum Screen { None, Camp, Hangar, Raid }

        private Screen _screen = Screen.None;
        private CampScreen _campScreen;
        private HangarScreen _hangarScreen;
        private RaidController _raid;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("Breachline");
            DontDestroyOnLoad(go);
            var game = go.AddComponent<BreachlineGame>();
            Instance = game;
            game.Init();
        }

        private void Init()
        {
            // Turn off any other cameras and lights that came with the scene so our look is stable.
            foreach (var c in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (c != null) c.enabled = false;
            foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (l != null) l.enabled = false;

            var camGo = new GameObject("BreachlineCamera");
            camGo.transform.SetParent(transform, false);
            Cam = camGo.AddComponent<Camera>();
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = Pal.Bg;
            Cam.nearClipPlane = 0.1f;
            Cam.farClipPlane = 420f;
            Cam.fieldOfView = 60f;
            Cam.depth = 10f;
            camGo.AddComponent<AudioListener>();

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Pal.NightAmbient;
            RenderSettings.fog = true;

            MechKit.Load();
            Camp = SaveIO.LoadCamp();
            _campScreen = new CampScreen(this);
            _hangarScreen = new HangarScreen(this);
            _raid = new RaidController(this);
            ShowCamp();
        }

        public void SaveCamp()
        {
            SaveIO.SaveCamp(Camp);
        }

        public void ResetCamp()
        {
            Camp = Breachline.Core.Camp.CreateCampState();
            SaveCamp();
        }

        public void ShowCamp()
        {
            if (_screen == Screen.Raid) _raid.Exit();
            if (_screen == Screen.Hangar) _hangarScreen.Exit();
            _screen = Screen.Camp;
            _campScreen.Enter();
        }

        public void ShowHangar()
        {
            if (_screen == Screen.Camp) _campScreen.Exit();
            _screen = Screen.Hangar;
            _hangarScreen.Enter();
        }

        public void StartRaid()
        {
            Breachline.Core.Camp.CampNormalizeLoadout(Camp);
            MoveMode mode = Camp.Loadout;
            if (!Breachline.Core.Camp.CampCanStart(Camp, mode))
            {
                mode = MoveMode.Foot;
                Camp.Loadout = MoveMode.Foot;
            }
            if (_screen == Screen.Camp) _campScreen.Exit();
            else if (_screen == Screen.Hangar) _hangarScreen.Exit();
            _screen = Screen.Raid;
            var rs = RaidRules.CreateRaidState(mode, Camp.Goal);
            _raid.Enter(rs, mode);
        }

        // Called from the result screen: book the raid into the camp and go back.
        public void FinishRaid(RaidState rs)
        {
            var rep = Breachline.Core.Camp.CampCommitRaid(Camp, rs);
            Breachline.Core.Camp.CampNormalizeLoadout(Camp);
            SaveCamp();
            string report = RaidRules.RaidResultLine(rs);
            if (rep.Outcome == "escaped")
            {
                report += "\nStash added. ";
                if (rep.OldMechasGained) report += "Old mecha added to your garage. ";
                if (rep.LostMecha) report += "Your brought mecha did not come back. ";
                if (rep.GoalDone) report += "Goal done: " + rep.GoalName + ".";
            }
            else
            {
                report += "\nNo loot kept.";
                if (rep.LostMecha) report += " Your brought mecha was lost.";
            }
            _raid.Exit();
            _screen = Screen.None;
            _campScreen.SetReport(report);
            ShowCamp();
        }

        public void OnApplicationQuit()
        {
            if (Camp != null) SaveCamp();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            switch (_screen)
            {
                case Screen.Camp: _campScreen.Update(dt); break;
                case Screen.Hangar: _hangarScreen.Update(dt); break;
                case Screen.Raid: _raid.Update(dt); break;
            }
        }

        private void OnGUI()
        {
            switch (_screen)
            {
                case Screen.Camp: _campScreen.OnGUI(); break;
                case Screen.Hangar: _hangarScreen.OnGUI(); break;
                case Screen.Raid: _raid.OnGUI(); break;
            }
        }
    }
}
