using BardTreeLtd.Shared.Module;

namespace BardTreeLtd.SaveSystem
{
    public interface ISaveContext
    {
        ISaveSerializer Serializer { get; }
        ISaveReferenceResolver ReferenceResolver { get; }
        IServiceRegistry Services { get; }

        T GetService<T>() where T : class;
        T Resolve<T>(string persistentId) where T : class;
    }
}
