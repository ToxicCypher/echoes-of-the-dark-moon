namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;

    public class DateTimeConverter : JsonConverter<DateTime>
    {

        private string format = "yyyy-MM-ddTHH:mm:ss.fffZ";

        public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString(format));
        }

        public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                string dateString = (string)reader.Value;
                return DateTime.ParseExact(dateString, format, System.Globalization.CultureInfo.InvariantCulture);
            }
            return new DateTime();
        }
    }
}
