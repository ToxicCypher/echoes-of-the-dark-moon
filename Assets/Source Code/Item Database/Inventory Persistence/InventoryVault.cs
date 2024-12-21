namespace Items
{
    /*
     This class is purely responsible for transacting save data and encompasses the following behavior.
        - Inventory save data initialization (First time loading).
        - Inventory saving.
        - Inventory loading.
     */

    using System.Collections.Generic;
    using VDM;

    public static class InventoryVault
    {

        /* Load Inventory. String slot must match Inventory UI Slot naming convention.*/
        public static void PopulateInventory(List<Item> inventory, int inventorySize)
        {
            for (int index = 0; index < inventorySize; index++) {
                string slot = $"Slot {index}";
                if (Vault.Data().inventory.ContainsKey(slot))
                {
                    (string, int) values = Vault.Data().inventory[slot];
                    if (values.Item1 != null && values.Item1 != "")
                    {
                        inventory.Add(new Item(values.Item1, values.Item2));
                    }
                }
                else
                {
                    Vault.Data().inventory.Add(slot, (null, 0));
                    inventory.Add(new Item(null, 0));
                }
                if (index > inventorySize - 1)
                {
                    break;
                }
            }
        }

        /* Save Inventory */
        public static void PersistInventory(List<Item> inventory, int inventorySize)
        {
            int index = 0;
            foreach (Item item in inventory)
            {
                string slot = $"Slot {index}";
                if (Vault.Data().inventory.ContainsKey(slot))
                {
                    Vault.Data().inventory[slot] = (item.name, item.quantity);
                }
                else
                {
                    Vault.Data().inventory.Add(slot, (item.name, item.quantity));
                }
                index++;
                if (index > inventorySize - 1)
                {
                    break;
                }
            }
        }


    }
}