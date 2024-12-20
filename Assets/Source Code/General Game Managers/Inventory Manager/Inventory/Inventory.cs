using System.Collections.Generic;
using VDM;

/* Will need to add checks for exceeding the maximum stack amount when adding inventory items. + inventory size checks. */
/* Will need to add checks for going negative when removing inventory items. + inventory size checks. */
/* Will need to monitor inventory size and take size into account when adding/removing items. */
/* Not doing it yet but will need to create another ITemDefinition when a stack is reached. */

public class Inventory
{

    private List<ItemDetail> inventory;
    private int inventorySize = 25;
     
    public Inventory()
    {
        /* Initialize Inventory from Save Data. */
        this.inventory = new List<ItemDetail>();
        PopulateInventory();
    }

    /* Retrieve Item Definitions from Database. */
    private void PopulateInventory()
    {
        foreach (string title in Vault.Data().inventory.Keys)
        {
            inventory.Add(new ItemDetail(title, Vault.Data().inventory[title]));
        }
    }

    /* Get Full Inventory. */
    public List<ItemDetail> GetAllInventoryItems()
    {
        return inventory; 
    }

    /* Add an Item to Inventory. */
    public void AddInventoryItem(ItemDetail item, int quantity = 1)
    {
        if (item.definition.stackable)
        {
            if (item.definition.maximumStackAmount > item.quantity)
            {
                item.quantity += quantity;
                if (item.quantity > item.definition.maximumStackAmount)
                {
                    inventory.Add(item);
                }
            }
        }
        else
        {
            inventory.Add(item);
        }
    }

    /* Remove an Item */
    public void RemoveInventoryItem(ItemDetail item, int quantity = 1)
    {
        if (item.definition.stackable)
        {
            if (item.quantity > 0)
            {
                item.quantity -= quantity;
                if (item.quantity <= 0)
                {
                    inventory.Remove(item);
                }
            }
            else
            {
                inventory.Remove(item);
            }
        }
        else
        {
            inventory.Remove(item);
        }
    }

    public void IncreaseItemQuantity()
    {
        //move item quantity logic here.
    }

    public void DecreaseItemQuantity()
    {
        //move item quantity logic here.
    }

    /* Get Inventory Item by Name from Inventory (Not Database). */
    public ItemDetail GetInventoryItem(string title)
    {
        if (ItemDatabase.VerifyDatabaseItemExists(title))
        {
            foreach (ItemDetail item in inventory)
            {
                if (item.name == title)
                {
                    return item;
                }
            }
        }
        return null;
    }

    /* Check if Inventory Limit is Met. */
    public bool IsInventoryFull()
    {
        if (inventory.Count < inventorySize)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}