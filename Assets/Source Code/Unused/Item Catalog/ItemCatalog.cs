using System.Collections.Generic;
using UnityEngine;

/* This scriptable object should be used to define the content of a shop, or potention contents of a chest, etc. */

[CreateAssetMenu(fileName = "Item Catalog", menuName = "Inventory/Item Catalog")]
public class ItemCatalog : ScriptableObject
{

    [Header("Item Catalog")]
    [Tooltip("All items that are by default available in this catalog. May be a shop or some other method of getting items.")]
    [SerializeField] private List<ItemDefinition> catalog;

    public List<ItemDefinition> GetItems()
    {
        return catalog; 
    }

    public ItemDefinition GetItemByName(string title)
    {
        foreach (ItemDefinition item in catalog)
        {
            if (item.name == title)
            {
                return item;
            }
        }
        return null;
    }
}