namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class PlaneConverter : JsonConverter<Plane>
    {

        public override void WriteJson(JsonWriter writer, Plane value, JsonSerializer serializer)
        {
            Plane plane = (Plane)value;

            writer.WriteStartObject();
            writer.WritePropertyName("normal");
            serializer.Serialize(writer, plane.normal);
            writer.WritePropertyName("distance");
            writer.WriteValue(plane.distance);
            writer.WriteEndObject();
        }

        public override Plane ReadJson(JsonReader reader, Type objectType, Plane existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            Vector3 normal = Vector3.zero;
            float distance = 0f;

            if (reader.TokenType == JsonToken.StartObject)
            {
                while (reader.Read())
                {
                    if (reader.TokenType == JsonToken.PropertyName)
                    {
                        string propertyName = (string)reader.Value;
                        reader.Read();

                        switch (propertyName)
                        {
                            case "normal":
                                normal = serializer.Deserialize<Vector3>(reader);
                                break;
                            case "distance":
                                distance = (float)(double)reader.Value;
                                break;
                        }
                    }
                    else if (reader.TokenType == JsonToken.EndObject)
                    {
                        return new Plane(normal, distance);
                    }
                }
            }

            throw new JsonSerializationException("Unexpected token when deserializing Plane.");
        }
    }
}

