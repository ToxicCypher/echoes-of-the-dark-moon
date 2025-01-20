namespace TCG.Items
{

    using UnityEngine;

    public class ItemDatabaseManager: MonoBehaviour
    {

        [Header("Configuration")]
        [Tooltip("A list of ItemMetadata objects that can appear in-game.")]
        [SerializeField] private ItemCatalog catalog;

        /* Retrieve ItemMetadata from Database by name */
        public ItemMetadata GetItemDatabaseRecord(string title)
        {
            ItemMetadata candidate = catalog.GetItemByName(title);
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
    }
}