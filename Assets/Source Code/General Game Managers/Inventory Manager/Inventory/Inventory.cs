using System.Collections.Generic;
using VDM;

/* This needs to handle quantity. */
/* Should inventory just be strings and all items will be access directly from the Database by string? I don't think the inventory needs to be loaded in at 
 * all times. */

public class Inventory
{

    private List<ItemDefinition> inventory;
     
    public Inventory()
    {
        /* Initialize Inventory from Save Data. */
        this.inventory = new List<ItemDefinition>();
        PopulateInventory();
    }

    /* Retrieve Item Definitions from Database. */
    private void PopulateInventory()
    {
        foreach (string title in Vault.Data().inventory.Keys)
        {
            inventory.Add(ItemDatabase.GetItemDatabaseRecord(title));
        }
    }

    /* Get Full Inventory. */
    public List<ItemDefinition> GetInventoryRecords()
    {
        return inventory; 
    }

    /* Add an Item to Inventory. */
    public void AddInventoryItem(ItemDefinition item)
    {
        inventory.Add(item);
    }

    /* Remove an Inventory Item */
    public void RemoveInventoryItem(ItemDefinition item)
    {
        inventory.Remove(item);
    }

    /* Get Inventory Item by Name (Not Database). */
    public ItemDefinition GetInventoryItemRecord(string title)
    {
        ItemDefinition item = ItemDatabase.GetItemDatabaseRecord(title);
        if (inventory.Contains(item))
        {
            return item;
        }
        return null;
    }
}