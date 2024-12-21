namespace Items
{

    using UnityEngine;
    using System.IO;
    using System.Text.RegularExpressions;

    /*
     This class provides accessibility to ItemMetadata objects by name.
     */

    public static class ItemDatabase
    {

        /* Retrieve ItemMetadata from Database by name */
        public static ItemMetadata GetItemDatabaseRecord(string title)
        {
            ItemMetadata candidate = Resources.Load<ItemMetadata>($"Item Database/Items/{title}/{title}");
            if (candidate == null) { return null; }
            if (candidate.name == title)
            {
                ItemMetadata instance = ScriptableObject.CreateInstance<ItemMetadata>();
                instance.name = candidate.name;
                instance.prefab = candidate.prefab;
                instance.icon = candidate.icon;
                instance.type = candidate.type;
                instance.price = candidate.price;
                instance.description = candidate.description;
                instance.stackable = candidate.stackable;
                instance.maximumStackAmount = candidate.maximumStackAmount;
                return instance;
            }
            return null;
        }

        /* Check if Scriptable Object Item Metadata Exists in Resources. */
        public static bool VerifyDatabaseItemExists(string title)
        {
            string path = Path.Combine(Application.dataPath, "Resources", "Item Database", "Items", title, $"{title}.asset");
            return File.Exists(path);
        }
    }
}