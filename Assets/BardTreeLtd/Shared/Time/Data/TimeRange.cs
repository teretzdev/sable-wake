namespace BardTreeLtd.CivilAiSystem.Common.Timing
{
    public class TimeRange 
    {
        float? min = null;
        float? max = null;

        float remaining;
        bool aboveMin;

        public TimeRange(float[] value)
        {
            if(value.Length == 1)
            {
                min = value[0];
                max = value[0];
                remaining = value[0];
                aboveMin = true;
                return;
            }

            if (value.Length < 2 || (value[0] > value[1]))
            {
                throw new System.Exception("Range is not acceptable, must be an array with two float values with the first smaller than the first");
            }

            if (value.Length > 0)
            {
                min = value[0];
            }

            if (value.Length == 2)
            {
                max = value[1];
                remaining = max.Value;
            }

            aboveMin = true;
        }

        public float GetRemaining()
        {
            return remaining;
        }

        public bool LengthTimeFits(float length)
        {
            float newLength = remaining - length;

            if(newLength > 0)
            {
                if(min == null)
                {
                    return true;
                }
                else
                {
                    if(newLength > min)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool MinusRemaining(float value)
        {
            remaining -= value;

            if (remaining < min)
            {
                aboveMin = false;
            }

            return remaining > 0;
        }

        public bool AboveMin()
        {
            return aboveMin;
        }

    }
}
