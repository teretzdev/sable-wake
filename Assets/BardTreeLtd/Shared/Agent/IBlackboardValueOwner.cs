namespace BardTreeLtd.Shared.Agent
{
    public interface IBlackboardValueOwner
    {
        BlackboardValue[] GetBlackboardValues();

        void SetBlackboardValues(BlackboardValue[] values);

        BlackboardValueTemplate[] GetBlackboardValueTemplates();

        void SetBlackboardValueTemplates(BlackboardValueTemplate[] templates);
    }
}
