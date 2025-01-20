/* This class will contain metadata and any other details about game items. */
/* This is more of a backend class for Item. */

namespace TCG.Items
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Item Metadata", menuName = "Inventory/Item Metadata")]
    public class ItemMetadata : ScriptableObject
    {

        /* The title of the object is the unique identifier. */

        [Header("Display")]
        [Tooltip("The prefab that will be used during gameplay as a functional object.")]
        [SerializeField] public GameObject prefab;
        [Tooltip("The UI icon for this item. (Menu display)")]
        [SerializeField] public Sprite icon;

        [Header("Information")]
        [Tooltip("The type of the item. This will drive behavior.")]
        [SerializeField] public ItemType type;
        [Tooltip("How much this item will cost at a shop.")]
        [SerializeField] public float price;
        [TextArea]
        [Tooltip("A short description about this object if needed.")]
        [SerializeField] public string description;
        [Tooltip("If true, this item can be stacked.")]
        [SerializeField] public bool stackable;
        [Tooltip("How many of this item can be held at once.")]
        [SerializeField] public int maximumStackAmount = 999;


        public void ToggleRotation(GameObject obj, bool enabled)
        {
            obj.transform.rotation = Quaternion.identity;
            obj.GetComponent<RotateItem>().enabled = enabled;
        }
    }

}