using System.Collections.Generic;
using UnityEngine;

/*
 This scriptable object contains all possible items that can be found within the game.
 This Database is transacted with to retrieve ItemDefinitions for use in gameplay, shops, etc.

This ScriptableObject is not intended to be serialized, but instead will be loaded as a Resource at run-time.
 */

[CreateAssetMenu(fileName = "Item Database", menuName = "Item Database")]
public class ItemDatabase : ScriptableObject
{

    [Header("Item Database")]
    [Tooltip("All possible items within the game.")]
    [SerializeField] private List<ItemDefinition> database;

    /* Retrieve ItemDefinition from Database by name */
    public ItemDefinition GetItem(string title)
    {
        foreach (ItemDefinition item in database)
        {
            if (item.name == title)
            {
                ItemDefinition instance = CreateInstance<ItemDefinition>();
                instance.name = item.name;
                instance.prefab = item.prefab;
                instance.icon = item.icon;
                instance.type = item.type;
                instance.price = item.price;
                instance.description = item.description;
                instance.stackable = item.stackable;
                instance.maximumStackAmount = item.maximumStackAmount;
                return instance;
            }
        }
        return null;
    }
}