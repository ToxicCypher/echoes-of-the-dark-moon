using UnityEngine;

public class InventoryManager : MonoBehaviour
{

    [Header("Configuration")]
    [Tooltip("The catalog containing all avaialble items in the game.")]
    [SerializeField] private ItemCatalog catalog;

    private void Start()
    {

    }

    private void Update()
    {

    }

    public ItemCatalog GetCatalog()
    {
        return catalog;
    }
}
