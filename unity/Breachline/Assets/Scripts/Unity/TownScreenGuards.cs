// Guard visuals for the town overworld: City Police (cap), Grid Security (visor) and Town Watch (helm).
// One look per layer (R9); two units per layer, one active at night (R29).
// Positions, patrol, chase and catch come from TownLaw (Core); this file only draws them.

using System.Collections.Generic;
using Breachline.Core;
using UnityEngine;

namespace Breachline.UnityRuntime
{
    public sealed partial class TownScreen
    {
        private struct GuardLook
        {
            public Color Coat, Trim, Accent;
            public float Glow, Hover;
            public string Headgear;
        }

        private readonly List<Transform> _guardRoots = new List<Transform>();
        private readonly List<Transform[]> _guardLegs = new List<Transform[]>();
        private readonly List<Transform> _guardAlerts = new List<Transform>();
        private readonly List<Renderer> _guardRings = new List<Renderer>();
        private static readonly Color GuardSkin = Pal.Hex("#d9b28c");
        private static readonly Color GuardMetal = Pal.Hex("#8e979f");

        private static GuardLook LookFor(Zone zone)
        {
            if (zone == Zone.Scifi)
                return new GuardLook { Coat = Pal.Hex("#3a4356"), Trim = Pal.Hex("#9aa7bd"), Accent = Pal.Hex("#3fe6ff"), Glow = 2.2f, Hover = 0.3f, Headgear = "visor" };
            if (zone == Zone.Fantasy)
                return new GuardLook { Coat = Pal.Hex("#4a3a2a"), Trim = Pal.Hex("#8f2f2a"), Accent = Pal.Hex("#f0c96a"), Glow = 1.15f, Hover = 0f, Headgear = "helm" };
            return new GuardLook { Coat = Pal.Hex("#1f3559"), Trim = Pal.Hex("#cfd7e4"), Accent = Pal.Hex("#4fb3e8"), Glow = 0.55f, Hover = 0f, Headgear = "cap" };
        }

        private void ClearGuardVisuals()
        {
            _guardRoots.Clear();
            _guardLegs.Clear();
            _guardAlerts.Clear();
            _guardRings.Clear();
        }

