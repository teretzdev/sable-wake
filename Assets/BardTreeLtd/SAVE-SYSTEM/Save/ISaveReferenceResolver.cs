namespace BardTreeLtd.SaveSystem
{
    public interface ISaveReferenceResolver
    {
        T Resolve<T>(string persistentId) where T : class;
    }
}
