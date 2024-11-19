namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class RaycastHitConverter : JsonConverter<RaycastHit>
    {

        public override void WriteJson(JsonWriter writer, RaycastHit value, JsonSerializer serializer)
        {
            writer.WriteStartObject();

            writer.WritePropertyName("point");
            serializer.Serialize(writer, value.point);

            writer.WritePropertyName("normal");
            serializer.Serialize(writer, value.normal);

            writer.WritePropertyName("distance");
            writer.WriteValue(value.distance);

            writer.WritePropertyName("colliderName");
            writer.WriteValue(value.collider != null ? value.collider.name : null);

            writer.WriteEndObject();
        }

        public override RaycastHit ReadJson(JsonReader reader, Type objectType, RaycastHit existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            RaycastHit hit = new RaycastHit();
            Vector3 point = Vector3.zero;
            Vector3 normal = Vector3.zero;
            float distance = 0f;
            string colliderName = null;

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
                            case "point":
                                point = serializer.Deserialize<Vector3>(reader);
                                break;
                            case "normal":
                                normal = serializer.Deserialize<Vector3>(reader);
                                break;
                            case "distance":
                                distance = (float)(double)reader.Value;
                                break;
                            case "colliderName":
                                colliderName = (string)reader.Value;
                                break;
                        }
                    }
                    else if (reader.TokenType == JsonToken.EndObject)
                    {
                        break;
                    }
                }
            }

            hit.point = point;
            hit.normal = normal;
            hit.distance = distance;

            return hit;
        }

    }
}
