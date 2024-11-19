/*
 Setting Provider Documentation: https://docs.unity3d.com/ScriptReference/SettingsProvider.html
*/

namespace VDM.Settings
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text.RegularExpressions;
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.UIElements;
    using VDM.Environment;
    using VDM.Identity;
    using VDM.Obfuscation;
    using VDM.Parameters;
    using VDM.Storage;
    using VDM.Compression;

    #if UNITY_EDITOR
    public class VaultProjectSettingsProvider : SettingsProvider
    {
        #pragma warning disable CS8632
        #region Previous Settings Tracking
        private static ObfuscationMethod? previousObfuscationMethod = null;
        private static string previousFileName = null;
        private static int? previousNumberOfSaveFiles = null;
        private static bool? previousIsolateAutoSave = null;
        private static bool? previousEnableAutoSave = null;
        private static bool? previousEnableCompression = null;
        private static bool? previousConnectionVerified = null;
        private static string? previousConnectionString = null;
        private static string? previousTableName = null;
        private static int? previousStorageIntegrationEnumIndex = null;
        #endregion
        #pragma warning restore CS8632

        /* Settings Refernce. */
        private SerializedObject settings;

        public VaultProjectSettingsProvider(string path, SettingsScope scope = SettingsScope.Project) : base(path, scope) { }


        [SettingsProvider]
        public static SettingsProvider CreateVaultSettingsProvider()
        {
            var provider = new SettingsProvider("Project/Vault Data Manager", SettingsScope.Project);
            provider.label = "Vault Data Manager";

            provider.guiHandler = (searchContext) =>
            {
                /* Get Project Settings. */
                var settings = VaultProjectSettings.GetSerializedSettings();

                /* While Application is Playing, Disable Settings. */
                EditorGUI.BeginDisabledGroup(Application.isPlaying);

                /* Prepare Vault Configuration. */
                VaultIdentityUtils.InitializeVaultIdentity();

                /* Update Calls for Each Major VDM Section. */
                OnUpdateStorageSettings(settings);

                /* If Database Storage & Connections Has not been Varified. */
                if (settings.FindProperty("storageType").enumValueIndex == 1)
                {
                    EditorGUI.BeginDisabledGroup(VaultEnvironmentUtils.GetVerifiedConnection() == false);
                }
                OnUpdateCompressionSettings(settings);
                OnUpdateObfuscationSettings(settings);
                OnUpdateSaveSettings(settings);

                OnUpdateStorageType(settings);

                /* Arbitrarily End Disable Group. */
                EditorGUI.EndDisabledGroup();

                /* Apply Changes Each Frame. */
                settings.ApplyModifiedProperties();

                /* Capture Settings from the Previous Iteration. */
                SetPreviousValues(settings);
            };

            /* Searchable Keywords. */
            provider.keywords = new string[] {
                "Storage Integration",
                "Database Integration",
                "File Name Prefix",
                "Obfuscation Method",
                "Number of Save Files",
                "Enable Auto-Save",
                "Auto-Save Interval",
                "Storage Settings",
                "Obfuscation Settings",
                "Isolate Auto-Save File",
                "Connection String",
                "Table Name",
                "Save Settings",
                "Test Connection"
            };
            return provider;
        }

        public override void OnActivate(string searchContext, VisualElement rootElement)
        {
            // This function is called when the user clicks on the 'Vault Data Manager' element in the Settings window.
            settings = VaultProjectSettings.GetSerializedSettings();
        }

        public override void OnGUI(string searchContext)
        {
            /*
             This isn't being called as expected so OnGUI content is in CreateVaultSettingsProvider -> provider.guiHanlder for now.
             */
        }

        private static void DrawLabelOnly(string title)
        {
            GUIStyle style = new GUIStyle(EditorStyles.boldLabel);
            style.fontSize = 14;
            style.wordWrap = true;
            EditorGUILayout.LabelField(title, style);
        }

        private static void DrawLabelWithButton(string title)
        {
            GUIStyle style = new GUIStyle(EditorStyles.boldLabel);
            style.fontSize = 14;
            style.wordWrap = true;
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(title, style);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(new GUIContent("View Save Data", "Launch a file explorer window, targeting where save data is located. The selected file contents will be logged to the console."), GUILayout.Width(110)))
            {
                try
                {
                    string path = EditorUtility.OpenFilePanelWithFilters("Save Data Viewer", VaultParameters.PATH_TO_SAVE_FILES, new string[] { "All files", "*" });
                    string raw = System.IO.File.ReadAllText(path);
                    if (CompressionUtils.IsCompressed(raw) == true)
                    {
                        Debug.Log(CompressionUtils.Peek(path));
                    }
                    else
                    {
                        Debug.Log(raw);
                    }
                }
                catch (System.Exception exception)
                {
                    if (exception.Message == "Empty path name is not legal.")
                    {
                        throw new System.Exception($"Failed to open save file directory for the following reason: {exception.Message}");
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        private static void SetPreviousValues(SerializedObject settings)
        {
            previousObfuscationMethod = (ObfuscationMethod)settings.FindProperty("obfuscationMethod").enumValueIndex;
            previousFileName = settings.FindProperty("fileNamePrefix").stringValue;
            previousNumberOfSaveFiles = settings.FindProperty("numberOfSaveFiles").intValue;
            previousIsolateAutoSave = settings.FindProperty("isolateAutoSaveFile").boolValue;
            previousEnableAutoSave = settings.FindProperty("enableAutoSave").boolValue;
            previousConnectionString = settings.FindProperty("connectionString").stringValue;
            previousTableName = settings.FindProperty("tableName").stringValue;
            previousStorageIntegrationEnumIndex = settings.FindProperty("storageType").enumValueIndex;
            previousConnectionVerified = VaultEnvironmentUtils.GetVerifiedConnection();
            previousEnableCompression = settings.FindProperty("enableCompression").boolValue;
        }

        private static void OnSaveFileChanges(SerializedObject settings, bool obfuscationChange = false)
        {
            SetupDataDirectory();

            /* Define obfuscation details up here because I need it when writing new files. */
            ObfuscationMethod currentObfuscationMethod = (ObfuscationMethod)settings.FindProperty("obfuscationMethod").enumValueIndex;
            IObfuscationMethod toObfuscation = null;
            IObfuscationMethod fromObfuscation = null;

            toObfuscation = ObfuscationUtils.GetObfuscationObject(currentObfuscationMethod);

            List<string> generatedFileNames = new List<string> { };
            List<string> existingFileNames = new List<string> { };

            Regex regex;
            if (settings.FindProperty("enableCompression").boolValue == true)
            {
                regex = new Regex($@"^{settings.FindProperty("fileNamePrefix").stringValue}_\d+.zip");
            }
            else
            {
                regex = new Regex($@"^{settings.FindProperty("fileNamePrefix").stringValue}_\d+");
            }

            foreach (string fileName in Directory.GetFiles(VaultParameters.PATH_TO_SAVE_FILES))
            {
                /* Delete Files not Matching the Configured Save File Pattern. */
                if (regex.IsMatch(fileName) == true)
                {
                    System.IO.File.Delete(fileName);
                }
                existingFileNames.Add(fileName);
            }

            /* Decompress Existing Files. */
            foreach (string existing in existingFileNames)
            {
                if (CompressionUtils.IsCompressed(existing) == true)
                {
                    CompressionUtils.DecompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, existing));
                }
            }

            for (int i = settings.FindProperty("isolateAutoSaveFile").boolValue == true && settings.FindProperty("enableAutoSave").boolValue == true ? 0 : 1; i < settings.FindProperty("numberOfSaveFiles").intValue + 1; i++)
            {
                /* Write Starter Save File(s) */
                string generateSaveFileName = $"{settings.FindProperty("fileNamePrefix").stringValue}_{i}";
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
                string file = "";
                if (settings.FindProperty("enableCompression").boolValue == true)
                {
                    file = existing.Replace(".zip", "");
                }
                else
                {
                    file = existing;
                }

                if (generatedFileNames.Contains(file) == false)
                {
                    System.IO.File.Delete(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, file));
                }
            }

            if (obfuscationChange == true)
            {
                foreach (string generated in generatedFileNames)
                {
                    string pathToFile = Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, generated);
                    string raw = System.IO.File.ReadAllText(pathToFile);
                    ObfuscationMethod? fromObfuscationMethod = ObfuscationUtils.DetectObfuscationMethod(raw);
                    fromObfuscation = ObfuscationUtils.GetObfuscationObject(fromObfuscationMethod);
                    string deobfuscated = fromObfuscation.Deobfuscate(raw);
                    string reobfuscated = toObfuscation.Obfuscate(deobfuscated);
                    System.IO.File.WriteAllText(pathToFile, reobfuscated);
                }
            }

            if (settings.FindProperty("enableCompression").boolValue == true)
            {
                foreach (string generated in generatedFileNames)
                {
                    CompressionUtils.CompressFile(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, generated));
                }
            }
        }

        private static void SetupDataDirectory()
        {
            if (!Directory.Exists(VaultParameters.PATH_TO_SAVE_FILES))
            {
                Directory.CreateDirectory(VaultParameters.PATH_TO_SAVE_FILES);
            }
        }

        private static void OnIsolateAutoSaveFileChanges(SerializedObject settings)
        {
            string autoSaveFilePath = Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{settings.FindProperty("fileNamePrefix").stringValue}_0");

            /* Create Save File if not Exists. */
            if (!System.IO.File.Exists($"{autoSaveFilePath}{(previousEnableCompression == true ? ".zip" : "")}") && settings.FindProperty("isolateAutoSaveFile").boolValue == true)
            {
                /* Define obfuscation details up here because I need it when writing new files. */
                ObfuscationMethod currentObfuscationMethod = (ObfuscationMethod)settings.FindProperty("obfuscationMethod").enumValueIndex;
                IObfuscationMethod toObfuscation = null;

                /* Determine the Next Obfuscation Method to use. */
                toObfuscation = ObfuscationUtils.GetObfuscationObject(currentObfuscationMethod);

                System.IO.File.Create(autoSaveFilePath).Close();
                string obfuscated = DataEntityUtils.SerializeDataEntity();

                System.IO.File.WriteAllText(autoSaveFilePath, obfuscated);

                if (settings.FindProperty("enableCompression").boolValue == true)
                {
                    CompressionUtils.CompressFile(autoSaveFilePath);
                }
            }
            else
            {
                System.IO.File.Delete(Path.Combine(VaultParameters.PATH_TO_SAVE_FILES, $"{autoSaveFilePath}{(previousEnableCompression == true ? ".zip" : "")}"));
            }
        }

        private static void OnUpdateStorageSettings(SerializedObject settings)
        {
            if (settings.FindProperty("storageType").enumValueIndex == 0)
            {
                DrawLabelWithButton("Storage Settings");
            }
            else
            {
                DrawLabelOnly("Storage Settings");
            }
            EditorGUILayout.PropertyField(settings.FindProperty("storageType"), new GUIContent("Storage Type", "Specifies how save data should be stored."));
            if (settings.FindProperty("storageType").enumValueIndex == 0)
            {
                EditorGUILayout.PropertyField(settings.FindProperty("fileNamePrefix"), new GUIContent("File Name Prefix", "Custom save file naming convention. Should not include file extension."));

                if (settings.FindProperty("fileNamePrefix").stringValue != previousFileName && previousFileName != null)
                {
                    OnSaveFileChanges(settings);
                }
            }
            EditorGUILayout.Space(10);
        }

        private static void OnUpdateObfuscationSettings(SerializedObject settings)
        {
            DrawLabelOnly("Obfuscation Settings");
            EditorGUILayout.PropertyField(settings.FindProperty("obfuscationMethod"), new GUIContent("Obfuscation Method", "Specifies how save data should be obfuscated at rest."));

            if ((ObfuscationMethod)settings.FindProperty("obfuscationMethod").enumValueIndex != previousObfuscationMethod && previousObfuscationMethod != null)
            {
                if (settings.FindProperty("storageType").enumValueIndex == 0)
                {
                    OnSaveFileChanges(settings, obfuscationChange: true);
                }
            }

            EditorGUILayout.Space(10);
        }

        private static void OnUpdateCompressionSettings(SerializedObject settings)
        {

            if (settings.FindProperty("storageType").enumValueIndex == 0)
            {
                DrawLabelOnly("Compression Settings");
                EditorGUILayout.PropertyField(settings.FindProperty("enableCompression"), new GUIContent("Enable File Compression", "Toggle the save file compression feature."));

                if (settings.FindProperty("enableCompression").boolValue != previousEnableCompression && previousEnableCompression != null)
                {
                    if (settings.FindProperty("enableCompression").boolValue == true)
                    {
                        OnSaveFileChanges(settings, obfuscationChange: true);
                    }
                    else if (settings.FindProperty("enableCompression").boolValue == false)
                    {
                        OnSaveFileChanges(settings, obfuscationChange: true);
                    }
                }
            }
            EditorGUILayout.Space(10);
        }

        private static void OnUpdateSaveSettings(SerializedObject settings)
        {
            DrawLabelOnly("Save Settings");
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.IntSlider(settings.FindProperty("numberOfSaveFiles"), 1, 100, new GUIContent("Number of Save Files", "Specify the number of save files available."));
            EditorGUILayout.EndHorizontal();

            if (settings.FindProperty("numberOfSaveFiles").intValue != previousNumberOfSaveFiles && previousNumberOfSaveFiles != null)
            {
                if (settings.FindProperty("storageType").enumValueIndex == 0)
                {
                    OnSaveFileChanges(settings);
                }
            }

            EditorGUILayout.PropertyField(settings.FindProperty("enableAutoSave"), new GUIContent("Enable Auto-Save", "Toggle the auto-save feature."));
            if (settings.FindProperty("enableAutoSave").boolValue == true)
            {
                EditorGUILayout.PropertyField(settings.FindProperty("isolateAutoSaveFile"), new GUIContent("Isolate Auto-Save File", "If True, auto-save data will be written to a distinct file."));
                EditorGUILayout.IntSlider(settings.FindProperty("autoSaveInterval"), 0, 60000, new GUIContent("Auto-Save Interval", "Specify the interval in milliseconds at which the game will auto-save. To disable auto-save from triggering on a set cadence, set this value to 0. [1000 = 1 second]"));

                if (settings.FindProperty("isolateAutoSaveFile").boolValue != previousIsolateAutoSave && previousIsolateAutoSave != null)
                {
                    if (settings.FindProperty("storageType").enumValueIndex == 0)
                    {
                        OnSaveFileChanges(settings);
                    }
                }
            }

            if (settings.FindProperty("enableAutoSave").boolValue != previousEnableAutoSave && previousEnableAutoSave != null)
            {
                if (settings.FindProperty("storageType").enumValueIndex == 0)
                {
                    OnIsolateAutoSaveFileChanges(settings);
                }
            }
        }

        private static void OnUpdateStorageType(SerializedObject settings)
        {
            if (settings.FindProperty("storageType").enumValueIndex != previousStorageIntegrationEnumIndex && previousStorageIntegrationEnumIndex != null)
            {
                if (settings.FindProperty("storageType").enumValueIndex == 0)
                {
                    FileUtils.RegenerateSaveFiles(VaultProjectSettings.GetOrCreateSettings());
                } 
            }
        }

        private static bool CanVerifyDatabaseConnection(SerializedObject settings)
        {
            if (settings.FindProperty("connectionString").stringValue != "")
            {
                if (settings.FindProperty("tableName").stringValue != "")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
    #endif
}

