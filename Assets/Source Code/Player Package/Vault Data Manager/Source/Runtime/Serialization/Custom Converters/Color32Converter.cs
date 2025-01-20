namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class Color32Converter : JsonConverter<Color32>
    {

        public override void WriteJson(JsonWriter writer, Color32 value, JsonSerializer serializer)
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

        public override Color32 ReadJson(JsonReader reader, Type objectType, Color32 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            byte r = 0;
            byte g = 0;
            byte b = 0;
            byte a = 0;

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "r":
                            r = Convert.ToByte(reader.Value);
                            break;
                        case "g":
                            g = Convert.ToByte(reader.Value);
                            break;
                        case "b":
                            b = Convert.ToByte(reader.Value);
                            break;
                        case "a":
                            a = Convert.ToByte(reader.Value);
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }

            return new Color32(r, g, b, a);
        }

    }
}
