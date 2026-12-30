namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface INeedService
    {
        INeedData GetHighest();

        INeedData GetActive();

        INeedData[] GetAll();

        void SetActive(INeedData data);

        void Update();
    }
}
