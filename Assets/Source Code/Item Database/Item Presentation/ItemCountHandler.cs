namespace Items
{
    using TMPro;
    using UnityEngine;

    public class ItemCountHandler : MonoBehaviour
    {

        /* Private Members. */
        private float distance = 18.0f;
        private TextMeshPro quantityDisplay; /* Same reference as ItemCollectionHandler.quantityDisplay */

        private void Start()
        {
            /* On start, get the quantity label component. */
            quantityDisplay = GetComponent<TextMeshPro>();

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
        }
    }
}