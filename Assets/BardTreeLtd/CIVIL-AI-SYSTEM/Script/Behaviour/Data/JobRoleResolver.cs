using System;
using BardTreeLtd.CivilAiSystem.Civil.Objects;
using BardTreeLtd.CivilAiSystem.Civil.Objects.V3;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using BardTreeLtd.Shared.Module;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public enum JobRoleStatus
    {
        /// <summary>The stored id matched a node in the repository.</summary>
        Resolved,

        /// <summary>No id was stored, but the legacy index addressed a node. Id is now known.</summary>
        HealedFromIndex,

        /// <summary>An id was stored but no node carries it -- authored against another repository.</summary>
        MissingId,

        /// <summary>No id was stored and the legacy index addresses nothing.</summary>
        IndexOutOfRange,

        /// <summary>The node list could not be loaded at all.</summary>
        NoRepository
    }

    public readonly struct JobRoleResolution
    {
        /// <summary>The matched node. Null unless <see cref="Status"/> is Resolved or HealedFromIndex.</summary>
        public readonly BaseNode Node;

        /// <summary>Position of <see cref="Node"/> in the repository, or -1 when unresolved.</summary>
        public readonly int Index;

        /// <summary>The node's id, or null when unresolved.</summary>
        public readonly string Id;

        /// <summary>Display name of the node, or null when unresolved.</summary>
        public readonly string Name;

        /// <summary>How many nodes the repository holds -- used by the inspector warnings.</summary>
        public readonly int Count;

        public readonly JobRoleStatus Status;

        public JobRoleResolution(JobRoleStatus status, BaseNode node, int index, string id, string name, int count)
        {
            Status = status;
            Node = node;
            Index = index;
            Id = id;
            Name = name;
            Count = count;
        }

        public bool IsResolved => Status == JobRoleStatus.Resolved || Status == JobRoleStatus.HealedFromIndex;
    }

    public readonly struct JobRoleOption
    {
        public readonly string Id;
        public readonly string Name;
        public readonly int Index;

        public JobRoleOption(string id, string name, int index)
        {
            Id = id;
            Name = name;
            Index = index;
        }
    }

    /// <summary>
    /// Turns a stored work role reference into a behaviour node.
    ///
    /// A role used to be nothing but an index into the repository's node list. That list is
    /// reorderable and gets re-exported, so the index silently came to mean a different job.
    /// Roles now store the node's id (<see cref="BaseNode.id"/>) and keep the index only as a
    /// fallback for data authored before ids existed.
    ///
    /// Ids are matched by scanning <see cref="IBehaviourNodeRepository.GetAll"/> rather than by
    /// the dictionary: JobList.Get(string) is a *name* lookup, and Get(Guid[]) indexes the
    /// backing dictionary unguarded, so a stale id throws instead of reporting a miss.
    ///
    /// The legacy index is only meaningful because enumeration order equals serialised order --
    /// JobList.GetAll() is nodes.Values.ToArray() and DictionaryJob.OnAfterDeserialize inserts in
    /// _keys order. Which is also exactly what a re-export permutes.
    ///
    /// This type must stay free of UnityEditor: BehaviourProcessorService (runtime) and
    /// BuildingPositionWidget (editor) share one assembly and both call it.
    /// </summary>
    public static class JobRoleResolver
    {
        /// <param name="roleId">The stored node id. Empty on data authored before ids existed.</param>
        /// <param name="legacyIndex">The stored index, consulted only when <paramref name="roleId"/> is empty.</param>
        public static JobRoleResolution Resolve(IBehaviourNodeRepository nodes, string roleId, int legacyIndex)
        {
            BaseNode[] all = nodes?.GetAll();

            if (all == null)
                return new JobRoleResolution(JobRoleStatus.NoRepository, null, -1, null, null, 0);

            if (!string.IsNullOrEmpty(roleId))
            {
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null && string.Equals(all[i].id, roleId, StringComparison.Ordinal))
                        return new JobRoleResolution(JobRoleStatus.Resolved, all[i], i, all[i].id, GetName(nodes, i), all.Length);
                }

                // Deliberately no index fallback. An id that is present but unknown means the data
                // was authored against a different repository; using the index would confidently
                // assign the wrong job, which is the failure this whole change exists to remove.
                return new JobRoleResolution(JobRoleStatus.MissingId, null, -1, null, null, all.Length);
            }

            if (legacyIndex >= 0 && legacyIndex < all.Length && all[legacyIndex] != null)
            {
                return new JobRoleResolution(
                    JobRoleStatus.HealedFromIndex,
                    all[legacyIndex],
                    legacyIndex,
                    all[legacyIndex].id,
                    GetName(nodes, legacyIndex),
                    all.Length);
            }

            return new JobRoleResolution(JobRoleStatus.IndexOutOfRange, null, -1, null, null, all.Length);
        }

        /// <summary>Resolves against the work Job List, defaulting to the repository named in module settings.</summary>
        public static JobRoleResolution ResolveInWorkRepository(string roleId, int legacyIndex, string repositoryName = null)
        {
            return Resolve(LoadWorkRepository(repositoryName), roleId, legacyIndex);
        }

        public static IBehaviourNodeRepository LoadWorkRepository(string repositoryName = null)
        {
            string repository = repositoryName ?? ActiveWorkRepositoryName();

            if (string.IsNullOrEmpty(repository))
                return null;

            return Resources.Load<JobList>($"{SettingsLoader.GetBehaviourTreeLocation()}/Work/{repository}/JobList");
        }

        public static string ActiveWorkRepositoryName()
        {
            return SettingsLoader.GetModuleSettings()?.GetWorkBehaviourRepository();
        }

        /// <summary>Every job in the repository, paired with the id an authoring tool should store.</summary>
        public static JobRoleOption[] GetWorkOptions(string repositoryName = null)
        {
            return GetOptions(LoadWorkRepository(repositoryName));
        }

        public static JobRoleOption[] GetOptions(IBehaviourNodeRepository nodes)
        {
            BaseNode[] all = nodes?.GetAll();

            if (all == null)
                return null;

            var options = new JobRoleOption[all.Length];

            for (int i = 0; i < all.Length; i++)
                options[i] = new JobRoleOption(all[i]?.id, GetName(nodes, i), i);

            return options;
        }

        public static string[] GetOptionNames(JobRoleOption[] options)
        {
            if (options == null)
                return null;

            var names = new string[options.Length];

            for (int i = 0; i < options.Length; i++)
                names[i] = options[i].Name;

            return names;
        }

        static string GetName(IBehaviourNodeRepository nodes, int index)
        {
            string[] names = nodes?.GetNames();

            return names != null && index >= 0 && index < names.Length ? names[index] : null;
        }
    }
}
