using System.Collections.Generic;
using UnityEngine;
using VDM;

public class InventoryManager : MonoBehaviour
{

    [Header("Inventory Manager Configuration")]
    [SerializeField] private Inventory inventory;

    private void Awake()
    {
        inventory = new Inventory(new List<ItemDefinition>());
    }

    private void Update()
    {

    }

    public Inventory GetInventory()
    {
        return inventory; 
    }
}
