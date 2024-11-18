using UnityEngine;

/* This class will contain metadata and any other details about inventory items. */

[CreateAssetMenu(fileName = "Item Definition", menuName = "Inventory/Item Definition")]
public class ItemDefinition : ScriptableObject
{

    /* The title of the object is the unique identifier. */

    [Header("Display")]
    [Tooltip("The prefab that will be displayed while this item is being obtained.")]
    [SerializeField] private GameObject obtainedPrefab;
    [Tooltip("The prefab that will be used during gameplay as a functional object.")]
    [SerializeField] private GameObject usePrefab;
    [Tooltip("The UI icon for this item. (Menu display)")]
    [SerializeField] private Sprite icon;

    [Header("Information")]
    [Tooltip("The type of the item. This will drive behavior.")]
    [SerializeField] private ItemType type;
    [Tooltip("A short description about this object if needed.")]
    [SerializeField] private string description;
    [Tooltip("If true, this item can be stacked.")]
    [SerializeField] private bool stackable;
    [Tooltip("How many of this item can be held at once.")]
    [SerializeField] private int maximumStackAmount;

    public GameObject GetObtainedPrefab()
    {
        return obtainedPrefab;
    }

    public GameObject GetUsePrefab()
    {
        return usePrefab;
    }

    public Sprite GetIcon()
    {
        return icon;
    }

    public ItemType GetItemType()
    {
        return type;
    }

    public string GetDescription()
    {
        return description;
    }

    public bool IsStackable()
    {
        return stackable;
    }

    public int GetMaximumStackAmount()
    {
        return maximumStackAmount;
    }

}