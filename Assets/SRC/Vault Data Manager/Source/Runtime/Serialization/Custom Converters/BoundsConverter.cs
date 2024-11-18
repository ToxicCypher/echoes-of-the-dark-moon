namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class BoundsConverter : JsonConverter<Bounds>
    {

        public override void WriteJson(JsonWriter writer, Bounds value, JsonSerializer serializer)
        {
            Bounds bounds = (Bounds)value;
            writer.WriteStartObject();
            writer.WritePropertyName("center");
            serializer.Serialize(writer, bounds.center);
            writer.WritePropertyName("size");
            serializer.Serialize(writer, bounds.size);
            writer.WriteEndObject();
        }

        public override Bounds ReadJson(JsonReader reader, Type objectType, Bounds existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            Vector3 center = Vector3.zero;
            Vector3 size = Vector3.zero;

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "center":
                            center = serializer.Deserialize<Vector3>(reader);
                            break;
                        case "size":
                            size = serializer.Deserialize<Vector3>(reader);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new Bounds(center, size);
        }

    }
}
