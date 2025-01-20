namespace TCG.Temporal
{
    public static class TimeOfDayTranslator
    {

        public static TimeOfDay StringToTimeOfDay(string name)
        {
            switch (name)
            {
                case "Dawn":
                    return TimeOfDay.Dawn;
                case "Morning":
                    return TimeOfDay.Morning;
                case "Afternoon":
                    return TimeOfDay.Afternoon;
                case "Evening":
                    return TimeOfDay.Evening;
                case "Dusk":
                    return TimeOfDay.Dusk;
                case "Night":
                    return TimeOfDay.Night;
                default:
                    throw new System.Exception($"Time of Day '{name}' is not supported.");
            }
        }

        public static string TimeOfDayToString(TimeOfDay tod)
        {
            switch (tod)
            {
                case TimeOfDay.Dawn:
                    return "Dawn";
                case TimeOfDay.Morning:
                    return "Morning";
                case TimeOfDay.Afternoon:
                    return "Afternoon";
                case TimeOfDay.Evening:
                    return "Evening";
                case TimeOfDay.Dusk:
                    return "Dusk";
                case TimeOfDay.Night:
                    return "Night";
                default:
                    throw new System.Exception($"Time of Day '{tod.ToString()}' is not supported.");
            }
        }
    } 
}