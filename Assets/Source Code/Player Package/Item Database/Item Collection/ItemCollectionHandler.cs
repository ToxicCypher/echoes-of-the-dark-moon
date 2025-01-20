namespace TCG.Items
{

    using Amplifi;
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

        private void Start()
        {
            /* Initially, do not allow for the item to be picked up. */
            col.enabled = false;
            StartCoroutine(TimeUtils.GenericTimer(3.0f, () => {
                col.enabled = true;
            }));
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
            Debug.Log("Check");

            if (other.CompareTag(TagMap.player))
            {

                /* Check how the item can be best added to the inventory. (fully, with remainder, not possible, etc.)  */
                (bool, Item, int) result = PlayerPackage.InventoryManager.AddInventoryItem(gameObject.name, quantity: itemQuantityHandler.GetQuantity());

                /* Lets pull the values out of the result for better readability. */
                bool success = result.Item1;
                int remainder = result.Item3;

                /* If it is true that the item can be added. */
                if (success == true)
                {

                    /* To what extent can the item be added. Check if we need to deal with a remainder. WHAT IS LEFT ON THE GROUND. */
                    if (remainder > 0)
                    {
                        /* We need to clone the existing object. */
                        GameObject clone = Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation, gameObject.transform.parent);
                    
                        /* Now we need to assign the remainder quantity to the clone. */
                        clone.GetComponent<ItemQuantityHandler>().AssignQuantity(remainder);
                    }

                    /* Now we need to calculate what we actually picked up before we actually do so. WHAT WE ACTUALLY PICKED UP. */
                    itemQuantityHandler.AssignQuantity(itemQuantityHandler.GetQuantity() - remainder);

                    /* Regardless of remainder, this particular resource needs to be consumed. */
                    Destroy(col);
                    triggered = true;
                    player = other.gameObject;
                }

                /* If we cannot pick this up, ignore checking again for a period of time. */
                else if (col != null)
                {
                    /* Start a cooldown so the pickup logic isn't triggered over and over. */
                    col.enabled = false;
                    StartCoroutine(TimeUtils.GenericTimer(1.0f, () => {
                        col.enabled = true;
                    }));
                }
            }
        }

    }

}