namespace TCG.Items
{

    using System.Collections.Generic;
    using UnityEngine;

    /* This scriptable object should be used to define the content of a shop, or potention contents of a chest, etc. */

    [CreateAssetMenu(fileName = "Item Catalog", menuName = "Inventory/Item Catalog")]
    public class ItemCatalog : ScriptableObject
    {

        [Header("Item Catalog")]
        [Tooltip("All items that are by default available in this catalog. May be a shop or some other method of getting items.")]
        [SerializeField] private List<ItemMetadata> catalog;

        public List<ItemMetadata> GetItems()
        {
            return catalog;
        }

        public ItemMetadata GetItemByName(string title)
        {
            foreach (ItemMetadata item in catalog)
            {
                if (item.name == title)
                {
                    return item;
                }
            }
            return null;
        }
    } 
}