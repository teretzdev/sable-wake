namespace BardTreeLtd.CivilAiSystem.Interrupt
{
    public interface IRandomSource
    {
        float Value01();
    }

    public sealed class UnityRandomSource : IRandomSource
    {
        public static readonly UnityRandomSource Instance = new UnityRandomSource();

        public float Value01()
        {
            return UnityEngine.Random.value;
        }
    }
}
