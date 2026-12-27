// Junkyard layout data (planning/Junkyard.md 1.1-1.6, 1.9). Plain C#, no UnityEngine types.
// The section x positions and counts come from the doc. The pad sizes, node grid, colours,
// scavenger spawns, truck and spawn point are a guess (planning/32-decisions-log.md, T12 rows).

using System.Collections.Generic;
using Breachline.Rules;

namespace Breachline.Junkyard
{
    public class JunkNodeState
    {
        public int index;          // 0..47
        public int section;        // 1..6
        public JunkyardSectionType type;
        public float x;
        public float z;
        public int slots;          // 2 for common/deep nodes, 4 for a wreck node
        public bool taken;
        public NodeReward reward;  // set when salvaged
        public string partId;      // set when the reward is a part
    }

    public class ScavengerState
    {
        public int index;          // 0..7
        public int section;        // 3..6
        public float x;
        public float z;
        public int health;
        public int maxHealth;
        public bool alive;
    }

    /// <summary>Solid sightline cover placed by the scene builder (guess, sable-map-layout).</summary>
    public struct JunkyardCover
    {
        public float x;
        public float z;
        public float sizeX;
        public float height;
        public float sizeZ;

        public JunkyardCover(float x, float z, float sizeX, float height, float sizeZ)
        {
            this.x = x;
            this.z = z;
            this.sizeX = sizeX;
            this.height = height;
            this.sizeZ = sizeZ;
        }
    }

    public static class JunkyardLayout
    {
        // Ground and walls (guess).
        public const float GroundMinX = -15f;
        public const float GroundMaxX = 149f;
        public const float GroundHalfZ = 28f;
        public const float WallHeight = 2.5f;
        public const float GroundMargin = 0.6f; // player stays this far from the walls

        // Section pads: 16 m along x, 24 m along z, centred on z = 0 (guess).
        public const float PadHalfX = 8f;
        public const float PadHalfZ = 12f;
        public const float PadHeight = 0.04f;

        // 8 junk nodes per section: 4 columns along x, 2 rows along z (guess).
        public static readonly float[] NodeOffsetX = { -6f, -2f, 2f, 6f };
        public static readonly float[] NodeOffsetZ = { -5f, 5f };
        public const float NodeSize = 1.2f;  // junk crate cube, mesh and collider from WorldBuild.Box

        // Exit truck and player spawn (guess).
        public const float TruckX = -5f;
        public const float TruckZ = 0f;
        public const float TruckSizeX = 3f;
        public const float TruckSizeY = 2.6f;
        public const float TruckSizeZ = 5f;
        public const float TruckReach = 4f;
        public const float NodeReach = 2.5f;
        public const float SpawnX = 0f;
        public const float SpawnZ = 0f;

        // Sightline cover (guess): one wall in each gap between pads, open on alternate sides, and
        // one low block near the edge of each pad. Keeps the centre lane broken every 25 m or less,
        // leaves a passage of at least 8 m beside each wall, and keeps 2 m clear at every node.
        public const float CoverBarrierHalfLength = 12.5f; // 25 m span across the 24 m pad depth
        public const float CoverBarrierCenterOffset = 0.5f; // shifts the span to leave one side open
        public const float CoverBarrierThickness = 1.2f;
        public const float CoverBarrierHeight = 2.4f;
        public const float PadCoverSizeX = 4f;
        public const float PadCoverHeight = 1.3f;
        public const float PadCoverSizeZ = 1f;
        public const float PadCoverZ = 9.5f;

        // Player and scavenger model sizes (guess).
        public const float PlayerRadius = 0.4f;
        public const float PlayerHeight = 1.8f;
        public const float ScavengerRadius = 0.35f;
        public const float ScavengerHeight = 1.6f;
        public const float ScavengerStopRange = 1.5f;  // guess: a scavenger stops walking at 1.5 m
        public const float ScavengerAggroRange = 20f;   // guess: it walks toward the player within 20 m
        public const float ScavengerSpawnOffset = 4f;   // guess: spawn at x +- 4, z +- 4

        // Crusher box: doc says 8 x 6 x 8, hovers at y = 10 (guess: low point 3.5 m at the slam).
        public const float CrusherSize = 8f;
        public const float CrusherHeight = 6f;
        public const float CrusherHoverY = 10f;
        public const float CrusherLowY = 3.5f;

