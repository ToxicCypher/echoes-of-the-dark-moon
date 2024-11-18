namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class BoundsIntConverter : JsonConverter<BoundsInt>
    {

        public override void WriteJson(JsonWriter writer, BoundsInt value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("xMin");
            writer.WriteValue(value.xMin);
            writer.WritePropertyName("yMin");
            writer.WriteValue(value.yMin);
            writer.WritePropertyName("zMin");
            writer.WriteValue(value.zMin);
            writer.WritePropertyName("sizeX");
            writer.WriteValue(value.size.x);
            writer.WritePropertyName("sizeY");
            writer.WriteValue(value.size.y);
            writer.WritePropertyName("sizeZ");
            writer.WriteValue(value.size.z);
            writer.WriteEndObject();
        }

        public override BoundsInt ReadJson(JsonReader reader, Type objectType, BoundsInt existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            int xMin = 0;
            int yMin = 0;
            int zMin = 0;
            int sizeX = 0;
            int sizeY = 0;
            int sizeZ = 0;

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "xMin":
                            xMin = Convert.ToInt32(reader.Value);
                            break;
                        case "yMin":
                            yMin = Convert.ToInt32(reader.Value);
                            break;
                        case "zMin":
                            zMin = Convert.ToInt32(reader.Value);
                            break;
                        case "sizeX":
                            sizeX = Convert.ToInt32(reader.Value);
                            break;
                        case "sizeY":
                            sizeY = Convert.ToInt32(reader.Value);
                            break;
                        case "sizeZ":
                            sizeZ = Convert.ToInt32(reader.Value);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new BoundsInt(xMin, yMin, zMin, sizeX, sizeY, sizeZ);
        }

    }
}
