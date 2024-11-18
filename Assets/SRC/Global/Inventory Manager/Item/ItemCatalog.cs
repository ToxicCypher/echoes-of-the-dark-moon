using System.Collections.Generic;
using UnityEngine;
using VDM;

/* 
 * There should only be one of this SO. 
 * This SO is used to bundle all possible Items together.
 */

[CreateAssetMenu(fileName = "Item Catalog", menuName = "Inventory/Item Catalog")]
public class ItemCatalog : ScriptableObject
{

    [Header("Item Catalog")]
    [Tooltip("All items that are available to be used during gameplay. Supply all planned items to this list, regardless of being unlocked or not.")]
    [SerializeField] private List<ItemDefinition> catalog;

    public List<ItemDefinition> GetItems()
    {
        return catalog; 
    }

    public List<ItemDefinition> GetLockedItems()
    {
        List<string> unlockedItems = Vault.Data().unlockedItems;
        List<ItemDefinition> unavailable = new List<ItemDefinition>();
        foreach (ItemDefinition item in catalog)
        {
            if (!unlockedItems.Contains(item.name))
            {
                unavailable.Add(item);
            }
        }
        return unavailable;
    }

    public List<ItemDefinition> GetUnlockedItems()
    {
        List<string> unlockedItems = Vault.Data().unlockedItems;
        List<ItemDefinition> available = new List<ItemDefinition>();
        foreach (ItemDefinition item in catalog) {
            if (unlockedItems.Contains(item.name)) {
                available.Add(item);
            }
        }
        return available;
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

    public void UnlockItemByName(string title)
    {
        foreach (ItemDefinition item in catalog)
        {
            if (item.name == title)
            {
                if (Vault.Data().unlockedItems.Contains(item.name)) 
                {
                    throw new System.Exception($"Item {title} is already unlocked.");
                }
                else
                {
                    Vault.Data().unlockedItems.Add(title);
                }
            }
        }
        throw new System.Exception($"Item {title} does not exist in the catalog that is provided to the InventoryManager.");
    }

    public void LockItemByName(string title)
    {
        foreach (ItemDefinition item in catalog)
        {
            if (item.name == title)
            {
                if (!Vault.Data().unlockedItems.Contains(item.name))
                {
                    throw new System.Exception($"Item {title} is already locked.");
                }
                else
                {
                    Vault.Data().unlockedItems.Remove(title);
                }
            }
        }
        throw new System.Exception($"Item {title} does not exist in the catalog that is provided to the InventoryManager.");
    }
}