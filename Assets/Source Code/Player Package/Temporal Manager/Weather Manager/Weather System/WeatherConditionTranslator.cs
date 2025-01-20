namespace TCG.Temporal
{
    public static class WeatherConditionTranslator
    {

        public static WeatherCondition? StringToWeatherCondition(string name)
        {
            switch (name)
            {
                case "Clear":
                    return WeatherCondition.Clear;
                case "Raining":
                    return WeatherCondition.Raining;
                case "Storming":
                    return WeatherCondition.Storming;
                default:
                    throw new System.Exception($"Weather Condition '{name}' is not supported.");
            }
        }

        public static string WeatherConditionToString(WeatherCondition? condition)
        {
            switch (condition)
            {
                case WeatherCondition.Clear:
                    return "Clear";
                case WeatherCondition.Raining:
                    return "Raining";
                case WeatherCondition.Storming:
                    return "Storming";
                default:
                    throw new System.Exception($"Weather Condition '{condition.ToString()}' is not supported.");
            }
        }
    } 
}