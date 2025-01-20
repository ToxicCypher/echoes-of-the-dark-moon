namespace VDM.Storage
{
    using System;
    using System.IO;
    using VDM.Compression;
    using VDM.Parameters;

    /* Save file index does not default to any particular value. */

    public class File: IStorageIntegration
    {
        /* Save Data as Plain Text. */
        private static string raw;

        public File()
        {
            FileUtils.GenerateSaveFiles();
        }

        public void Write(DataEntity data, int index)
        {
            if (Vault.Settings().enableCompression == true)
            {
                CompressionUtils.DecompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}.zip"));
            }

            FileUtils.SaveFileIndexValidation(index);

            if (FileUtils.SaveFileExists(index) == false)
            {
                string obfuscatedSerializedBlank = DataEntityUtils.SerializeDataEntity();
                FileUtils.CreateSaveFile(obfuscatedSerializedBlank);
            }

            /* Save Data to File. */
            string obfuscated = DataEntityUtils.SerializeDataEntity(existingDataEntity: data);
            FileUtils.WriteSaveDataToFile(obfuscated);

            if (Vault.Settings().enableCompression == true)
            {
                CompressionUtils.CompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}.zip"));
            }
        }

        public DataEntity Read(int index)
        {
            if (Vault.Settings().enableCompression == true)
            {
                CompressionUtils.DecompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}.zip"));
            }

            FileUtils.SaveFileIndexValidation(index);

            /* Load Data from File. */
            if (FileUtils.SaveFileExists(index) == false)
            {
                string obfuscatedSerializedBlank = DataEntityUtils.SerializeDataEntity();
                FileUtils.CreateSaveFile(obfuscatedSerializedBlank);
            }
            raw = FileUtils.ReadSaveDataFromFile();

            DataEntity data = DataEntityUtils.DeserializeDataEntity(existingRawData: raw);

            if (Vault.Settings().enableCompression == true)
            {
                CompressionUtils.CompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}.zip"));
            }

            return data;
        }

        public void Delete(int index)
        {
            if (Vault.Settings().enableCompression == true)
            {
                CompressionUtils.DecompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}.zip"));
            }

            FileUtils.SaveFileIndexValidation(index);

            /* Delete Data from File. */
            if (FileUtils.SaveFileExists(index) == true)
            {
                string obfuscatedSerializedBlank = DataEntityUtils.SerializeDataEntity();
                FileUtils.CreateSaveFile(obfuscatedSerializedBlank);
            }

            if (Vault.Settings().enableCompression == true)
            {
                CompressionUtils.CompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}.zip"));
            }

        }

        public void Copy(int from, int to)
        {
            /* Clone File. */
            if (FileUtils.SaveFileExists(from) == true)
            {
                if (Vault.Settings().enableCompression == true)
                {
                    CompressionUtils.DecompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{from}.zip"));
                }

                /* Validate & Set PAth to From Save File Index */
                FileUtils.SaveFileIndexValidation(from);

                string copied = FileUtils.ReadSaveDataFromFile();

                if (FileUtils.SaveFileExists(to) == true) {

                    if (Vault.Settings().enableCompression == true)
                    {
                        CompressionUtils.DecompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{to}.zip"));
                    }

                    FileUtils.SaveFileIndexValidation(to);

                    FileUtils.WriteSaveDataToFile(copied);

                    if (Vault.Settings().enableCompression == true)
                    {
                        CompressionUtils.CompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{from}.zip"));
                        CompressionUtils.CompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{to}.zip"));
                    }
                }
            }
        }
    }
}
