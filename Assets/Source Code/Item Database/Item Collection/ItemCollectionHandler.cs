namespace Items
{

    using Amplifi;
    using TMPro;
    using UnityEngine;

    public class ItemCollectionHandler : MonoBehaviour
    {
        [Header("Collection Configuration")]
        [Tooltip("The speed at which the item will move toward the player when triggered.")]
        [SerializeField] private float speed = 7.5f;

        [Header("Audio Components")]
        [Tooltip("The SFX that will play when an item is picked up.")]
        [SerializeField] private AudioClip soundEffect;
        [Tooltip("The Amplifi Context used to control the behavior of the sound effect.")]
        [SerializeField] private AmplifiContext soundEffectContext;

        [Header("UI Components")]
        [Tooltip("text component, displaying the stack quantity of the grounded item.")]
        [SerializeField] private TextMeshPro quantityDisplay;

        /* Assigned Quantity */
        [SerializeField] private int quantity = 1;

        /* Internal */
        private BoxCollider col;
        private GameObject player;
        private bool triggered = false;

        private void Awake()
        {
            col = GetComponent<BoxCollider>();
        }

        private void Update()
        {
            if (triggered)
            {
                transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
                if (Vector3.Distance(player.transform.position, transform.position) <= 0.1f)
                {
                    AmplifiEngine.Core.InvokeSoundEffect(soundEffect, soundEffectContext);
                    Destroy(gameObject);
                }
            }
            else
            {
                if (quantity > 1)
                {
                    quantityDisplay.text = $"{quantity.ToString()}x";
                }
                else
                {
                    quantityDisplay.text = "";
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                if (PlayerPackage.InventoryManager.AddInventoryItem(gameObject.name, quantity: quantity).Item1 == true)
                {
                    col.enabled = false;
                    triggered = true;
                    player = other.gameObject;
                }
            }
        }

        private void AssignQuantity(int quantity)
        {
            this.quantity = quantity; 
        }

    }

}