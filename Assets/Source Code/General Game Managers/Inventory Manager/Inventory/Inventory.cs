namespace Items
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using VDM;
    using static UnityEngine.Rendering.DebugUI;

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
            InventoryVault.PopulateInventory(inventory, inventorySize);
        }

        /* Get Full Inventory. */
        public List<Item> GetAllInventoryItems()
        {
            return inventory;
        }

        /* Add an Item to Inventory. Respond with success/failure. */
        public (bool, Item) AddInventoryItem(string name, int quantity = 1)
        {
            /* Sanitize item name. */
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();

            /* Verify item is legitimate. */
            if (!ItemDatabase.VerifyDatabaseItemExists(name)) { return (false, null); }

            /* Get the items metadata. */
            Item item = new Item(name, 0);

            /* Check if we can even hold the item. */
            List<(int, int)> availableInventorySlots = new List<(int, int)>();
            if (!IsInventorySpaceAvailable(item, out availableInventorySlots, quantity)) { return (false, item); }

            /* Initialize a response and assume failure initially. */
            (bool, Item) response = (false, item);

            /* Increase quantity of slot(s) where defined by IsInventorySpaceAvailable function. */
            IncreaseItemQuantity(availableInventorySlots, item.name);
            response = (true, item);

            /* Commit change to save data. */
            InventoryVault.PersistInventory(inventory, inventorySize);
            return response;
        }

        private void IncreaseItemQuantity(List<(int, int)> availableInventorySlots, string itemName)
        {
            /* Iterate each available slot. */
            foreach ((int, int) value in availableInventorySlots)
            {

                /* Check if inventory slot is empty. */
                if (inventory[value.Item1] == null)
                {
                    /* Initialize the Inventory slot. */
                    inventory[value.Item1] = new Item(itemName, 0);
                }

                /* Increase the stack amount by the quantity assigned to the slot when checking for available space. */
                inventory[value.Item1].quantity += value.Item2;
            }
        }

        // REVIEW INVENTORY REMOVAL CODE WHEN I START WORKING ON IT, HAS NOT BEEN READJUSTED.

        /* Remove an Item. Respond with (success/failure, item removed). */
        //public (bool, Item) RemoveInventoryItem(string name, int index, int quantity = 1)
        //{
        //    name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();
        //    if (!ItemDatabase.VerifyDatabaseItemExists(name)) { return (false, null); }
        //    Item item = new Item(name, quantity);
        //    (bool, int) results = ItemExistsInInventory(item);
        //    if (results.Item1)
        //    {
        //        if (item.definition.stackable)
        //        {
        //            DecreaseItemQuantity(results.Item2, quantity);
        //        }
        //        else
        //        {
        //            inventory[index] = null;
        //            InventoryVault.PersistInventory(inventory, inventorySize);
        //            return (true, item);
        //        }
        //    }
        //    else
        //    {
        //        InventoryVault.PersistInventory(inventory, inventorySize);
        //        return (false, item);
        //    }
        //    InventoryVault.PersistInventory(inventory, inventorySize);
        //    return (false, item);
        //}

        //private void DecreaseItemQuantity(int itemIndex, int quantity = 1)
        //{
        //    for (int i = 0; i < quantity; i++)
        //    {
        //        inventory[itemIndex].quantity -= 1;
        //    }

            /* Disregarding stack limites for now. */
            //if (item.quantity > 0)
            //{
            //    item.quantity -= quantity;
            //    if (item.quantity <= 0)
            //    {
            //        inventory.Remove(item);
            //    }
            //}
            //else
            //{
            //    inventory.Remove(item);
            //}
        //}

        /* Get Inventory Item by the Index at which it is in the Inventory. */
        public Item GetInventoryItemByInventoryIndex(int index)
        {
            if (inventory[index] == null) { return null; }
            string title = inventory[index].name;
            if (title != null)
            {
                if (ItemDatabase.VerifyDatabaseItemExists(title))
                {
                    return inventory[index];
                }
            }
            return null;
        }

        public bool IsInventoryResourcesAvailable(Item item, out List<(int, int)> availableInventorySlots, int quantity = 1)
        {
            //TODO: the removal equivelant of IsInventorySpaceAvailable
            availableInventorySlots = null;
            return true;
        }

        /* Check if Inventory Limit is Met. Return available/not-available and out's a list of slots with stack room and the amount of stack room + empty slots. */
        public bool IsInventorySpaceAvailable(Item item, out List<(int, int)> availableInventorySlots, int quantity = 1)
        {
            /* Create a copy of quantity to decrement with. */
            int calculatedQuantity = quantity;

            /* Initialize a list to keep track of inventory slot indices that have room for resources. */
            availableInventorySlots = new List<(int, int)>();

            /* Gather all items of type and combine stack counts, if stackable. */
            if (item.definition.stackable)
            {

                /* Iterate each inventory slot. */
                for (int index = 0; index < inventory.Count; index++)
                {
                    /* null (no item in inventory slot) check. */
                    if (inventory[index] == null) { continue; }

                    /* If the inventory item name is a match to what we are picking up. */
                    if (item.name == inventory[index].name)
                    {
                        /* Count space availablity only when the stack is not full. */
                        if (inventory[index].quantity < inventory[index].definition.maximumStackAmount)
                        {

                            /* Get number of items that could be added to the current stack. */
                            int currentIndexStackAvailability = inventory[index].definition.maximumStackAmount - inventory[index].quantity;

                            /* If the quantity to add is greater than or equal to the available stack space. */
                            if (calculatedQuantity >= currentIndexStackAvailability)
                            {
                                /* Record the index at which space is available and max the stack. */
                                availableInventorySlots.Add((index, currentIndexStackAvailability));

                                /* Remove that amount from our remaining quantity to add. */
                                calculatedQuantity -= currentIndexStackAvailability;
                            }
                            /* If the stack will not be full afterwards, just assign the current calculated quantity.*/
                            else
                            {
                                /* Record the index at which space is available and max the stack and return. */
                                availableInventorySlots.Add((index, calculatedQuantity));
                                return true;
                            }
                        }
                    }
                }

                /* Continue to check for spill-over slots. */

                /* Now we need to check if there are slots available for spill-over. */
                foreach (int availableInventorySlotIndex in FindAllEmptyInventoryIndices()) {

                    /* Record the slot and decrement the quantity we are trying to add. */
                    availableInventorySlots.Add((availableInventorySlotIndex, calculatedQuantity > item.definition.maximumStackAmount ? item.definition.maximumStackAmount : calculatedQuantity));

                    /* Subtract from the quantity what was allocated to the current slot. */
                    calculatedQuantity -= calculatedQuantity > item.definition.maximumStackAmount ? item.definition.maximumStackAmount : calculatedQuantity;

                    /* If remainder is LTE 0, there is enough space for the item(s). */
                    if (calculatedQuantity <= 0)
                    {
                        return true;
                    }

                    /* Otherwise, keep iterating. */
                }

                /* Return false because there is not enough spill-over space. */
                return false;
            }
            /* Otherwise, just see if there is a slot available. [Non-stackable / Assume quantity is 1] */
            else
            {
                /* Check for an empty. */
                int index = FindEmptyInventoryIndex();

                /* If no empty spaces, return failure. */
                if (index == -1)
                {
                    return false;
                }

                /*  Otherwise add the sole index to the list of available slots. */
                else
                {
                    availableInventorySlots.Add((index, 1));
                    return true;
                }
            }
        }

        /* Check if Item is in Inventory already. Return success/failure and inventory index of existing item. */
        public (bool, int) ItemExistsInInventory(Item item)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i] == null) { continue; }
                if (inventory[i].name == item.name)
                {
                    return (true, i);
                }
            }
            return (false, -1);
        }

        /* Find First Available Slot. Return -1 of no slots available. */
        public int FindEmptyInventoryIndex()
        {
            for (int index = 0; index < inventory.Count; index++)
            {
                if (inventory[index] == null)
                {
                    return index;
                }
            }
            return -1;
        }

        /* Find All Available Slots. Resturns list of available inventory indices. */
        public List<int> FindAllEmptyInventoryIndices()
        {
            List<int> available = new List<int>();
            for (int index = 0; index < inventory.Count; index++)
            {
                if (inventory[index] == null)
                {
                    available.Add(index);
                }
            }
            return available;
        }

    }
}