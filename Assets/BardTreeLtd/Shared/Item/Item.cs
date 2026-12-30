using BardTreeLtd.Shared.Utils.Base.Unity;

namespace BardTreeLtd.CivilAiSystem.ItemSystem
{
    public interface IItem : IMonoBehaviour
    {
        public int GetNameKey();

        public void SetNameKey(int key);

        public int? GetTypeKey();

        public void SetTypeKey(int? key);

        public void SetSizeKey(int key);

        public int GetSizeKey();

        public bool IsInUse();

        public void SetInUse(bool update);

        public bool IsReserved();

        public void SetReserved(bool update);

        public System.Guid GetId();

        public void UpdateRenderState(bool value);
    }
}
