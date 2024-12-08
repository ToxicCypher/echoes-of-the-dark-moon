using UnityEngine;

/* This class will contain metadata and any other details about inventory items. */

[CreateAssetMenu(fileName = "Item Definition", menuName = "Inventory/Item Definition")]
public class ItemDefinition : ScriptableObject
{

    /* The title of the object is the unique identifier. */

    [Header("Display")]
    [Tooltip("The prefab that will be displayed while this item is being obtained.")]
    [SerializeField] public GameObject obtainedPrefab;
    [Tooltip("The prefab that will be used during gameplay as a functional object.")]
    [SerializeField] public GameObject usePrefab;
    [Tooltip("The UI icon for this item. (Menu display)")]
    [SerializeField] public Sprite icon;

    [Header("Information")]
    [Tooltip("The type of the item. This will drive behavior.")]
    [SerializeField] public ItemType type;
    [Tooltip("A short description about this object if needed.")]
    [SerializeField] public string description;
    [Tooltip("If true, this item can be stacked.")]
    [SerializeField] public bool stackable;
    [Tooltip("How many of this item can be held at once.")]
    [SerializeField] public int maximumStackAmount;

}