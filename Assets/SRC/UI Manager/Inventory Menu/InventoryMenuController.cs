using Amplifi;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryMenuController : MonoBehaviour
{

    [Header("Cursor Configuration")]
    [Tooltip("RectTransform that follows the cursor.")]
    [SerializeField] private RectTransform cursor;
    [Tooltip("The speed at which the cursor will move to the current selection.")]
    [SerializeField] private float cursorMoveSpeed;
    [Tooltip("The speed at which the cursor will rotate.")]
    [SerializeField] private float cursorRotationSpeed;

    /* UI Focus Tracking */
    private GameObject current;

    /* DEBUG */
    [SerializeField] private TextMeshProUGUI output;

    private void OnEnable()
    {
        /* Enable UI Controls */
        GlobalObjectController.InputManager.GetPlayerInputSystem().UI.Enable();

        PopulateInventory();

        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject.scene.name);

        cursor.position = EventSystemUtils.GetFocusPosition();
                
    }

    private void Update()
    {
        /* Check for input. */
        //if (GlobalObjectController.InputManager.GetButtonInput(InputType.DASH))
        //{
        //    UIRegistry.Activate(GlobalObjectController.UIManager.hud);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        //}
        //else if (GlobalObjectController.InputManager.GetButtonInput(InputType.SELECT))
        //{
        //    UIRegistry.Activate(GlobalObjectController.UIManager.hud);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        //}

        ///* Frame over frame tracking of current EventSystem focus. */
        //if (current != EventSystem.current.currentSelectedGameObject)
        //{
        //    current = EventSystemUtils.SetNextFocus(current);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.navigate, GlobalObjectController.UIManager.sfxContext);
        //}

        //cursor.Rotate(0, 0, cursorRotationSpeed * Time.unscaledDeltaTime);
        //cursor.transform.position = Vector3.Lerp(cursor.transform.position, EventSystemUtils.GetFocusPosition(), cursorMoveSpeed * Time.unscaledDeltaTime);

        //if (GlobalObjectController.InputManager.GetButtonInput(InputType.INTERACT))
        //{
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.select, GlobalObjectController.UIManager.sfxContext);
        //    ItemDefinition item = GetItemDefinition();
        //    output.text = item != null ? item.name : "";
        //}
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject.scene.name);
        UIRegistry.SetRegisterData(scene: gameObject.scene.name);
        GlobalObjectController.GameManager.SetGameState(GameState.DEFAULT);
    }

    private void PopulateInventory()
    {
        /* Testing placing an inventory icon. [Temporary implementation] */
        foreach (ItemDefinition item in GlobalObjectController.InventoryManager.GetCatalog().GetUnlockedItems())
        {
            GameObject obj = GameObject.Find(item.name);
            if (obj != null)
            {
                Image image = obj.GetComponent<Image>();
                if (image != null)
                {
                    image.sprite = item.GetIcon();
                }
            }
        }
    }

    private ItemDefinition GetItemDefinition()
    {
        ItemDefinition item = GlobalObjectController.InventoryManager.GetCatalog().GetItemByName(EventSystem.current.currentSelectedGameObject.name);
        if (item != null)
        {
            return item;
        }
        else
        {
            return null;
        }
    }
}
