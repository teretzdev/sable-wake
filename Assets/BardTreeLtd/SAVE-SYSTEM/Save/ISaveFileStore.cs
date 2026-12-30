namespace BardTreeLtd.SaveSystem
{
    public interface ISaveFileStore
    {
        bool Exists(string slotId);
        string Load(string slotId);
        void Save(string slotId, string contents);
        string GetPath(string slotId);
    }
}
