namespace TCG.Camera
{
    using Cinemachine;
    using UnityEngine;

    public class CameraManager : MonoBehaviour
    {
        [Header("Camera Components")]
        [SerializeField] public Camera Camera;
        [SerializeField] public CinemachineFreeLook CinemachineFreelookCamera;
        [SerializeField] public CinemachineInputProvider CinemachineInputProvider;

        private void Start()
        {
            /* Subscribe to Game State Delegate(s) */
            PlayerPackage.GameManager.Inventory.onInventory -= DisableCameraLook;
            PlayerPackage.GameManager.Inventory.onInventory += DisableCameraLook;

            PlayerPackage.GameManager.Cutscene.onCutscene -= DisableCameraLook;
            PlayerPackage.GameManager.Cutscene.onCutscene += DisableCameraLook;

            PlayerPackage.GameManager.Default.onDefault -= EnableCameraLook;
            PlayerPackage.GameManager.Default.onDefault += EnableCameraLook;
        }

        private void EnableCameraLook()
        {
            CinemachineInputProvider.enabled = true;
        }

        private void DisableCameraLook()
        {
            CinemachineInputProvider.enabled = false;
        }
    } 
}