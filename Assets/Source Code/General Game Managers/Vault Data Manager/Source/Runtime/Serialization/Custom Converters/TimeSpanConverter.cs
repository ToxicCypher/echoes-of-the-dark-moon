namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;

    public class TimeSpanConverter : JsonConverter<TimeSpan>
    {
        public override void WriteJson(JsonWriter writer, TimeSpan value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString());
        }

        public override TimeSpan ReadJson(JsonReader reader, Type objectType, TimeSpan existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                string timeSpanString = (string)reader.Value;
                return TimeSpan.Parse(timeSpanString);
            }
            throw new JsonSerializationException("Unexpected token for TimeSpan.");
        }
    }
}
