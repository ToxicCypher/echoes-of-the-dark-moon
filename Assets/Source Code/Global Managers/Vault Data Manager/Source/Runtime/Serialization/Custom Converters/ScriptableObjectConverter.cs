namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using UnityEngine;

    public class ScriptableObjectConverter : JsonConverter<ScriptableObject>
    {

        public override void WriteJson(JsonWriter writer, ScriptableObject value, JsonSerializer serializer)
        {
            ScriptableObject scriptableObject = (ScriptableObject)value;

            writer.WriteStartObject();

            writer.WritePropertyName("assembly");
            writer.WriteValue(scriptableObject.GetType().AssemblyQualifiedName);

            var fields = scriptableObject.GetType().GetFields();
            foreach (var field in fields)
            {
                writer.WritePropertyName(field.Name);
                serializer.Serialize(writer, field.GetValue(scriptableObject));
            }

            writer.WriteEndObject();
        }

        public override ScriptableObject ReadJson(JsonReader reader, Type objectType, ScriptableObject existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            string typeName = null;
            ScriptableObject scriptableObject = null;
            Type scriptableObjectType = null;

            if (reader.TokenType == JsonToken.StartObject)
            {
                while (reader.Read())
                {
                    if (reader.TokenType == JsonToken.PropertyName)
                    {
                        string propertyName = reader.Value.ToString();
                        reader.Read();

                        if (propertyName == "assembly")
                        {
                            typeName = reader.Value.ToString();
                            scriptableObjectType = Type.GetType(typeName);

                            if (scriptableObjectType == null || !typeof(ScriptableObject).IsAssignableFrom(scriptableObjectType))
                            {
                                throw new JsonSerializationException($"Unknown ScriptableObject assembly: {typeName}");
                            }

                            scriptableObject = ScriptableObject.CreateInstance(scriptableObjectType);
                        }
                        else if (scriptableObject != null)
                        {
                            var field = scriptableObjectType.GetField(propertyName);
                            if (field != null)
                            {
                                var fieldValue = serializer.Deserialize(reader, field.FieldType);
                                field.SetValue(scriptableObject, fieldValue);
                            }
                        }
                    }
                    else if (reader.TokenType == JsonToken.EndObject)
                    {
                        return scriptableObject;
                    }
                }
            }

            throw new JsonSerializationException("Unexpected end when deserializing ScriptableObject.");
        }

    }
}
