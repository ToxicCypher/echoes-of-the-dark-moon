namespace TCG.Items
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

        [Header("Quantity Components")]
        [Tooltip("Reference to this items ItemQuantityHandler component/script.")]
        [SerializeField] private ItemQuantityHandler itemQuantityHandler;

        /* Internal */
        private BoxCollider col;
        private GameObject player;
        private bool triggered = false;
        private Vector3 collectionScale = new Vector3(0.5f, 0.5f, 0.5f);

        private void Awake()
        {
            col = GetComponent<BoxCollider>();
        }

        private void Update()
        {
            if (triggered)
            {
                transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
                transform.localScale = Vector3.MoveTowards(transform.localScale, collectionScale, (speed * 0.5f) * Time.deltaTime);
                if (Vector3.Distance(player.transform.position, transform.position) <= 0.1f)
                {
                    AmplifiEngine.Core.InvokeSoundEffect(soundEffect, soundEffectContext);
                    Destroy(gameObject);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                if (PlayerPackage.InventoryManager.AddInventoryItem(gameObject.name, quantity: itemQuantityHandler.GetQuantity()).Item1 == true)
                {
                    col.enabled = false;
                    triggered = true;
                    player = other.gameObject;
                }
            }
        }
    }

}