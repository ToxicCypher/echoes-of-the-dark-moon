namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class ColorConverter : JsonConverter<Color>
    {

        public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("r");
            writer.WriteValue(value.r);
            writer.WritePropertyName("g");
            writer.WriteValue(value.g);
            writer.WritePropertyName("b");
            writer.WriteValue(value.b);
            writer.WritePropertyName("a");
            writer.WriteValue(value.a);
            writer.WriteEndObject();
        }

        public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            float r = 0f;
            float g = 0f;
            float b = 0f;
            float a = 0f;

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "r":
                            r = (float)(double)reader.Value;
                            break;
                        case "g":
                            g = (float)(double)reader.Value;
                            break;
                        case "b":
                            b = (float)(double)reader.Value;
                            break;
                        case "a":
                            a = (float)(double)reader.Value;
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new Color(r, g, b, a);
        }

    }
}