        private void BuildGuardVisuals(Zone zone)
        {
            ClearGuardVisuals();
            var look = LookFor(zone);
            var units = TownLaw.GuardsFor(_game.Town, zone);
            for (int i = 0; i < units.Length; i++)
            {
                var root = new GameObject("Guard_" + i).transform;
                root.SetParent(_root, false);
                // Ground disc so the guard reads at night (R29 dark half).
                var ringGo = Prim.Cyl("Ring", root, new Vector3(0f, 0.03f, 0f), 0.8f, 0.04f, look.Accent, 0f, 0.35f);
                _guardRings.Add(ringGo.GetComponent<Renderer>());
                // Legs with a hip pivot so they swing while walking.
                var legs = new Transform[2];
                for (int k = 0; k < 2; k++)
                {
                    float sx = k == 0 ? -0.15f : 0.15f;
                    var leg = new GameObject("Leg" + k).transform;
                    leg.SetParent(root, false);
                    leg.localPosition = new Vector3(sx, 0.72f, 0f);
                    Prim.Cyl("LegMesh", leg, new Vector3(0f, -0.36f, 0f), 0.1f, 0.72f, look.Coat);
                    Prim.Box("Boot", leg, new Vector3(0f, -0.69f, 0.05f), new Vector3(0.19f, 0.11f, 0.3f), GuardMetal);
                    legs[k] = leg;
                }
                _guardLegs.Add(legs);
                // Torso, arms, badge.
                Prim.Cyl("Torso", root, new Vector3(0f, 1.14f, 0f), 0.3f, 0.72f, look.Coat);
                Prim.Cyl("ArmL", root, new Vector3(-0.36f, 1.12f, 0f), 0.075f, 0.62f, look.Coat);
                Prim.Cyl("ArmR", root, new Vector3(0.36f, 1.12f, 0f), 0.075f, 0.62f, look.Coat);
                Prim.Box("Badge", root, new Vector3(0.11f, 1.32f, 0.27f), new Vector3(0.16f, 0.12f, 0.05f), look.Accent, 0f, look.Glow);
                // Head and headgear.
                Prim.Cyl("Head", root, new Vector3(0f, 1.72f, 0f), 0.21f, 0.42f, GuardSkin);
                if (look.Headgear == "cap")
                {
                    Prim.Cyl("Cap", root, new Vector3(0f, 1.96f, 0f), 0.22f, 0.16f, look.Coat);
                    Prim.Box("Brim", root, new Vector3(0f, 1.86f, 0.19f), new Vector3(0.32f, 0.04f, 0.2f), look.Trim);
                }
                else if (look.Headgear == "visor")
                {
                    Prim.Box("Shell", root, new Vector3(0f, 1.76f, 0f), new Vector3(0.36f, 0.26f, 0.32f), look.Trim);
                    Prim.Box("Visor", root, new Vector3(0f, 1.78f, 0.17f), new Vector3(0.26f, 0.07f, 0.03f), look.Accent, 0f, look.Glow);
                }
                else
                {
                    Prim.Cyl("Helm", root, new Vector3(0f, 1.99f, 0f), 0.17f, 0.26f, GuardMetal);
                    Prim.Cyl("Spear", root, new Vector3(0.4f, 1.25f, 0.05f), 0.025f, 1.9f, GuardMetal);
                    Prim.Cyl("SpearTip", root, new Vector3(0.4f, 2.31f, 0.05f), 0.06f, 0.22f, look.Accent, 0f, look.Glow);
                }
                // Alert marker over the head while this unit chases you.
                var alertGo = Prim.Box("Alert", root, new Vector3(0f, 2.55f, 0f), new Vector3(0.22f, 0.3f, 0.22f), Pal.Bad, 45f, 1.5f);
                alertGo.SetActive(false);
                _guardAlerts.Add(alertGo.transform);
                _guardRoots.Add(root);
            }
        }

        private void UpdateGuardsView(TownState s)
        {
            if (_guardRoots.Count == 0) return;
            var look = LookFor(s.Zone);
            var units = TownLaw.GuardsFor(s, s.Zone);
            for (int i = 0; i < _guardRoots.Count && i < units.Length; i++)
            {
                var root = _guardRoots[i];
                if (root == null) continue;
                var u = units[i];
                if (root.gameObject.activeSelf != u.Active) root.gameObject.SetActive(u.Active);
                if (!u.Active) continue;
                float ground = (float)WorldData.GroundHeight(u.X, u.Z);
                float bob = Mathf.Abs(Mathf.Sin((float)u.WalkPhase)) * 0.04f;
                float hoverBob = look.Hover > 0f ? Mathf.Sin(_anim * 2.2f) * 0.06f : 0f;
                root.localPosition = new Vector3((float)u.X, ground + look.Hover + hoverBob + bob, (float)u.Z);
                root.localRotation = Quaternion.Euler(0f, (float)u.Facing * Mathf.Rad2Deg, 0f);
                float swing = Mathf.Sin((float)u.WalkPhase) * 0.5f * Mathf.Rad2Deg;
                if (i < _guardLegs.Count && _guardLegs[i] != null && _guardLegs[i].Length == 2)
                {
                    if (_guardLegs[i][0] != null) _guardLegs[i][0].localRotation = Quaternion.Euler(swing, 0f, 0f);
                    if (_guardLegs[i][1] != null) _guardLegs[i][1].localRotation = Quaternion.Euler(-swing, 0f, 0f);
                }
                if (i < _guardAlerts.Count && _guardAlerts[i] != null && _guardAlerts[i].gameObject.activeSelf != u.Alert)
                    _guardAlerts[i].gameObject.SetActive(u.Alert);
                if (i < _guardRings.Count && _guardRings[i] != null)
                    _guardRings[i].sharedMaterial = Prim.Mat(u.Alert ? Pal.Bad : look.Accent, 0f, 0.35f);
            }
        }
    }
}