        // Section colours (guess): Common grey-brown, Deep blue, Wreck amber.
        public static readonly float[] ColorCommon = { 0.45f, 0.42f, 0.36f };
        public static readonly float[] ColorDeep = { 0.20f, 0.45f, 0.65f };
        public static readonly float[] ColorWreck = { 0.85f, 0.55f, 0.15f };

        /// <summary>Section number is 1..6.</summary>
        public static float SectionCenter(int section)
        {
            return (float)JunkyardRules.SectionX[section - 1];
        }

        public static bool OnPad(int section, float x, float z)
        {
            if (section < 1 || section > JunkyardRules.SectionCount) return false;
            float cx = SectionCenter(section);
            return x >= cx - PadHalfX && x <= cx + PadHalfX && z >= -PadHalfZ && z <= PadHalfZ;
        }

        /// <summary>Section 1..6 when the point is on a section pad, else 0.</summary>
        public static int SectionOf(float x, float z)
        {
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
                if (OnPad(s, x, z)) return s;
            return 0;
        }

        public static float[] SectionColor(JunkyardSectionType type)
        {
            switch (type)
            {
                case JunkyardSectionType.Common: return ColorCommon;
                case JunkyardSectionType.Deep: return ColorDeep;
                default: return ColorWreck;
            }
        }

        /// <summary>48 junk nodes: 8 per section, common 1-3, deep 4-5, wreck 6.</summary>
        public static JunkNodeState[] BuildNodes()
        {
            var nodes = new JunkNodeState[JunkyardRules.TotalNodes];
            int n = 0;
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                JunkyardSectionType type = JunkyardRules.SectionType(s);
                int slots = JunkyardRules.SalvageSlotsFor(type);
                float cx = SectionCenter(s);
                for (int row = 0; row < NodeOffsetZ.Length; row++)
                {
                    for (int col = 0; col < NodeOffsetX.Length; col++)
                    {
                        nodes[n] = new JunkNodeState
                        {
                            index = n,
                            section = s,
                            type = type,
                            x = cx + NodeOffsetX[col],
                            z = NodeOffsetZ[row],
                            slots = slots,
                        };
                        n++;
                    }
                }
            }
            return nodes;
        }

        /// <summary>8 scavengers: 2 per section in sections 3 to 6. Doc stats: 60 HP, 3 m/s, 10 dmg/s at 2 m.</summary>
        public static ScavengerState[] BuildScavengers()
        {
            var list = new ScavengerState[JunkyardRules.Scavengers];
            int n = 0;
            int firstSection = JunkyardRules.SectionCount - JunkyardRules.ScavengerSections + 1; // 3
            for (int section = firstSection; section <= JunkyardRules.SectionCount; section++)
            {
                float cx = SectionCenter(section);
                for (int k = 0; k < JunkyardRules.ScavengersPerSection; k++)
                {
                    float side = k == 0 ? -1f : 1f;
                    list[n] = new ScavengerState
                    {
                        index = n,
                        section = section,
                        x = cx + side * ScavengerSpawnOffset,
                        z = side * ScavengerSpawnOffset,
                        health = JunkyardRules.ScavengerHealth,
                        maxHealth = JunkyardRules.ScavengerHealth,
                        alive = true,
                    };
                    n++;
                }
            }
            return list;
        }

        /// <summary>11 cover blocks: 5 gap barrier walls between pads, 6 low blocks on pad edges.</summary>
        public static JunkyardCover[] BuildCover()
        {
            var list = new List<JunkyardCover>();
            for (int g = 0; g < JunkyardRules.SectionCount - 1; g++)
            {
                float x = SectionCenter(g + 1) + PadHalfX + 4.5f; // gap mid: 22.5, 47.5, 72.5, 97.5, 122.5
                float z = (g % 2 == 0 ? 1f : -1f) * CoverBarrierCenterOffset;
                list.Add(new JunkyardCover(x, z, CoverBarrierThickness, CoverBarrierHeight, CoverBarrierHalfLength * 2f));
            }
            for (int s = 1; s <= JunkyardRules.SectionCount; s++)
            {
                float z = (s % 2 == 1 ? -1f : 1f) * PadCoverZ;
                list.Add(new JunkyardCover(SectionCenter(s), z, PadCoverSizeX, PadCoverHeight, PadCoverSizeZ));
            }
            return list.ToArray();
        }
    }
}
