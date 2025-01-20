namespace TCG.Items
{
    using TMPro;
    using UnityEngine;

    public class ItemQuantityHandler : MonoBehaviour
    {

        /* Private Members. */
        private float distance = 18.0f;

        [Header("UI Components")]
        [Tooltip("text component, displaying the stack quantity of the grounded item.")]
        [SerializeField] private TextMeshPro quantityDisplay;

        [Header("Quantity Parameters")]
        [SerializeField] private int quantity = 1;

        private void Start()
        {
            /* Check if item is not configured with a quantity label. */
            if (quantityDisplay == null )
            {
                throw new System.Exception($"TextMeshPro component was not found on Game Object: {gameObject.name}");
            }
        }

        private void Update()
        {
            /* Show the quantity when the player is close enough. */
            if (Vector3.Distance(gameObject.transform.position, PlayerPackage.Player.transform.position) <= distance)
            {
                if (quantityDisplay.isActiveAndEnabled == false)
                {
                    quantityDisplay.enabled = true;
                }
            }
            else
            {
                if (quantityDisplay.isActiveAndEnabled == true)
                {
                    quantityDisplay.enabled = false;
                }
            }

            /* Update the TMPro components text attribute depending on the quantity. */
            if (quantity > 1)
            {
                quantityDisplay.text = $"{quantity.ToString()}x";
            }
            else
            {
                quantityDisplay.text = "";
            }
        }

        public void AssignQuantity(int quantity)
        {
            this.quantity = quantity;
        }

        public int GetQuantity() { 
            return quantity;
        }
    }
}
