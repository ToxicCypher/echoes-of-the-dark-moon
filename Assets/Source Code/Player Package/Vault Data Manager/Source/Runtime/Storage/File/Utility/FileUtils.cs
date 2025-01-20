namespace VDM.Storage
{
    
    using System.Collections.Generic;
    using System.IO;
    using System.Text.RegularExpressions;
    using VDM.Parameters;
    using VDM.Settings;
    using UnityEngine;
    using VDM.Compression;

    /// <summary>
    /// Provides utility functions for handling file operations related to save data.
    /// </summary>
    public static class FileUtils
    {
        /* Save File Pathing */
        private static string saveFileAbsolutePath;

        /// <summary>
        /// Creates the directory for saving files if it does not already exist.
        /// </summary>
        public static void CreateDataDirectory()
        {
            if (!Directory.Exists(VaultParameters.PATH_TO_SAVE_FILES))
            {
                Directory.CreateDirectory(VaultParameters.PATH_TO_SAVE_FILES);
            }
        }

        /// <summary>
        /// Validates that the save file index is within the allowed range defined in the project settings.
        /// </summary>
        /// <param name="index">The index of the save file to validate.</param>
        /// <exception cref="InvalidSaveFileIndexException">Thrown if the index exceeds the maximum number of save files.</exception>
        public static void SaveFileIndexValidation(int index)
        {
            if (Vault.Settings().numberOfSaveFiles == 0) { return; }

            if (index > Vault.Settings().numberOfSaveFiles)
            {
                throw new InvalidSaveFileIndexException($"Save file index out of allowed range. Review Vault Project Settings if you wish to adjust the current maximum of {Vault.Settings().numberOfSaveFiles} save files.");
            }
        }

        /// <summary>
        /// Writes the provided data to the save file, creating a backup before writing if the file exists.
        /// </summary>
        /// <param name="data">The data to write to the save file.</param>
        public static void WriteSaveDataToFile(string data)
        {
            /* If a Save File Exists. */
            if (System.IO.File.Exists(saveFileAbsolutePath) == true)
            {
                try
                {
                    /* Create Backup of Save Data Before Writing Save. */
                    System.IO.File.Copy(saveFileAbsolutePath, VaultParameters.TEMPORARY_SAVE_FILE_PATH, true);
                    System.IO.File.Open(saveFileAbsolutePath, FileMode.Truncate).Close();
                    System.IO.File.WriteAllText(saveFileAbsolutePath, data);

                    System.IO.File.Delete(VaultParameters.TEMPORARY_SAVE_FILE_PATH);
                }
                /* An Issue Occurred. */
                catch
                {
                    /* If the Backup File was Created in the Try Block. */
                    if (System.IO.File.Exists(VaultParameters.TEMPORARY_SAVE_FILE_PATH) == true)
                    {
                        /* Reinstate Backup Save File */
                        System.IO.File.Copy(VaultParameters.TEMPORARY_SAVE_FILE_PATH, saveFileAbsolutePath, true);
                        System.IO.File.Delete(VaultParameters.TEMPORARY_SAVE_FILE_PATH);
                    }
                    else
                    {
                        /* Just Truncate and Rewrite Save Data. */
                        System.IO.File.Open(saveFileAbsolutePath, FileMode.Truncate).Close();
                        System.IO.File.WriteAllText(saveFileAbsolutePath, data);
                    }
                }
            }
        }

        /// <summary>
        /// Checks if a save file exists at the given index and sets the file path for future file operations.
        /// </summary>
        /// <param name="index">The index of the save file to check.</param>
        /// <returns>True if the file exists, otherwise false.</returns>
        public static bool SaveFileExists(int index)
        {
            saveFileAbsolutePath = Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{Vault.Settings().fileNamePrefix}_{index}");
            if (!System.IO.File.Exists(saveFileAbsolutePath))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Reads and returns the data from the save file.
        /// </summary>
        /// <returns>The data read from the save file.</returns>
        /// <exception cref="ReadSaveFileException">Thrown if the file cannot be read.</exception>
        public static string ReadSaveDataFromFile()
        {
            try
            {
                return System.IO.File.ReadAllText(saveFileAbsolutePath);
            }
            catch
            {
                throw new ReadSaveFileException($"Unable to read file at {saveFileAbsolutePath}");
            }
        }

        /// <summary>
        /// Creates a new save file with the specified serialized data.
        /// </summary>
        /// <param name="serializedEmpty">The serialized data to write to the new save file.</param>
        public static void CreateSaveFile(string serializedEmpty)
        {
            /* Create Save File Directory if not Exists. */
            CreateDataDirectory();

            /* Write Starter Save File */
            System.IO.File.Create(saveFileAbsolutePath).Close();
            System.IO.File.WriteAllText(saveFileAbsolutePath, serializedEmpty);
        }

        /// <summary>
        /// Overwrites an existing save file with the specified serialized data.
        /// </summary>
        /// <param name="serializedEmpty">The serialized data to write to the save file.</param>
        public static void OverwriteSaveFile(string serializedEmpty)
        {
            /* Create Save File Directory if not Exists. */
            CreateDataDirectory();

            /* Write Starter Save File */
            System.IO.File.WriteAllText(saveFileAbsolutePath, serializedEmpty);
        }

        /// <summary>
        /// Generates save files according to the current project settings, removing existing files that do not match the expected pattern.
        /// </summary>
        public static void GenerateSaveFiles()
        {
            if (Vault.Settings().numberOfSaveFiles == 0) { return; }

            List<string> generatedFileNames = new List<string> { };
            List<string> existingFileNames = new List<string> { };

            Regex regex = new Regex($@"^{Vault.Settings().fileNamePrefix}_\d+");

            /* Create Save File Directory if not Exists. */
            CreateDataDirectory();

            foreach (string fileName in Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES))
            {
                /* Delete Files not Matching the Configured Save File Pattern. */
                if (regex.IsMatch(fileName) == true)
                {
                    System.IO.File.Delete($"{fileName}{(Vault.Settings().enableCompression == true ? ".zip" : "")}");
                }

                existingFileNames.Add($"{fileName}{(Vault.Settings().enableCompression == true ? ".zip" : "")}");
            }

            for (int i = Vault.Settings().isolateAutoSaveFile == true && Vault.Settings().enableAutoSave == true ? 0 : 1; i < Vault.Settings().numberOfSaveFiles + 1; i++)
            {
                /* Write Starter Save File(s) */
                string generateSaveFileName = $"{Vault.Settings().fileNamePrefix}_{i}";
                string generatedSaveFilePath = Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, generateSaveFileName);
                generatedFileNames.Add(generatedSaveFilePath);

                /* Create Save File if not Exists. */
                if (!System.IO.File.Exists(generatedSaveFilePath))
                {
                    System.IO.File.Create(generatedSaveFilePath).Close();
                    string obfuscated = DataEntityUtils.SerializeDataEntity();
                    System.IO.File.WriteAllText(generatedSaveFilePath, obfuscated);
                    if (Vault.Settings().enableCompression == true)
                    {
                        CompressionUtils.CompressFile(generatedSaveFilePath);
                    }
                }
            }

            foreach (string existing in existingFileNames)
            {
                if (generatedFileNames.Contains(existing) == false)
                {
                    System.IO.File.Delete(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, existing));
                }
            }
        }

        /// <summary>
        /// Transcribes existing save files to match the current data entity format.
        /// </summary>
        /// <param name="settings">The current vault project settings used for transcription.</param>
        public static void TranscribeSaveFiles(VaultProjectSettings settings)
        {
            /* Iterate over each save file. */
            foreach (string fileName in Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES))
            {
                /* Transcribe Save Files Matching the Expected Pattern. */
                try
                {
                    string current = System.IO.File.ReadAllText(fileName);
                    DataEntity entity = DataEntityUtils.DeserializeDataEntity(existingRawData: current);
                    string transcribed = DataEntityUtils.SerializeDataEntity(existingDataEntity: entity);
                    System.IO.File.WriteAllText(fileName, transcribed);
                }
                catch (System.Exception exception)
                {
                    Debug.LogWarning($"Unable to perform Save File Transcription for the following reason(s): {exception.Message}");
                    continue;
                }
            }

            List<string> generatedFileNames = new List<string> { };
            List<string> existingFileNames = new List<string> { };

            Regex regex = new Regex($@"^{settings.fileNamePrefix}_\d+");

            /* Record Clenup. */
            foreach (string fileName in Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES))
            {

                /* Delete Files not Matching the Configured Save File Pattern. */
                if (regex.IsMatch(fileName) == true)
                {
                    System.IO.File.Delete(fileName);
                }

                existingFileNames.Add(fileName);
            }

            for (int i = settings.isolateAutoSaveFile == true && settings.enableAutoSave == true ? 0 : 1; i < settings.numberOfSaveFiles + 1; i++)
            {
                /* Write Starter Save File(s) */
                string generateSaveFileName = $"{settings.fileNamePrefix}_{i}";
                string generatedSaveFilePath = Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, generateSaveFileName);
                generatedFileNames.Add(generatedSaveFilePath);

                /* Create Save File if not Exists. */
                if (!System.IO.File.Exists(generatedSaveFilePath))
                {
                    System.IO.File.Create(generatedSaveFilePath).Close();
                    string obfuscated = DataEntityUtils.SerializeDataEntity();
                    System.IO.File.WriteAllText(generatedSaveFilePath, obfuscated);
                }
            }

            foreach (string existing in existingFileNames)
            {
                if (generatedFileNames.Contains(existing) == false)
                {
                    System.IO.File.Delete(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, existing));
                }
            }

            Debug.Log("Save Data Files Transcribed Successfully.");
        }

        /// <summary>
        /// Checks if save files can be transcribed based on their current state.
        /// </summary>
        /// <param name="settings">The current vault project settings used for validation.</param>
        /// <returns>True if transcription is possible, otherwise false.</returns>
        public static bool CanTranscribeSaveFiles(VaultProjectSettings settings)
        {
            string[] files = Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES);
            if (files == null) { return false; }
            if (files.Length == 0) { return false; }
            try
            {
                string data = System.IO.File.ReadAllText(files[0]);
                DataEntity entity = DataEntityUtils.DeserializeDataEntity(existingRawData: data);
                DataEntityUtils.SerializeDataEntity();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Regenerates all save files by deleting the existing ones and creating new save files based on the current settings.
        /// </summary>
        /// <param name="settings">The current vault project settings used for regeneration.</param>
        public static void RegenerateSaveFiles(VaultProjectSettings settings)
        {
            /* Iterate over each save file. */
            foreach (string fileName in Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES))
            {
                try
                {
                    System.IO.File.Delete(fileName);
                    DataEntity entity = DataEntityUtils.DeserializeDataEntity();
                    string data = DataEntityUtils.SerializeDataEntity();
                    System.IO.File.WriteAllText(fileName, data);
                }
                catch (System.Exception exception)
                {
                    Debug.LogWarning($"Unable to perform Save File Regeneration for the following reason(s): {exception.Message}");
                    continue;
                }
            }

            List<string> generatedFileNames = new List<string> { };
            List<string> existingFileNames = new List<string> { };

            Regex regex = new Regex($@"^{settings.fileNamePrefix}_\d+");

            /* Record Clenup. */
            foreach (string fileName in Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES))
            {

                /* Delete Files not Matching the Configured Save File Pattern. */
                if (regex.IsMatch(fileName) == true)
                {
                    System.IO.File.Delete(fileName);
                }

                existingFileNames.Add(fileName);
            }


            for (int i = settings.isolateAutoSaveFile == true && settings.enableAutoSave == true ? 0 : 1; i < settings.numberOfSaveFiles + 1; i++)
            {
                /* Write Starter Save File(s) */
                string generateSaveFileName = $"{settings.fileNamePrefix}_{i}";
                string generatedSaveFilePath = Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, generateSaveFileName);
                generatedFileNames.Add(generatedSaveFilePath);

                /* Create Save File if not Exists. */
                if (!System.IO.File.Exists(generatedSaveFilePath))
                {
                    System.IO.File.Create(generatedSaveFilePath).Close();
                    string obfuscated = DataEntityUtils.SerializeDataEntity();
                    System.IO.File.WriteAllText(generatedSaveFilePath, obfuscated);
                }
            }

            foreach (string existing in existingFileNames)
            {
                if (generatedFileNames.Contains(existing) == false)
                {
                    System.IO.File.Delete(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, existing));
                }
            }

            Debug.Log("Save Data Files Regenerated Successfully.");
        }
    }
}