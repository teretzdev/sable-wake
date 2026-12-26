// Box mech from 6 part slots (planning/Garage.md 1.5).
// Sizes come from the doc. The exact box positions and RGB values are a guess.

using System.Collections.Generic;
using Breachline.Rules;
using Breachline.World;
using UnityEngine;

namespace Breachline.Garage
{
    public class BoxPart
    {
        public PartSlot slot;
        public string name;
        public Vector3 localPosition;
        public Vector3 size;
        public PartTier tier;
        public GameObject go;
        public MeshRenderer renderer;
    }

    public class BoxMechView : MonoBehaviour
    {
        // Sizes from Garage.md 1.5.
        public static readonly Vector3 ChassisSize = new Vector3(2f, 1.5f, 1.5f);
        public static readonly Vector3 LegSize = new Vector3(0.4f, 1.5f, 0.4f);
        public static readonly Vector3 ArmSize = new Vector3(0.4f, 0.8f, 0.4f);
        public static readonly Vector3 CoreSize = new Vector3(0.6f, 0.6f, 0.6f);
        public static readonly Vector3 WeaponSize = new Vector3(0.3f, 0.3f, 1.5f);

        // Positions (guess): chassis sits on the legs, arms on the sides, core on top, weapons on the arms.
        public static readonly Vector3 ChassisPos = new Vector3(0f, 2.25f, 0f);
        public static readonly Vector3 LegLeftPos = new Vector3(-0.6f, 0.75f, 0f);
        public static readonly Vector3 LegRightPos = new Vector3(0.6f, 0.75f, 0f);
        public static readonly Vector3 ArmLeftPos = new Vector3(-1.2f, 2.25f, 0f);
        public static readonly Vector3 ArmRightPos = new Vector3(1.2f, 2.25f, 0f);
        public static readonly Vector3 CorePos = new Vector3(0f, 3.3f, 0f);
        public static readonly Vector3 WeaponLeftPos = new Vector3(-1.2f, 2.25f, 0.85f);
        public static readonly Vector3 WeaponRightPos = new Vector3(1.2f, 2.25f, 0.85f);

        public const int BoxCount = 8; // 1 chassis + 2 legs + 2 arms + 1 core + 2 weapons

        // 4 materials in tier order: Common, Uncommon, Rare, Epic. Set by the scene builder.
        public Material[] tierMaterials = new Material[4];

        readonly List<BoxPart> boxes = new List<BoxPart>();
        Material fallback;

        public List<BoxPart> Boxes => boxes;

        /// <summary>Tint by part tier: Common grey, Uncommon green, Rare blue, Epic purple.</summary>
        public static Color ColorForTier(PartTier tier)
        {
            switch (tier)
            {
                case PartTier.Uncommon: return new Color(0.20f, 0.75f, 0.25f);
                case PartTier.Rare: return new Color(0.20f, 0.45f, 0.90f);
                case PartTier.Epic: return new Color(0.60f, 0.25f, 0.85f);
                default: return new Color(0.55f, 0.55f, 0.55f);
            }
        }

        public void Build(Mech mech)
        {
            Clear();
            if (mech == null) return;
            AddSlotBoxes(mech, PartSlot.Chassis, new[] { ChassisPos }, ChassisSize);
            AddSlotBoxes(mech, PartSlot.Legs, new[] { LegLeftPos, LegRightPos }, LegSize);
            AddSlotBoxes(mech, PartSlot.Arms, new[] { ArmLeftPos, ArmRightPos }, ArmSize);
            AddSlotBoxes(mech, PartSlot.Core, new[] { CorePos }, CoreSize);
            AddSlotBoxes(mech, PartSlot.WeaponL, new[] { WeaponLeftPos }, WeaponSize);
            AddSlotBoxes(mech, PartSlot.WeaponR, new[] { WeaponRightPos }, WeaponSize);
        }

        void AddSlotBoxes(Mech mech, PartSlot slot, Vector3[] positions, Vector3 size)
        {
            PartDef part = mech.Get(slot);
            if (part == null) return;
            Material mat = MaterialFor(part.tier);
            for (int i = 0; i < positions.Length; i++)
            {
                string boxName;
                if (positions.Length == 1) boxName = slot.ToString();
                else if (slot == PartSlot.Legs) boxName = i == 0 ? "Leg L" : "Leg R";
                else boxName = i == 0 ? "Arm L" : "Arm R";

                GameObject go = WorldBuild.Part(transform, boxName, positions[i], size, mat, Layers.Mech);
                boxes.Add(new BoxPart
                {
                    slot = slot,
                    name = boxName,
                    localPosition = positions[i],
                    size = size,
                    tier = part.tier,
                    go = go,
                    renderer = go.GetComponent<MeshRenderer>(),
                });
            }
        }

        Material MaterialFor(PartTier tier)
        {
            int i = (int)tier;
            if (tierMaterials != null && i >= 0 && i < tierMaterials.Length && tierMaterials[i] != null)
                return tierMaterials[i];
            if (fallback == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                fallback = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            }
            fallback.color = ColorForTier(tier);
            return fallback;
        }

        public void Clear()
        {
            // Remove every child box, including boxes saved in the scene (the list is not serialized).
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject go = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(go);
                else DestroyImmediate(go);
            }
            boxes.Clear();
        }

        public BoxPart FindBox(PartSlot slot)
        {
            for (int i = 0; i < boxes.Count; i++)
                if (boxes[i].slot == slot) return boxes[i];
            return null;
        }
    }
}
