namespace TCG.Items
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using UnityEngine;

    public class InventoryManager : MonoBehaviour
    {
        /* Actual Inventory. */
        private List<Item> inventory;

        /* Inventory size related inventory constants. */
        private const int INVENTORY_SIZE = 25;
        private const int INVENTORY_MAX_INDEX = INVENTORY_SIZE - 1;

        /* Inventory Manager delegates. */
        public Action onInventoryUpdate;

        /* Initialize Inventory. */
        private void Awake()
        {
            inventory = new List<Item>();
            InventoryVault.PopulateInventory(inventory, INVENTORY_SIZE);
        }

        /* Get Full Inventory. */
        public List<Item> GetAllInventoryItems()
        {
            return inventory;
        }

        /* Switch inventory slots from one index to another. Respond with success/failure. */
        public bool SwapInventoryItems(int toIndex, int fromIndex)
        {
            /* If either index is out of lower bounds, return swap failure. */
            if (toIndex < 0 || fromIndex < 0)
            {
                return false;
            }

            /* If either index is out of upper bounds, return swap failure. */
            if (toIndex > INVENTORY_MAX_INDEX  || fromIndex > INVENTORY_MAX_INDEX)
            {
                return false;
            }
            
            /* Initialize response boolean. Assume failure. */
            bool response = false;

            /* If To and From indices are the same, just return success because there is nothing to do. */
            if (toIndex == fromIndex)
            {
                response = true;
            }

            /* Pull items from inventory at each indice. */
            Item toItem = GetInventoryItemByInventoryIndex(toIndex);
            Item fromItem = GetInventoryItemByInventoryIndex(fromIndex);

            /* If To and From items are null, just return success because there is nothing to do. */
            if (toItem == null || fromItem == null)
            {
                response = true;
            }

            /* Insert each item in eachothers place. */
            inventory[toIndex] = fromItem;
            inventory[fromIndex] = toItem;

            /* Invoke inventory change delegate. */
            onInventoryUpdate?.Invoke();

            /* Commit change to save data. */
            InventoryVault.PersistInventory(inventory, INVENTORY_SIZE);
            return response;        
        }

        /* Add an Item to Inventory. Respond with success/failure and remainder. */
        public (bool, Item, int) AddInventoryItem(string name, int quantity = 1)
        {
            /* Sanitize item name. */
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();

            /* Get the items metadata. */
            Item item = new Item(name, 0);

            /* Initialize out variables to hold available slots and remainder. */
            int remainder = 0;
            List<(int, int)> availableInventorySlots = new List<(int, int)>();

            /* Check if we can even hold the item. */
            if (!IsInventorySpaceAvailable(item, out availableInventorySlots, out remainder, quantity)) { return (false, item, remainder); }

            /* Initialize a response and assume failure initially. */
            (bool, Item, int) response = (false, item, remainder);

            /* Increase quantity of slot(s) where defined by IsInventorySpaceAvailable function. */
            IncreaseItemQuantity(availableInventorySlots, item.name);
            response = (true, item, remainder);

            /* Invoke inventory change delegate. */
            onInventoryUpdate?.Invoke();

            /* Commit change to save data. */
            InventoryVault.PersistInventory(inventory, INVENTORY_SIZE);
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

        /* Remove an Item. Respond with (success/failure, item removed). */
        public (bool, Item) RemoveInventoryItem(string name, int quantity = 1)
        {
            /* Sanitize item name. */
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();

            /* Get the items metadata. */
            Item item = new Item(name, 0);

            /* Check if we have enough of the speicifed resource for the transaction/removal. */
            List<(int, int)> populatedInventorySlots = new List<(int, int)>();
            if (!IsInventoryPopulationAvailable(item, out populatedInventorySlots)) { return (false, item); }

            /* Initialize a response and assume failure initially. */
            (bool, Item) response = (false, item);

            /* Decrease quantity of slot(s) where defined by IsInventoryPopulationAvailable function. */
            DecreaseItemQuantity(populatedInventorySlots);
            response = (true, item);

            /* Invoke inventory change delegate. */
            onInventoryUpdate?.Invoke();

            /* Commit change to save data. */
            InventoryVault.PersistInventory(inventory, INVENTORY_SIZE);
            return response;
        }

        private void DecreaseItemQuantity(List<(int, int)> populatedInventorySlots)
        {
            /* Iterate each populated slot. */
            foreach ((int, int) value in populatedInventorySlots)
            {

                /* Decrease the stack amount by the quantity assigned to the slot when checking for available resources. */
                inventory[value.Item1].quantity -= value.Item2;

                /* If stack is depleted, remove the entry from the inventory. */
                if (inventory[value.Item1].quantity <= 0)
                {
                    inventory[value.Item1] = null;
                }
            }
        }

        public bool IsInventoryPopulationAvailable(Item item, out List<(int, int)> populatedInventorySlots, int quantity = 1)
        {
            /* Create a copy of quantity to decrement with. */
            int remainingQuantity = quantity;

            /* Get inventory slots with the same item being removed. */
            List<int> relatedInventorySlots = FindAllRelatedInventoryIndices(item);

            /* Initialize list to keep track of inventory slots that are populated along with their counts. */
            populatedInventorySlots = new List<(int, int)>();

            /* Iterate each related inventory slot. */
            foreach (int index in  relatedInventorySlots)
            {
                /* Calculate how much quantity this particular index should have removed from it. */
                int quantityToRemove = inventory[index].quantity < remainingQuantity ? inventory[index].quantity : inventory[index].quantity - remainingQuantity;
                
                /* Record the index and the quantity to remove. */
                populatedInventorySlots.Add((index, quantityToRemove));

                /* Decrement the remaining quantity to remove. */
                remainingQuantity -= quantityToRemove;

                /* Per iteration, check if we have completed the speculated removal successfully. */
                if (remainingQuantity <= 0)
                {
                    return true;
                }
            }

            /* If we made it here, there is not enough resources to remove for the current transaction. */
            return false;
        }

        /* Check if Inventory Limit is Met. Return available/not-available and out's a list of slots with stack room and the amount of stack room + empty slots. */
        public bool IsInventorySpaceAvailable(Item item, out List<(int, int)> availableInventorySlots, out int remainder, int quantity = 1)
        {
            /* Create a copy of quantity to decrement with. */
            int calculatedQuantity = quantity;

            /* Initialize the remainder count to 0. */
            remainder = 0;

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
                foreach (int availableInventorySlotIndex in FindAllEmptyInventoryIndices())
                {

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

                /* By the time we get here, if the quantity has not reduced at all, there is absolutely no space available so return false. */

                if (calculatedQuantity == quantity)
                {
                    return false;
                }
                else
                {
                    /* If we made it here, set the remainder. before returning. */
                    remainder = calculatedQuantity;

                    /* Return true because there is not enough spill-over space. but we will leave the remainder on the ground after pickup. */
                    return true;
                }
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

        /* Find All Inventory Slots Containing Related Resources. Resturns list of related inventory indices. */
        public List<int> FindAllRelatedInventoryIndices(Item item)
        {
            List<int> related = new List<int>();
            for (int index = 0; index < inventory.Count; index++)
            {
                if (inventory[index] == null) { continue; }
                if (inventory[index].name == item.name)
                {
                    related.Add(index);
                }
            }
            return related;
        }

        /* Get Inventory Item by the Index at which it is in the Inventory. */
        public Item GetInventoryItemByInventoryIndex(int index)
        {
            if (inventory[index] == null) { return null; }
            string title = inventory[index].name;
            if (title != null)
            {
                return inventory[index];
            }
            return null;
        }
    }
}
