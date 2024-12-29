using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SceneDebugger: MonoBehaviour
{

    [Header("Debug Components")]
    [SerializeField] private GameObject playerPackage;
    private CharacterController controller;

    [Header("Gizmo Settings")]
    [SerializeField] private Color gizmoColor;

    private void Awake()
    {
        string name = playerPackage.name + "(Clone)";

        /* If the GOC can't be found. */
        if (GameObject.Find(name) == false) 
        {
            /* Load the player and all GOC singeltons. */
            GameObject reference = Instantiate(playerPackage, gameObject.transform.position, gameObject.transform.rotation);
        }
        /* If the GOC is found. */
        else
        {
            /* Being lazy and re-initializing UIManager. */
            //PlayerPackage.UIManager.Restart();
        }
        controller = PlayerPackage.Player.gameObject.GetComponent<CharacterController>();
        controller.enabled = false;
        PlayerPackage.Player.gameObject.transform.position = transform.position;
        PlayerPackage.CameraManager.Camera.gameObject.transform.position = transform.position;
        controller.enabled = true;
        DestroyImmediate(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, 0.5f);
        Gizmos.DrawRay(transform.position, Vector3.down * 20);
    }
}