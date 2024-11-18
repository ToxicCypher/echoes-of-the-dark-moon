namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;

    public class GuidConverter : JsonConverter<Guid>
    {
        public override void WriteJson(JsonWriter writer, Guid value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString());
        }

        public override Guid ReadJson(JsonReader reader, Type objectType, Guid existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                string guidString = (string)reader.Value;
                return new Guid(guidString);
            }
            throw new JsonSerializationException("Unexpected token for Guid.");
        }
    }
}
