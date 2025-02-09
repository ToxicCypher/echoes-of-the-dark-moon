namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using System.Reflection;
    using System.Collections.Generic;
    using UnityEngine;

    public class CustomObjectConverter : JsonConverter
    {

        public override bool CanConvert(Type objectType)
        {
            if (objectType.IsClass && !typeof(ScriptableObject).IsAssignableFrom(objectType))
            {
                if (objectType.Name == "Object")
                {
                    return true;
                }
            }
            return false;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            Type objectType = value.GetType();
            writer.WriteStartObject();

            foreach (var member in GetSerializableMembers(objectType))
            {
                writer.WritePropertyName(member.Name);

                if (member is FieldInfo field)
                {
                    serializer.Serialize(writer, field.GetValue(value));
                }
                else if (member is PropertyInfo property)
                {
                    serializer.Serialize(writer, property.GetValue(value));
                }
            }

            writer.WriteEndObject();
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            object instance = Activator.CreateInstance(objectType);

            if (reader.TokenType == JsonToken.StartObject)
            {
                while (reader.Read())
                {
                    if (reader.TokenType == JsonToken.PropertyName)
                    {
                        string propertyName = (string)reader.Value;
                        reader.Read();

                        var member = GetSerializableMember(objectType, propertyName);
                        if (member != null)
                        {
                            if (member is FieldInfo field)
                            {
                                var fieldValue = serializer.Deserialize(reader, field.FieldType);
                                field.SetValue(instance, fieldValue);
                            }
                            else if (member is PropertyInfo property && property.CanWrite)
                            {
                                var propertyValue = serializer.Deserialize(reader, property.PropertyType);
                                property.SetValue(instance, propertyValue);
                            }
                        }
                    }
                    else if (reader.TokenType == JsonToken.EndObject)
                    {
                        return instance;
                    }
                }
            }

            throw new JsonSerializationException("Unexpected end when deserializing object.");
        }

        private static IEnumerable<MemberInfo> GetSerializableMembers(Type type)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            foreach (var field in type.GetFields(flags))
            {
                if (field.IsPublic || Attribute.IsDefined(field, typeof(SerializeField)))
                {
                    yield return field;
                }
            }

            foreach (var property in type.GetProperties(flags))
            {
                if (property.CanRead && property.CanWrite)
                {
                    yield return property;
                }
            }
        }

        private static MemberInfo GetSerializableMember(Type type, string name)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            var field = type.GetField(name, flags);
            if (field != null && (field.IsPublic || Attribute.IsDefined(field, typeof(SerializeField))))
            {
                return field;
            }

            var property = type.GetProperty(name, flags);
            if (property != null && property.CanRead && property.CanWrite)
            {
                return property;
            }

            return null;
        }
    }

}
