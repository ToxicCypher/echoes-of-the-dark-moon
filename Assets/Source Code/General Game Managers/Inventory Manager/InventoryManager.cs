using System.Collections.Generic;
using UnityEngine;
using VDM;

public class InventoryManager : MonoBehaviour
{

    private Inventory inventory;

    private void Awake()
    {
        inventory = PopulateInventory();
    }

    private void Update()
    {

    }

    private Inventory PopulateInventory()
    {
        /* Retrieve Item Definitions from Database. */
        List<ItemDefinition> items = new List<ItemDefinition>();
        foreach (string title in Vault.Data().inventory.Keys)
        {
            items.Add(ItemDatabase.GetItemDefinition(title));
        }
        return new Inventory(items);
    }

    public Inventory GetInventory()
    {
        return inventory; 
    }
}
