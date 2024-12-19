using System.Collections.Generic;

public class Inventory
{

    private List<ItemDefinition> inventory;
     
    public Inventory(List<ItemDefinition> inventory)
    {
        this.inventory = inventory;
    }

    public List<ItemDefinition> GetItems()
    {
        return inventory; 
    }

    public void AddItem(ItemDefinition item)
    {
        inventory.Add(item);
    }

    public void RemoveItem(ItemDefinition item)
    {
        inventory.Remove(item);
    }

    public ItemDefinition GetItemByName(string title)
    {
        ItemDefinition item = ItemDatabase.GetItemDefinition(title);
        if (inventory.Contains(item))
        {
            return item;
        }
        return null;
    }
}