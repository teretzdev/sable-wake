using BardTreeLtd.Shared.Module;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BardTreeLtd.Shared.Agent
{
    public enum BlackboardScope
    {
        Conversation,
        Agent,
    }

    public interface IBlackboardScopeRegistry
    {
        bool Register(string ownerModuleId, BlackboardScope scope);

        IReadOnlyList<BlackboardScope> GetScopes();

        bool TryGetOwner(BlackboardScope scope, out string ownerModuleId);
    }

    public sealed class BlackboardScopeRegistry : IBlackboardScopeRegistry
    {
        readonly Dictionary<BlackboardScope, string> owners = new Dictionary<BlackboardScope, string>();

        public bool Register(string ownerModuleId, BlackboardScope scope)
        {
            ownerModuleId = string.IsNullOrWhiteSpace(ownerModuleId)
                ? ModuleIdentifier.Shared
                : ModuleIdentifier.Normalize(ownerModuleId);

            if (owners.TryGetValue(scope, out var existingOwner))
                return ModuleIdentifier.AreEquivalent(existingOwner, ownerModuleId);

            owners.Add(scope, ownerModuleId);
            return true;
        }

        public IReadOnlyList<BlackboardScope> GetScopes()
        {
            return owners.Keys
                .OrderBy(scope => (int)scope)
                .ToArray();
        }

        public bool TryGetOwner(BlackboardScope scope, out string ownerModuleId)
        {
            return owners.TryGetValue(scope, out ownerModuleId);
        }
    }

    public static class BlackboardScopeCatalog
    {
        static readonly BlackboardScope[] FallbackScopes = { BlackboardScope.Agent };

        public static BlackboardScope[] GetScopes(IBlackboardScopeRegistry registry = null)
        {
            registry ??= ModuleInitializer.GetService<IBlackboardScopeRegistry>();
            var scopes = registry?.GetScopes();

            return scopes != null && scopes.Count > 0
                ? scopes.ToArray()
                : FallbackScopes;
        }

        public static string[] GetNames(BlackboardScope[] scopes = null)
        {
            scopes ??= GetScopes();
            return scopes.Select(scope => scope.ToString()).ToArray();
        }

        public static int GetIndex(BlackboardScope scope, BlackboardScope[] scopes = null)
        {
            scopes ??= GetScopes();

            for (var i = 0; i < scopes.Length; i++)
            {
                if (scopes[i] == scope)
                    return i;
            }

            return 0;
        }

        public static BlackboardScope Parse(string scopeName, BlackboardScope[] scopes = null)
        {
            scopes ??= GetScopes();

            for (var i = 0; i < scopes.Length; i++)
            {
                if (string.Equals(scopes[i].ToString(), scopeName, StringComparison.Ordinal))
                    return scopes[i];
            }

            return scopes.Length > 0 ? scopes[0] : BlackboardScope.Agent;
        }
    }
}
