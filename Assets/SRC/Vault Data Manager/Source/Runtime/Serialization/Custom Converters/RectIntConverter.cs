namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class RectIntConverter : JsonConverter<RectInt>
    {

        public override void WriteJson(JsonWriter writer, RectInt value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("xMin");
            writer.WriteValue(value.xMin);
            writer.WritePropertyName("yMin");
            writer.WriteValue(value.yMin);
            writer.WritePropertyName("width");
            writer.WriteValue(value.width);
            writer.WritePropertyName("height");
            writer.WriteValue(value.height);
            writer.WriteEndObject();
        }

        public override RectInt ReadJson(JsonReader reader, Type objectType, RectInt existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            int xMin = 0;
            int yMin = 0;
            int width = 0;
            int height = 0;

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
                        case "width":
                            width = Convert.ToInt32(reader.Value);
                            break;
                        case "height":
                            height = Convert.ToInt32(reader.Value);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new RectInt(xMin, yMin, width, height);
        }

    }
}
