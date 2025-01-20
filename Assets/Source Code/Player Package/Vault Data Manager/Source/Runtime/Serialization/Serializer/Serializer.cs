namespace VDM.Serialization
{
    using Newtonsoft.Json;

    /// <summary>
    /// Provides methods to serialize and deserialize <see cref="DataEntity"/> objects using the Newtonsoft.Json library.
    /// </summary>
    public static class Serializer
    {

        /// <summary>
        /// Deserializes a JSON string into a <see cref="DataEntity"/> object.
        /// </summary>
        /// <param name="data">The JSON string to deserialize.</param>
        /// <returns>The deserialized <see cref="DataEntity"/> object.</returns>
        public static DataEntity Deserialize(string data)
        {
            /* Deserialize Save Data as DataEntity Object. */

            return JsonConvert.DeserializeObject<DataEntity>(data, SerializerUtils.GetJsonSerializerSettings());
        }

        /// <summary>
        /// Serializes a <see cref="DataEntity"/> object into a JSON string.
        /// </summary>
        /// <param name="data">The <see cref="DataEntity"/> object to serialize.</param>
        /// <returns>The serialized JSON string.</returns>
        public static string Serialize(DataEntity data)
        {
            /* Serialize DataEntity Object as Save Data. */
            return JsonConvert.SerializeObject(data, Formatting.Indented, SerializerUtils.GetJsonSerializerSettings());
        }
    }
}
