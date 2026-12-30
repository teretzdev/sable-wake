namespace BardTreeLtd.SaveSystem
{
    public enum SaveRestorePhase
    {
        Bootstrap = 0,
        Spawn = 100,
        CoreState = 200,
        References = 300,
        PostRestore = 400,
        Resume = 500,
    }
}
