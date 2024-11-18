namespace VDM
{
    using Storage;
    using UnityEngine;
    using VDM.Obfuscation;
    using VDM.Settings;
    using VDM.Identity;
    using VDM.Parameters;
    using UnityEditor;

    /// <summary>
    /// The Vault class provides a static interface for managing save files, project settings,
    /// obfuscation, and storage integration within a Unity project. It handles initialization,
    /// save file selection, auto-saving, and data security via obfuscation.
    /// </summary>
    public static class Vault 
    {
        /* Persisted Save Data (Write to this at run-time) */
        private static DataEntity data;

        /* Vault Settings Access */
        private static VaultProjectSettings settings;

        /* Configuration Definitions */
        private static IStorageIntegration integration;
        private static IObfuscationMethod obfuscation;
        private static Autosave autosave;

        /* The Active Save File Index */
        private static int? ASFI;

        /* Vault Flags */
        private static bool initialized = false;

        /// <summary>
        /// Initializes Vault by setting up the necessary project settings, 
        /// obfuscation method, storage integration, and marks Vault as initialized.
        /// This function must be called before interacting with any save file.
        /// </summary>
        /// 
        public static void Initialize()
        {
            /* Prepare Vault Configuration. */
            VaultIdentityUtils.InitializeVaultIdentity();

            /* Prepare VaultProjectSettings settings. */
            settings = VaultProjectSettings.GetSettings();

            /* Set the Obfuscation Method to be used. */
            obfuscation = ObfuscationUtils.GetObfuscationObject(settings.obfuscationMethod);

            /* Set the Storage Integration to be used. */
            integration = StorageUtils.GetStorageObject(settings);

            /* Set initialization flag. */
            initialized = true;
        }

        /// <summary>
        /// Selects a save file to be used by Vault, setting it as the active save file.
        /// Automatically loads the save data and, if enabled, sets up the auto-save feature.
        /// </summary>
        /// <param name="index">The index of the save file to be selected. Cannot be 0 (reserved for auto-save).</param>
        /// <exception cref="InvalidSaveFileIndexException">Thrown if index is 0, as it is reserved for auto-save.</exception>
        public static void FileSelect(int index)
        {
            if (initialized == false) Initialize();

            /* Don't allow initialization with auto-save index */
            if (index == 0)
            {
                throw new InvalidSaveFileIndexException("Save file at index 0 is reserved only for auto-save functionality.");
            }

            /* Set Active Save File Index */
            ASFI = index;

            /* Load up the Save file at the specified ASFI. */
            Load();

            /* Setup Auto-save if applicable. */
            if (settings.enableAutoSave == true && settings.autoSaveInterval > 0)
            {
                /* Restart Auto-save. */
                if (autosave != null)
                {
                    autosave.Stop();
                }
                autosave = new Autosave(settings.autoSaveInterval, settings.isolateAutoSaveFile ? 0 : (int)ASFI);
                autosave.Start();
            }
        }

        /// <summary>
        /// Deselects the current active save file, returning Vault to an unselected state.
        /// Stops the auto-save feature if it is running.
        /// </summary>
        public static void FileDeselect()
        {
            if (initialized == false) Initialize();

            /* Set Active Save File Index to null */
            ASFI = null;

            /* Decomission Auto-save if applicable. */
            if (settings.enableAutoSave == true)
            {
                /* Stop Auto-save. */
                if (autosave != null)
                {
                    autosave.Stop();
                }
            }
        }

        /// <summary>
        /// Returns the index of the currently selected save file.
        /// </summary>
        /// <returns>The index of the active save file.</returns>
        public static int GetCurrentSaveFileIndex()
        {
            return (int)ASFI;
        }

        /// <summary>
        /// Provides access to the currently loaded save data.
        /// A warning is logged if no save file has been selected.
        /// </summary>
        /// <returns>The current save file's data as a DataEntity object.</returns>
        public static DataEntity Data()
        {
            if (data == null)
            {
                Debug.LogWarning("FileSelect must be invoked before you can access data.");
            }

            /* Access Current Save File Data. */
            return data; 
        }

        /// <summary>
        /// Provides access to the current Vault settings.
        /// </summary>
        /// <returns>The VaultProjectSettings object containing Vault's configuration settings.</returns>
        public static VaultProjectSettings Settings()
        {
            /* Access Vault Settings. */
            return settings;
        }

        /// <summary>
        /// Provides access to the current auto-save configuration.
        /// Logs a warning if auto-save has not been set up.
        /// </summary>
        /// <returns>The Autosave object controlling the auto-save functionality, or null if not set up.</returns>
        public static Autosave Autosave()
        {
            if (autosave == null)
            {
                Debug.LogWarning("Returning null. Autosave is not configured, please review Vault Project Settings.");
            }

            return autosave;
        }

        /// <summary>
        /// Returns the obfuscation method being used by Vault for data security.
        /// </summary>
        /// <returns>The IObfuscationMethod object representing the current obfuscation method.</returns>
        public static IObfuscationMethod ObfuscationMethod()
        {
            return obfuscation;
        }

        /// <summary>
        /// Returns the storage integration being used for handling data read/write operations.
        /// </summary>
        /// <returns>The IStorageIntegration object representing the current storage integration.</returns>
        public static IStorageIntegration StorageIntegration()
        {
            return integration;
        }

        /// <summary>
        /// Saves the current save file's data to storage. 
        /// Optionally, it can save the data as an auto-save.
        /// </summary>
        /// <param name="autosave">If true, saves the data as an auto-save (index 0).</param>
        public static void Save(bool autosave = false)
        {
            integration.Write(data, autosave == true ? 0 : (int)ASFI);
        }

        /// <summary>
        /// Loads the save data from the currently selected save file.
        /// </summary>
        public static void Load()
        {
            data = integration.Read((int)ASFI);
        }

        /// <summary>
        /// Deletes a save file at the specified index.
        /// </summary>
        /// <param name="index">The index of the save file to be deleted.</param>
        public static void Delete(int index)
        {
            integration.Delete(index);
        }

        /// <summary>
        /// Copies data from one save file to another.
        /// </summary>
        /// <param name="from">The index of the source save file to copy from.</param>
        /// <param name="to">The index of the target save file to copy to.</param>
        public static void Copy(int from, int to)
        {
            integration.Copy(from, to);
        }
    }
}