#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Settings.Editor
{
    public sealed partial class CivilAISettingsDrawer
    {
        void DrawCullingSection()
        {
            EditorGUILayout.LabelField("Culling", EditorStyles.boldLabel);

            if (maxBatchSizeProperty == null)
            {
                EditorGUILayout.HelpBox("Culling settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(maxBatchSizeProperty,
                new GUIContent("Max Batch Size", "Maximum number of NPCs processed before yielding to the next frame."));

            DrawCullFromBand();
        }

        void DrawTickRatesSection()
        {
            EditorGUILayout.LabelField("Tick Rates", EditorStyles.boldLabel);

            if (groupingTickRateProperty == null || tickRateProperty == null || cullingTickRateProperty == null)
            {
                EditorGUILayout.HelpBox("Tick rate settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(groupingTickRateProperty,
                new GUIContent("Grouping Tick Rate", "How often NPCs are grouped into distance bands (seconds)."));
            if (groupingMoveThresholdProperty != null)
            {
                EditorGUILayout.PropertyField(groupingMoveThresholdProperty,
                    new GUIContent("Grouping Move Threshold", "Minimum camera movement (world units) that triggers an early regroup before the next grouping tick."));
            }
            EditorGUILayout.PropertyField(tickRateProperty,
                new GUIContent("Main Tick Rate", "How often the main NPC loop runs (seconds)."));
            EditorGUILayout.PropertyField(cullingTickRateProperty,
                new GUIContent("Culling Tick Rate", "How often culling state is updated (seconds)."));

            bool needsDisabled = needSystemEnabledProperty == null || !needSystemEnabledProperty.boolValue;
            using (new EditorGUI.DisabledScope(needsDisabled))
            {
                EditorGUILayout.PropertyField(needSystemTickRateProperty,
                    new GUIContent("Need Tick Rate", "How often the need system evaluates agents (seconds). Requires Need System to be enabled."));
            }
        }

        const float BandColWidth = 42f;
        const float RangeColWidth = 120f;
        const float DistanceColWidth = 90f;
        const float IntervalColWidth = 96f;
        const float RenderColWidth = 72f;

        void DrawNpcGroupingDistanceSection()
        {
            EditorGUILayout.LabelField("NPC Grouping Distance", EditorStyles.boldLabel);

            if (npcGroupingDistanceProperty == null || npcBandUpdateIntervalProperty == null)
            {
                EditorGUILayout.HelpBox("NPC grouping distance settings are unavailable on this asset.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox(
                "Agents are bucketed into distance bands from the camera. Each band updates every N ticks (nearer = more often); the furthest band is the cheap \"data point\" tier. Renderers are disabled from the Cull From Band (see Culling).",
                MessageType.None);

            DrawBandTable();
        }

        // A clean EditorGUILayout table: one row per band showing its distance range, upper
        // threshold, update interval, and render/cull state. Editing threshold / interval
        // writes straight to the npcGroupingDistance / npcBandUpdateInterval arrays.
        void DrawBandTable()
        {
            int thresholdCount = npcGroupingDistanceProperty.arraySize;
            int bandCount = thresholdCount + 1;

            if (npcBandUpdateIntervalProperty.arraySize != bandCount)
                npcBandUpdateIntervalProperty.arraySize = bandCount;

            int cullFromBand = npcCullFromBandProperty != null ? npcCullFromBandProperty.intValue : bandCount;

            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Band", EditorStyles.miniBoldLabel, GUILayout.Width(BandColWidth));
                EditorGUILayout.LabelField("Range", EditorStyles.miniBoldLabel, GUILayout.Width(RangeColWidth));
                EditorGUILayout.LabelField("Distance <", EditorStyles.miniBoldLabel, GUILayout.Width(DistanceColWidth));
                EditorGUILayout.LabelField("Every N ticks", EditorStyles.miniBoldLabel, GUILayout.Width(IntervalColWidth));
                EditorGUILayout.LabelField("Render", EditorStyles.miniBoldLabel, GUILayout.Width(RenderColWidth));
            }

            for (int band = 0; band < bandCount; band++)
            {
                bool isLast = band == thresholdCount;

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(band.ToString(), GUILayout.Width(BandColWidth));
                    EditorGUILayout.LabelField(BandRangeLabel(band, thresholdCount), GUILayout.Width(RangeColWidth));

                    if (isLast)
                    {
                        using (new EditorGUI.DisabledScope(true))
                            EditorGUILayout.LabelField("∞", GUILayout.Width(DistanceColWidth));
                    }
                    else
                    {
                        var threshold = npcGroupingDistanceProperty.GetArrayElementAtIndex(band);
                        threshold.floatValue = EditorGUILayout.FloatField(threshold.floatValue, GUILayout.Width(DistanceColWidth));
                    }

                    var interval = npcBandUpdateIntervalProperty.GetArrayElementAtIndex(band);
                    if (band == 0)
                    {
                        interval.intValue = 1;
                        using (new EditorGUI.DisabledScope(true))
                            EditorGUILayout.IntField(1, GUILayout.Width(IntervalColWidth));
                    }
                    else
                    {
                        int value = EditorGUILayout.IntField(Mathf.Max(1, interval.intValue), GUILayout.Width(IntervalColWidth));
                        interval.intValue = Mathf.Max(1, value);
                    }

                    bool rendered = band < cullFromBand;
                    var previousColor = GUI.color;
                    if (!rendered)
                        GUI.color = new Color(1f, 0.6f, 0.6f);
                    EditorGUILayout.LabelField(rendered ? "Rendered" : "Culled", GUILayout.Width(RenderColWidth));
                    GUI.color = previousColor;
                }
            }

            EditorGUILayout.Space(2);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Add Band", GUILayout.Width(90)))
                    AddBand();

                using (new EditorGUI.DisabledScope(thresholdCount == 0))
                {
                    if (GUILayout.Button("Remove Band", GUILayout.Width(100)))
                        RemoveBand();
                }
            }
        }

        string BandRangeLabel(int band, int thresholdCount)
        {
            if (thresholdCount == 0)
                return "all distances";

            if (band == 0)
                return $"0 – {BandThreshold(0):0.#} m";

            if (band < thresholdCount)
                return $"{BandThreshold(band - 1):0.#} – {BandThreshold(band):0.#} m";

            return $"> {BandThreshold(thresholdCount - 1):0.#} m";
        }

        float BandThreshold(int index)
        {
            return npcGroupingDistanceProperty.GetArrayElementAtIndex(index).floatValue;
        }

        void AddBand()
        {
            int n = npcGroupingDistanceProperty.arraySize;
            float newThreshold = n > 0 ? BandThreshold(n - 1) * 2f : 25f;
            npcGroupingDistanceProperty.arraySize = n + 1;
            npcGroupingDistanceProperty.GetArrayElementAtIndex(n).floatValue = newThreshold;

            // Bands = thresholds + 1. The former "infinity" band keeps its interval; the new
            // outermost band defaults to twice the previous band's interval.
            int newBandCount = n + 2;
            int previousInterval = npcBandUpdateIntervalProperty.arraySize > 0
                ? Mathf.Max(1, npcBandUpdateIntervalProperty.GetArrayElementAtIndex(npcBandUpdateIntervalProperty.arraySize - 1).intValue)
                : 1;
            npcBandUpdateIntervalProperty.arraySize = newBandCount;
            npcBandUpdateIntervalProperty.GetArrayElementAtIndex(newBandCount - 1).intValue = Mathf.Max(2, previousInterval * 2);
        }

        void RemoveBand()
        {
            int n = npcGroupingDistanceProperty.arraySize;
            if (n == 0)
                return;

            npcGroupingDistanceProperty.arraySize = n - 1;
            npcBandUpdateIntervalProperty.arraySize = n; // (n-1) thresholds + 1 band

            if (npcCullFromBandProperty != null)
                npcCullFromBandProperty.intValue = Mathf.Clamp(npcCullFromBandProperty.intValue, 1, n);
        }

        void DrawCullFromBand()
        {
            if (npcCullFromBandProperty == null)
                return;

            int bandCount = npcGroupingDistanceProperty.arraySize + 1;

            EditorGUILayout.Space();
            int value = EditorGUILayout.IntSlider(
                new GUIContent("Cull From Band", "Agents in this band and beyond have their renderers disabled. Set to the band count to disable culling."),
                Mathf.Clamp(npcCullFromBandProperty.intValue, 1, bandCount),
                1, bandCount);
            npcCullFromBandProperty.intValue = value;

            string hint = value >= bandCount
                ? "All bands render (culling disabled)."
                : $"Bands 0–{value - 1} render, bands {value}+ culled.";
            EditorGUILayout.HelpBox(hint, MessageType.None);
        }
    }
}
#endif
