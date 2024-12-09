namespace VDM.Settings
{
    using UnityEditor;
    using UnityEngine;
    using System.IO;
    using Storage;
    using Obfuscation;
    using VDM.Parameters;

    /// <summary>
    /// Represents the structure of the vault project settings, including storage type, obfuscation method, and auto-save options.
    /// </summary>
    public class VaultProjectSettings : ScriptableObject
    {
        /* Where settings data is stored. In 'Resources' folder for use at run-time. */
        public static readonly string directory = "Assets/Source Code/General Game Managers/Vault Data Manager/Resources";
        public static readonly string path = "Assets/Source Code/General Game Managers/Vault Data Manager/Resources/VaultProjectSettings.asset";
        public static readonly string title = "VaultProjectSettings";

#pragma warning disable CS0414
        /* Available Adjustable Settings */
        [HideInInspector] public StorageIntegration storageType = StorageIntegration.File;
        [HideInInspector] public string fileNamePrefix = "Save_File";
        [HideInInspector] public string connectionString = "";
        [HideInInspector] public string tableName = "";
        [HideInInspector] public ObfuscationMethod obfuscationMethod = ObfuscationMethod.None;
        [HideInInspector] public int numberOfSaveFiles = 3;
        [HideInInspector] public bool enableAutoSave = false;
        [HideInInspector] public bool isolateAutoSaveFile = true;
        [HideInInspector] public int autoSaveInterval = 5000;
        [HideInInspector] public bool enableCompression = false;
#pragma warning restore CS0414

        /// <summary>
        /// Retrieves the existing vault project settings. This is specifically designed for run-time access.
        /// </summary>
        /// <returns>Returns the vault project settings as a <see cref="VaultProjectSettings"/> object.</returns>
        public static VaultProjectSettings GetSettings()
        {
            try
            {
                // Load the ScriptableObject from the Resources folder
                var settings = Resources.Load<VaultProjectSettings>(title);

                if (settings == null)
                {
                    Debug.LogError("VaultProjectSettings could not be loaded. Make sure it is placed in a Resources folder.");
                }

                return settings;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error loading VaultProjectSettings: {e.Message}");
                return null;
            }
        }

        #if UNITY_EDITOR
        /// <summary>
        /// Retrieves the existing vault project settings or creates new settings if none exist. For Editor access.
        /// </summary>
        /// <returns>Returns the vault project settings as a <see cref="VaultProjectSettings"/> object.</returns>
        public static VaultProjectSettings GetOrCreateSettings()
        {
            BuildAssetPath();
            VaultProjectSettings settings;
            settings = AssetDatabase.LoadAssetAtPath<VaultProjectSettings>(path);
            if (settings == null)
            {
                settings = CreateInstance<VaultProjectSettings>();
                AssetDatabase.CreateAsset(settings, path);
                AssetDatabase.SaveAssets();
            }
            return settings;
        }

        /// <summary>
        /// Retrieves a serialized object of the vault project settings, typically for use in Unity's editor.
        /// </summary>
        /// <returns>A <see cref="SerializedObject"/> containing the vault project settings.</returns>
        public static SerializedObject GetSerializedSettings()
        {
            return new SerializedObject(GetOrCreateSettings());
        }

        private static void BuildAssetPath()
        {
            if (!Directory.Exists(directory))
            {
                /* Create the directory and all subdirectories */
                Directory.CreateDirectory(directory);
            }
        }
        #endif
    }
}