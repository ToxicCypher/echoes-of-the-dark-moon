namespace Items
{
    using System.Collections.Generic;
    using VDM;

    /* Will need to add checks for exceeding the maximum stack amount when adding inventory items. + inventory size checks. */
    /* Will need to add checks for going negative when removing inventory items. + inventory size checks. */
    /* Will need to monitor inventory size and take size into account when adding/removing items. */
    /* Not doing it yet but will need to create another Item when a stack is reached. */

    public class Inventory
    {

        private List<Item> inventory;
        private int inventorySize = 25;

        public Inventory()
        {
            /* Initialize Inventory from Save Data. */
            inventory = new List<Item>();
            PopulateInventory();
        }

        /* Retrieve Item Metadatas from Database. */
        private void PopulateInventory()
        {
            foreach (string title in Vault.Data().inventory.Keys)
            {
                inventory.Add(new Item(title, Vault.Data().inventory[title]));
            }
        }

        private void PersistInventory()
        {
            foreach (Item item in inventory)
            {
                if (Vault.Data().inventory.ContainsKey(item.name))
                {
                    Vault.Data().inventory[item.name] = item.quantity;
                }
                else
                {
                    Vault.Data().inventory.Add(item.name, item.quantity);
                }
            }
        }

        /* Get Full Inventory. */
        public List<Item> GetAllInventoryItems()
        {
            return inventory;
        }

        /* Add an Item to Inventory. Respond with success/failure. */
        public bool AddInventoryItem(Item item, int quantity = 1)
        {
            if (IsInventoryFull()) { return false; }
            if (ItemExistsInInventory(item))
            {
                if (item.definition.stackable)
                {
                    IncreaseItemQuantity(item, quantity);
                }
                else
                {
                    inventory.Add(item);
                }
            }
            else
            {
                inventory.Add(item);
            }
            PersistInventory();
            return true;
        }

        /* Remove an Item. Respond with (success/failure, item removed). */
        public (bool, Item) RemoveInventoryItem(Item item, int quantity = 1)
        {
            if (ItemExistsInInventory(item))
            {
                if (item.definition.stackable)
                {
                    DecreaseItemQuantity(item, quantity);
                }
                else
                {
                    PersistInventory();
                    return (inventory.Remove(item), item);
                }
            }
            else
            {
                PersistInventory();
                return (false, item);
            }
            PersistInventory();
            return (true, item);
        }

        public void IncreaseItemQuantity(Item item, int quantity = 1)
        {

            //move item quantity logic here.
            //if (item.definition.stackable)
            //{
            //    if (item.definition.maximumStackAmount > item.quantity)
            //    {
            //        item.quantity += quantity;
            //        if (item.quantity > item.definition.maximumStackAmount)
            //        {
            //            inventory.Add(item);
            //        }
            //    }
            //}
            //else
            //{
            //    inventory.Add(item);
            //}
        }

        public void DecreaseItemQuantity(Item item, int quantity = 1)
        {
            //move item quantity logic here.
            //if (item.definition.stackable)
            //{
            //    if (item.quantity > 0)
            //    {
            //        item.quantity -= quantity;
            //        if (item.quantity <= 0)
            //        {
            //            inventory.Remove(item);
            //        }
            //    }
            //    else
            //    {
            //        inventory.Remove(item);
            //    }
            //}
            //else
            //{
            //    inventory.Remove(item);
            //}
        }

        /* Get Inventory Item by Name from Inventory (Not Database). */
        public Item GetInventoryItem(string title)
        {
            if (ItemDatabase.VerifyDatabaseItemExists(title))
            {
                foreach (Item item in inventory)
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

        /* Check if Item is in Inventory already. */
        public bool ItemExistsInInventory(Item item)
        {
            if (inventory.Contains(item))
            {
                return true;
            }
            return false;
        }
    }
}