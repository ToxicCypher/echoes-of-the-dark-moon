namespace VDM.Parameters
{
    using System.Collections.Generic;
    using System.IO;
    using UnityEngine;
    using UnityEditor;
    using VDM.Settings;

    public static class VaultParameters
    {
        /* Vault General Color Scheming */
        public static readonly Color VAULT_EDITOR_COLOR_NEUTRAL = Color.gray;
        public static readonly Color VAULT_EDITOR_COLOR_SUCCESS = new Color(0.0f, 1.2f, 0.6f, 1.0f);
        public static readonly Color VAULT_EDITOR_COLOR_SUCCESS_2 = new Color(0.0f, 1.2f, 0.6f, 1.8f);
        public static readonly Color VAULT_EDITOR_COLOR_WARNING = new Color(1.0f, 0.92f, 0.016f, 2.0f);
        public static readonly Color VAULT_EDITOR_COLOR_WARNING_2 = new Color(1.0f, 0.92f, 0.016f, 1.8f);
        public static readonly Color VAULT_EDITOR_COLOR_ERROR = new Color(1.2f, 0.0f, 0.4f, 1.0f);
        public static readonly Color VAULT_EDITOR_COLOR_ERROR_2 = new Color(1.2f, 0.0f, 0.1f, 1.8f);
        public static readonly Color VAULT_EDITOR_COLOR_ERROR_3 = new Color(1.2f, 0.0f, 0.1f, 2.4f);
        public static readonly Color VAULT_EDITOR_COLOR_INFO = new Color(1.0f, 1.0f, 1.0f, 1.5f);
        public static readonly Color VAULT_EDITOR_COLOR_INFO_2 = new Color(1.0f, 1.0f, 1.0f, 2.3f);
        public static readonly Color VAULT_EDITOR_NORMAL_TEXT_COLOR = new Color(1, 1, 1, 0.8f);
        public static readonly Color VAULT_EDITOR_HOVER_TEXT_COLOR = Color.white;
        public static readonly Color VAULT_ENTITY_EDITOR_DEFAULT_COLOR = Color.gray;
        public static readonly Color VAULT_ENTITY_EDITOR_SUBNODE_COLOR = new Color(0.35f, 0.35f, 0.35f, 1.0f);
        public static readonly Color VAULT_ENTITY_EDITOR_BACKGROUND_COLOR = new Color(0.5f, 0.5f, 0.5f, 1.0f);

        /* Save File Pathing */
        public static readonly string PATH_TO_SAVE_FILES = Path.Combine(Application.persistentDataPath, "Data");
        public static readonly string PATH_TO_SAVE_FILE_BACKUP = Path.Combine(Application.persistentDataPath, "Data", "Backup");
        public static readonly string TEMPORARY_SAVE_FILE_PATH = Path.Combine(Application.persistentDataPath, "Data", "Temporary");

        /* Connection Button Constants */
        public static readonly string TEST_CONNECTION_BUTTON_TEXT_INITIAL = "Test Connection";
        public static readonly string TEST_CONNECTION_BUTTON_TEXT_SUCCESS = "Connection Verified";
        public static readonly string TEST_CONNECTION_BUTTON_TEXT_FAILURE = "Connection Unavailable";

        /* Vault Configuration File Pathing */
        public static readonly string PATH_TO_VAULT_CONFIG_DIRECTORY = Path.Combine(Application.persistentDataPath, "VDM");
        public static readonly string PATH_TO_VAULT_IDENTITY_FILE = Path.Combine(Application.persistentDataPath, "VDM", "identity.vault");

        /* Vault Enviromnet File Pathing */
        public static readonly string PATH_TO_VAULT_ENVIRONMENT_FILE = Path.Combine(Application.persistentDataPath, "VDM", "environment.vault");

        /* Vault Entity Editor Variables */
        public static readonly string PATH_TO_VAULT_ENTITY_EDITOR_NODE_CONFIG_FILE = Path.Combine(Application.persistentDataPath, "VDM", "node_config.vault");

#if UNITY_EDITOR
        public static readonly string MATH_FONT_ICONS_PATH = "Packages/com.toxiccyphergames.vdm/Editor/Vault Entity Editor/Vault Entity Editor Nodes/Content/Fonts/PixelSplitter-Bold.ttf";
        public static readonly string HEYDINGS_FONT_PATH = "Packages/com.toxiccyphergames.vdm/Editor/Vault Entity Editor/Vault Entity Editor Nodes/Content/Fonts/heydings_icons.ttf";
#endif

        /* DataEntity Relative Path */
        public static readonly string PATH_TO_DATA_ENTITY_CLASS = $"Packages/com.toxiccyphergames.vdm/Runtime/Data/DataEntity.cs";

        /* Vault Entity Editor Configuration Export Variables */
        public static readonly string VAULT_ENTITY_EDITOR_NODE_CONFIGURATION_EXPORT_TITLE = $"{Application.companyName}_{Application.productName}_VNC_Export";
        public static readonly string VAULT_ENTITY_EDITOR_NODE_CONFIGURATION_FILE_EXTENSION = ".vault";

        /* Vault Entity Editor Validation Check Variables */
        public static readonly List<string> CSHARP_RESERVED_WORDS = new List<string>()
        {
            // Access Modifiers
            "public", "private", "protected", "internal",
            
            // Types
            "bool", "byte", "sbyte", "char", "decimal", "double", "float",
            "int", "uint", "long", "ulong", "object", "short", "ushort",
            "string", "void",
            
            // Control Statements
            "if", "else", "switch", "case", "do", "while", "for", "foreach",
            "in", "break", "continue", "goto", "return", "throw",
            "try", "catch", "finally",
            
            // Exception Handling
            "try", "catch", "finally", "throw",
            
            // Classes, Structs, and Interfaces
            "class", "struct", "interface", "enum", "delegate",
            
            // Modifiers
            "abstract", "const", "event", "extern", "override", "readonly",
            "sealed", "static", "unsafe", "virtual", "volatile",
            
            // Other Statements
            "checked", "unchecked", "default", "lock", "sizeof", "typeof",
            "using",
                                                
            // Other
            "as", "is", "ref", "out", "params", "typeof", "sizeof",
            "stackalloc", "unsafe", "fixed", "implicit", "explicit", "new",
            
            // Namespace and Assembly
            "namespace", "using"
        };


        /* Create Table Statements */
        public static readonly List<string> CREATE_TABLE_STATEMENTS = new List<string>() {
            $@"
                CREATE TABLE __TABLE__ (
                    id VARCHAR(MAX),
                    indice INT,
                    data VARCHAR(MAX),
                );",
            $@"
                CREATE TABLE __TABLE__ (
                    id VARCHAR,
                    indice INT,
                    data VARCHAR
                );",
            $@"
                CREATE TABLE __TABLE__ (
                    id VARCHAR,
                    indice INTEGER,
                    data VARCHAR,
                );",
            $@"
                CREATE TABLE __TABLE__ (
                    id TEXT,
                    indice INT,
                    data TEXT
                );",
            $@"
                CREATE TABLE __TABLE__ (
                    id TEXT,
                    indice INTEGER,
                    data TEXT
                );"
        };

        public static string DATA_ENTITY_CLASS_TEMPLATE = @$"
namespace VDM
{{
    using System.Collections.Generic;
    using UnityEngine;

    [System.Serializable]
    public class DataEntity
    {{

        /* Class Attributes */
        {0}

        //TODO
    }}
}}";
    }
}