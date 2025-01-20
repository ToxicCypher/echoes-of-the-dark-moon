namespace TCG.Items
{
/*
This class is purely responsible for transacting save data and encompasses the following behavior.
- Inventory save data initialization (First time loading).
- Inventory saving.
- Inventory loading.
*/

    using System.Collections.Generic;
    using System;
    using VDM;

    public static class InventoryVault
    {

        /* Load Inventory. Populated per index. */
        public static void PopulateInventory(List<Item> inventory, int inventorySize)
        {
            /* Check if Initialization of Inventory is needed. */
            for (int index = Vault.Data().inventory.Count; index < inventorySize; index++)
            {
                Vault.Data().inventory.Add(null);
            }

            /* Iterate inventory save data. */
            for (int index = 0; index < inventorySize; index++) {

                /* Check if inventory index is available. */
                if (Vault.Data().inventory[index] != null)
                {
                    /* Get the tuple values if exists. */
                    Tuple<string, int> values = Vault.Data().inventory[index];

                    /* Add the save data to inventory. */
                    inventory.Add(new Item(values.Item1, values.Item2));
                }
                else
                {
                    /* Otherwise add blank inventory item values. */
                    inventory.Add(null);
                }

                /* Break once the entire inventory is iterated upon. */
                if (index > inventorySize - 1)
                {
                    break;
                }
            }
        }

        /* Save Inventory */
        public static void PersistInventory(List<Item> inventory, int inventorySize)
        {

            /* Iterate inventory save data. */
            for (int index = 0; index < inventorySize; index++)
            {

                /* Check if inventory index is available. */
                if (inventory[index] != null)
                {
                    /* Persist values if index slot is available. */
                    Vault.Data().inventory[index] = Tuple.Create(inventory[index].name, inventory[index].quantity);
                }
                else
                {
                    Vault.Data().inventory[index] = null;
                }

                /* Break once the entire inventory is iterated upon. */
                if (index > inventorySize - 1)
                {
                    break;
                }
            }

        }


    }
}