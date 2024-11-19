namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class RayConverter : JsonConverter<Ray>
    {

        public override void WriteJson(JsonWriter writer, Ray value, JsonSerializer serializer)
        {
            Ray Ray = (Ray)value;
            writer.WriteStartObject();
            writer.WritePropertyName("origin");
            serializer.Serialize(writer, Ray.origin);
            writer.WritePropertyName("direction");
            serializer.Serialize(writer, Ray.direction);
            writer.WriteEndObject();
        }

        public override Ray ReadJson(JsonReader reader, Type objectType, Ray existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            Vector3 origin = Vector3.zero;
            Vector3 direction = Vector3.zero;

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "origin":
                            origin = serializer.Deserialize<Vector3>(reader);
                            break;
                        case "direction":
                            direction = serializer.Deserialize<Vector3>(reader);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new Ray(origin, direction);
        }

    }
}
