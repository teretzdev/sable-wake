namespace BardTreeLtd.CivilAiSystem.Manager.BehaviourTreeUpdater
{
    public interface IUpdateProcessor 
    {
        public string GetName();

        public string GetDescription();

        public bool Process();

        public bool CanBeApplied();
    }
}