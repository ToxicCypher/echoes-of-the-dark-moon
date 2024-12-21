namespace Items
{
    using System.Collections.Generic;
    using VDM;

    public static class InventoryVault
    {

        /* Load Inventory. */
        public static void PopulateInventory(ref List<Item> inventory, int inventorySize)
        {
            int index = 0;
            foreach (string slot in Vault.Data().inventory.Keys)
            {
                (string, int) values = Vault.Data().inventory[slot];
                if (values.Item1 != null && values.Item1 != "")
                {
                    inventory.Add(new Item(values.Item1, values.Item2));
                }
                index++;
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