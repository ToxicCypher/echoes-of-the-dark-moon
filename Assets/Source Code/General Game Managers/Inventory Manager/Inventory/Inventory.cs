using System.Collections.Generic;
using UnityEngine;

public class Inventory
{

    [Header("Inventory Configuration")]
    [SerializeField] private List<ItemDefinition> inventory;
     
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

    public void AddItem(List<ItemDefinition> items)
    {
        items.AddRange(items);
    }

    public void RemoveItem(ItemDefinition item)
    {
        inventory.Remove(item);
    }

    public ItemDefinition GetItemByName(string title)
    {
        foreach (ItemDefinition item in inventory)
        {
            if (item.name == title)
            {
                return item;
            }
        }
        return null;
    }

}