namespace TCG.Items
{
    using TMPro;
    using UnityEngine;

    public class ItemQuantityHandler : MonoBehaviour
    {

        [Header("UI Components")]
        [Tooltip("text component, displaying the stack quantity of the grounded item.")]
        [SerializeField] private TextMeshPro quantityDisplay;

        [Header("Quantity Parameters")]
        [SerializeField] private int quantity = 1;

        /* Private Members */
        private float threshold = 0.2f; /* Show within normalized distance. */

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
            /* Get normalized distance between resource and player. */
            float distance = Vector3.Distance(gameObject.transform.position, PlayerPackage.Player.transform.position);

            distance = MathUtils.NormalizeFloat(distance);

            /* Show the quantity when the player is close enough. */
            if (distance <= threshold)
            {
                quantityDisplay.color = new Color(quantityDisplay.color.r, quantityDisplay.color.g, quantityDisplay.color.b, (threshold - distance) * 5.0f);
            }
            else
            {
                quantityDisplay.color = new Color(quantityDisplay.color.r, quantityDisplay.color.g, quantityDisplay.color.b, 0.0f);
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
