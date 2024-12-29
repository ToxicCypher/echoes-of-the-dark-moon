using UnityEngine;

public class DeveloperPanel: MonoBehaviour
{

    [Header("Developer Panel Configuration")]
    [SerializeField] private GameObject panel;
    private GameObject panelInstance;

    private void OnEnable()
    {
        /* (Un)Subscribe to/from Actions Here. [Data Feed] */
    }

    private void Start()
    {
        panelInstance = null;
    }

    private void Update()
    {
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Debug))
        {
            if (panelInstance == null)
            {
                panelInstance = Instantiate(panel);
            }
            else 
            {
                Destroy(panelInstance);
            }
        }
    }

}