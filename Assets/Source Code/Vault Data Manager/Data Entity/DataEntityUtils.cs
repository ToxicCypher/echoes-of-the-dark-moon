namespace VDM
{
    using VDM.Obfuscation;
    using VDM.Parameters;
    using VDM.Serialization;
    using VDM.Settings;

    public static class DataEntityUtils
    {
        public static string SerializeDataEntity(bool obfuscated = true, DataEntity existingDataEntity = null)
        {
            DataEntity entity = new DataEntity();

            /* Create new DataEntity or use existing object. */
            if (existingDataEntity != null)
            {
                entity = existingDataEntity;
            }

            /* Create the stringified DataEntity. */
            string text = Serializer.Serialize(entity);

            /* Apply obfuscation. */
            if (obfuscated == true)
            {
                VaultProjectSettings settings = VaultProjectSettings.GetSettings();
                text = ObfuscationUtils.GetObfuscationObject(settings.obfuscationMethod).Obfuscate(text);
            }

            /* Return DataEntity string. */
            return text;
        }

        public static DataEntity DeserializeDataEntity(bool deobfuscated = true, string existingRawData = null)
        {
            string text = null;

            /* Create new string representation of DataEntity or use existing string. */
            if (existingRawData == null)
            {
                text = SerializeDataEntity(obfuscated: deobfuscated);
            }
            else
            {
                text = existingRawData;
            }

            /* Apply obfuscation. */
            if (deobfuscated == true)
            {
                VaultProjectSettings settings = VaultProjectSettings.GetSettings();
                text = ObfuscationUtils.GetObfuscationObject(settings.obfuscationMethod).Deobfuscate(text);
            }

            /* Create the DataEntity. */
            DataEntity entity = Serializer.Deserialize(text);

            /* Return DataEntity object. */
            return entity;
        }
    }
}