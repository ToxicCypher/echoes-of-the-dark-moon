namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class Matrix4x4Converter : JsonConverter<Matrix4x4>
    {

        public override void WriteJson(JsonWriter writer, Matrix4x4 value, JsonSerializer serializer)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("m00");
            writer.WriteValue(value.m00);
            writer.WritePropertyName("m01");
            writer.WriteValue(value.m01);
            writer.WritePropertyName("m02");
            writer.WriteValue(value.m02);
            writer.WritePropertyName("m03");
            writer.WriteValue(value.m03);
            writer.WritePropertyName("m10");
            writer.WriteValue(value.m10);
            writer.WritePropertyName("m11");
            writer.WriteValue(value.m11);
            writer.WritePropertyName("m12");
            writer.WriteValue(value.m12);
            writer.WritePropertyName("m13");
            writer.WriteValue(value.m13);
            writer.WritePropertyName("m20");
            writer.WriteValue(value.m20);
            writer.WritePropertyName("m21");
            writer.WriteValue(value.m21);
            writer.WritePropertyName("m22");
            writer.WriteValue(value.m22);
            writer.WritePropertyName("m23");
            writer.WriteValue(value.m23);
            writer.WritePropertyName("m30");
            writer.WriteValue(value.m30);
            writer.WritePropertyName("m31");
            writer.WriteValue(value.m31);
            writer.WritePropertyName("m32");
            writer.WriteValue(value.m32);
            writer.WritePropertyName("m33");
            writer.WriteValue(value.m33);
            writer.WriteEndObject();
        }

        public override Matrix4x4 ReadJson(JsonReader reader, Type objectType, Matrix4x4 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            Matrix4x4 matrix = new Matrix4x4();

            while (reader.Read())
            {

                if (reader.TokenType == JsonToken.PropertyName)
                {
                    string propertyName = (string)reader.Value;
                    reader.Read();

                    switch (propertyName)
                    {
                        case "m00":
                            matrix.m00 = (float)(double)reader.Value;
                            break;
                        case "m01":
                            matrix.m01 = (float)(double)reader.Value;
                            break;
                        case "m02":
                            matrix.m02 = (float)(double)reader.Value;
                            break;
                        case "m03":
                            matrix.m03 = (float)(double)reader.Value;
                            break;
                        case "m10":
                            matrix.m10 = (float)(double)reader.Value;
                            break;
                        case "m11":
                            matrix.m11 = (float)(double)reader.Value;
                            break;
                        case "m12":
                            matrix.m12 = (float)(double)reader.Value;
                            break;
                        case "m13":
                            matrix.m13 = (float)(double)reader.Value;
                            break;
                        case "m20":
                            matrix.m20 = (float)(double)reader.Value;
                            break;
                        case "m21":
                            matrix.m21 = (float)(double)reader.Value;
                            break;
                        case "m22":
                            matrix.m22 = (float)(double)reader.Value;
                            break;
                        case "m23":
                            matrix.m23 = (float)(double)reader.Value;
                            break;
                        case "m30":
                            matrix.m30 = (float)(double)reader.Value;
                            break;
                        case "m31":
                            matrix.m31 = (float)(double)reader.Value;
                            break;
                        case "m32":
                            matrix.m32 = (float)(double)reader.Value;
                            break;
                        case "m33":
                            matrix.m33 = (float)(double)reader.Value;
                            break;
                    }
                }
                else if (reader.TokenType == JsonToken.EndObject)
                {
                    break;
                }
            }
            return matrix;
        }

    }
}
