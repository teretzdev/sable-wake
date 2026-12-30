namespace BardTreeLtd.Shared.Agent
{
    public interface IBlackboardService
    {
        bool Has(BlackboardScope scope, string key);

        bool Remove(BlackboardScope scope, string key);

        bool TryGetBool(BlackboardScope scope, string key, out bool value);

        bool TryGetInt(BlackboardScope scope, string key, out int value);

        bool TryGetFloat(BlackboardScope scope, string key, out float value);

        bool TryGetString(BlackboardScope scope, string key, out string value);

        void SetBool(BlackboardScope scope, string key, bool value);

        void SetInt(BlackboardScope scope, string key, int value);

        void SetFloat(BlackboardScope scope, string key, float value);

        void SetString(BlackboardScope scope, string key, string value);

        void Increment(BlackboardScope scope, string key, int amount = 1);

        void ClearScope(BlackboardScope scope);

        BlackboardValueSnapshot[] GetSnapshot(BlackboardScope scope);
    }
}
