using UnityEngine;

/*
 This class provides accessibility to ItemDefinition objects by name.
 Is it worth looking into Adressables?
 */

public static class ItemDatabase
{

    /* Retrieve ItemDefinition from Database by name */
    public static ItemDefinition GetItemDatabaseRecord(string title)
    {
        ItemDefinition candidate = Resources.Load<ItemDefinition>($"Item Database/Item Definitions/{title}/{title}");
        if (candidate == null) { return null; }
        if (candidate.name == title)
        {
            ItemDefinition instance = ScriptableObject.CreateInstance<ItemDefinition>();
            instance.name = candidate.name;
            instance.prefab = candidate.prefab;
            instance.icon = candidate.icon;
            instance.type = candidate.type;
            instance.price = candidate.price;
            instance.description = candidate.description;
            instance.stackable = candidate.stackable;
            instance.maximumStackAmount = candidate.maximumStackAmount;
            return instance;
        }
        return null;
    }
}