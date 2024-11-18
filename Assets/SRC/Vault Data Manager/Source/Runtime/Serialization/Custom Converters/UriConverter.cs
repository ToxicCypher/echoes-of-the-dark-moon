namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;

    public class UriConverter : JsonConverter<Uri>
    {
        public override void WriteJson(JsonWriter writer, Uri value, JsonSerializer serializer)
        {
            writer.WriteValue(value.ToString());
        }

        public override Uri ReadJson(JsonReader reader, Type objectType, Uri existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                string uriString = (string)reader.Value;
                return new Uri(uriString);
            }
            throw new JsonSerializationException("Unexpected token for Uri.");
        }
    }
}
