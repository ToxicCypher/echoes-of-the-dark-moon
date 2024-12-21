namespace Items
{

    using UnityEngine;

    public class ItemCollectionHandler : MonoBehaviour
    {
        [Header("Collection Configuration")]
        [Tooltip("The speed at which the item will move toward the player when triggered.")]
        [SerializeField] private float speed = 7.5f;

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
                    Destroy(gameObject);
                }
            }

        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                if (PlayerPackage.InventoryManager.GetInventory().IsInventoryFull() == false)
                {
                    PlayerPackage.InventoryManager.GetInventory().AddInventoryItem(gameObject.name);
                    col.enabled = false;
                    triggered = true;
                    player = other.gameObject;
                }
            }
        }

    }

}