#if UNITY_EDITOR
namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities
{
    public static class Formatter
    {
       public static string ConvertNormaliseToPercentage(float number)
       {
            var numberResult = System.Math.Round(number * 100, 2);

            return $"{numberResult}%";
       }

        public static string RemoveDecimalPlace(float number)
        {
            var numberResult = System.Math.Round(number);

            return $"{numberResult}";
        }
    }
}
#endif