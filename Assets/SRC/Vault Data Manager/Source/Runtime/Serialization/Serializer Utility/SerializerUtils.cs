namespace VDM.Serialization
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Provides utility functions for handling JSON serialization settings and converters, using the Newtonsoft.Json library.
    /// </summary>
    public static class SerializerUtils
    {
        private static JsonSerializerSettings settings = new JsonSerializerSettings();
        private static List<JsonConverter> converters = new List<JsonConverter> {
            new Vector2Converter(),
            new Vector2IntConverter(),
            new Vector3Converter(),
            new Vector3IntConverter(),
            new Vector4Converter(),
            new ColorConverter(),
            new Color32Converter(),
            new QuaternionConverter(),
            new RectConverter(),
            new RectIntConverter(),
            new BoundsConverter(),
            new BoundsIntConverter(),
            new Matrix4x4Converter(),
            new RayConverter(),
            new RaycastHitConverter(),
            new Ray2DConverter(),
            new PlaneConverter(),
            new ScriptableObjectConverter(),
            new DateTimeConverter(),
            new GuidConverter(),
            new TimeSpanConverter(),
            new UriConverter(),
            new CustomObjectConverter()
        };


        /// <summary>
        /// Returns the current <see cref="JsonSerializerSettings"/> object used for JSON serialization.
        /// </summary>
        /// <returns>The current JSON serializer settings.</returns>
        public static JsonSerializerSettings GetJsonSerializerSettings()
        {
            if (settings.Converters.Count == converters.Count) { return settings; }
            foreach (JsonConverter converter in converters)
            {
                if (settings.Converters.Contains(converter) == false)
                {
                    settings.Converters.Add(converter);
                }
            }
            return settings;
        }

        /// <summary>
        /// Clears all converters from the <see cref="JsonSerializerSettings"/> object.
        /// </summary>
        public static void ClearJsonSerializerConverters()
        {
            settings.Converters.Clear();
        }

        /// <summary>
        /// Adds a new <see cref="JsonConverter"/> to the list of converters used for serialization, ensuring no duplicates.
        /// </summary>
        /// <param name="converter">The JSON converter to add.</param>
        public static void AddJsonSerializerConverter(JsonConverter converter)
        {
            if (converters.Contains(converter) == true)
            {
                Debug.LogWarning($"Active JsonConverter's already contains an implementation for the {converter.ToString()} converter.");
            }
            else
            {
                converters.Add(converter);
            }
        }
    }
}