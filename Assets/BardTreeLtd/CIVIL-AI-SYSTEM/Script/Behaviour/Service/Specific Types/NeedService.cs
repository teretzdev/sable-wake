using System.Linq;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    public class NeedService : INeedService
    {
        readonly INeedData[] data;
        int active;

        public NeedService(INeedData[] data)
        {
            this.data = data;
        }

        public INeedData GetHighest()
        {
            INeedData[] ordered = data.OrderByDescending(data => data.GetWeight()).ToArray();
            return ordered[0];
        }

        public INeedData GetActive()
        {
            return data[active];
        }

        public INeedData[] GetAll()
        {
            return data;
        }

        public void SetActive(INeedData data)
        {
            for (int i = 0; i < this.data.Length; i++)
            {
                if(data == this.data[i])
                {
                    active = i;
                    return;
                }
            }

            throw new System.Exception("Need Data is not present, cannot be set as active");
        }

        public void Update()
        {
            foreach (INeedData need in data)
            {
                need.Tick();
            }
        }
    }
}