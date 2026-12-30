#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.Behaviour.Data.V3.Editor
{
    public class PossibleWorkItem
    {
        public PossibleWorkItem(string id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public string id;
        public string name;
    }
}
#endif
