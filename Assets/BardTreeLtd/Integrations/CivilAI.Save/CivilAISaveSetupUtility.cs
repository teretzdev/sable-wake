using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.CivilAiSystem.Common.Mount;
using BardTreeLtd.CivilAiSystem.Common.Population;
using BardTreeLtd.CivilAiSystem.Common.Save;
using BardTreeLtd.CivilAiSystem.ItemSystem;
using BardTreeLtd.Integrations.Shared.Save;
using BardTreeLtd.SaveSystem;
using System;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BardTreeLtd.Integrations.CivilAI.Save
{
    public static class CivilAISaveSetupUtility
    {
        public static bool EnsureSaveSetup(Component component)
        {
            if (component == null)
                return false;

            var gameObject = component.gameObject;
            var civilAgent = GetCivilAgent(gameObject);
            var bespokeAgent = GetBespokeAgent(gameObject);
            var building = gameObject.GetComponent<BuildingService>();
            var populationRegion = gameObject.GetComponent<PopulationRegionService>();
            var item = gameObject.GetComponent<Item>();
            var seat = gameObject.GetComponent<ISeatService>();
            if (civilAgent == null && bespokeAgent == null && building == null && populationRegion == null && item == null && seat == null)
                return false;

            var changed = false;
            var persistentId = EnsureComponent<PersistentId>(gameObject, ref changed);

            EnsurePersistentIdValue(persistentId, gameObject, civilAgent, ref changed);
            EnsureComponent<TransformSaveParticipant>(gameObject, ref changed);

            if (civilAgent != null)
            {
                EnsureComponent<BlackboardSaveParticipant>(gameObject, ref changed);
                EnsureComponent<BespokeAgentSaveParticipant>(gameObject, ref changed);
                EnsureComponent<CivilAgentRuntimeSaveParticipant>(gameObject, ref changed);
                EnsureComponent<CivilAgentMountSaveParticipant>(gameObject, ref changed);
                EnsureComponent<SpawnedCivilAgent>(gameObject, ref changed);
            }
            else if (bespokeAgent != null)
            {
                EnsureComponent<BespokeAgentSaveParticipant>(gameObject, ref changed);
            }

            if (populationRegion != null)
            {
                EnsureComponent<PopulationRegionSpawnSaveParticipant>(gameObject, ref changed);
            }

            return changed;
        }

        static void EnsurePersistentIdValue(PersistentId persistentId, GameObject gameObject, IAgentService civilAgent, ref bool changed)
        {
            if (persistentId == null)
                return;

            var desiredId = TryGetSpawnOverride(gameObject);
            if (!string.IsNullOrWhiteSpace(desiredId))
            {
                if (persistentId.TrySetPersistentId(desiredId))
                {
                    gameObject.GetComponent<SpawnedCivilAgent>()?.ClearPersistentIdOverride();
                    changed = true;
                }

                return;
            }

            if (persistentId.HasValue)
                return;

            if (Application.isPlaying)
                desiredId = TryGetRuntimeAgentId(civilAgent);

#if UNITY_EDITOR
            if (string.IsNullOrWhiteSpace(desiredId) && !Application.isPlaying)
                desiredId = GUID.Generate().ToString();
#endif

            if (string.IsNullOrWhiteSpace(desiredId) && Application.isPlaying)
                desiredId = $"{gameObject.name}:{Guid.NewGuid():N}";

            if (!string.IsNullOrWhiteSpace(desiredId) && persistentId.TrySetPersistentId(desiredId))
            {
                gameObject.GetComponent<SpawnedCivilAgent>()?.ClearPersistentIdOverride();
                changed = true;
            }
        }

        static string TryGetSpawnOverride(GameObject gameObject)
        {
            var spawnedAgent = gameObject.GetComponent<SpawnedCivilAgent>();
            return string.IsNullOrWhiteSpace(spawnedAgent?.PersistentIdOverride)
                ? null
                : spawnedAgent.PersistentIdOverride.Trim();
        }

        static string TryGetRuntimeAgentId(IAgentService civilAgent)
        {
            if (civilAgent == null)
                return null;

            try
            {
                return string.IsNullOrWhiteSpace(civilAgent.GetID()) ? null : civilAgent.GetID().Trim();
            }
            catch
            {
                return null;
            }
        }

        static IAgentService GetCivilAgent(GameObject gameObject)
        {
            return gameObject.GetComponents<MonoBehaviour>().OfType<IAgentService>().FirstOrDefault();
        }

        static IBespokeAgent GetBespokeAgent(GameObject gameObject)
        {
            return gameObject.GetComponents<MonoBehaviour>().OfType<IBespokeAgent>().FirstOrDefault();
        }

        static T EnsureComponent<T>(GameObject gameObject, ref bool changed) where T : Component
        {
            var component = gameObject.GetComponent<T>();
            if (component != null)
                return component;

            changed = true;
            return gameObject.AddComponent<T>();
        }
    }
}
