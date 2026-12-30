namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public interface INeedData
    {
        public float GetWeight();

        public string GetName();

        public float GetValue();

        public float GetMaxValue();

        void Tick();

        void AddValue(float value);

        void MinusValue(float value);

        void SetValue(float value);
    }
}
