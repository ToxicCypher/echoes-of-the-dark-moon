namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class Ray2DConverter : JsonConverter<Ray2D>
    {

        public override void WriteJson(JsonWriter writer, Ray2D value, JsonSerializer serializer)
        {
            Ray2D Ray2D = (Ray2D)value;
            writer.WriteStartObject();
            writer.WritePropertyName("origin");
            serializer.Serialize(writer, Ray2D.origin);
            writer.WritePropertyName("direction");
            serializer.Serialize(writer, Ray2D.direction);
            writer.WriteEndObject();
        }

        public override Ray2D ReadJson(JsonReader reader, Type objectType, Ray2D existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            Vector2 origin = Vector2.zero;
            Vector2 direction = Vector2.zero;

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "origin":
                            origin = serializer.Deserialize<Vector2>(reader);
                            break;
                        case "direction":
                            direction = serializer.Deserialize<Vector2>(reader);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new Ray2D(origin, direction);
        }

    }
}
