using BardTreeLtd.CivilAiSystem.Common.Weighting;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Behaviours
{
    [System.Serializable]
    public class NeedData : INeedData
    {
        [SerializeField] string name;
        [SerializeField] float value;
        [SerializeField] float[] range = new float[1];
        [SerializeField] Curve weighting;
        [SerializeField] float currentWeighting;

        public NeedData(string name, float value, Curve weighting, float[] range)
        {
            this.name = name;
            this.value = value;
            this.weighting = weighting;
            this.range = range;
        }

        private void UpdateCurrentWeighting()
        {
            currentWeighting = weighting.Evaluate(value, range);
        }

        public float GetWeight()
        {
            return currentWeighting;
        }

        public string GetName()
        {
            return name;
        }

        public void Tick()
        {
            if (value > range[0])
            {
                value -= Time.deltaTime * Random.Range(0.75f, 1.25f);
            }

            UpdateCurrentWeighting();
        }

        public void AddValue(float value)
        {
            if (value < 0)
                throw new System.Exception("Value must be positive");

            this.value += value;
            if(this.value > range[1])
            {
                this.value = range[1];
            }

            UpdateCurrentWeighting();
        }

        public void MinusValue(float value)
        {
            if (value < 0)
                throw new System.Exception("Value must be positive");

            this.value -= value;
            if (this.value > range[0])
            {
                this.value = range[0];
            }

            UpdateCurrentWeighting();
        }

        public void SetValue(float value)
        {
            if (value > range[0] || value < range[1])
                throw new System.Exception("Value is out of range");

            this.value = value;

            UpdateCurrentWeighting();
        }

        public float GetValue()
        {
            return value;
        }

        public float GetMaxValue()
        {
            return range[1];
        }
    }
}