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
            GlobalManager.GameManager.Inventory.onInventory -= DisableCameraLook;
            GlobalManager.GameManager.Inventory.onInventory += DisableCameraLook;

            GlobalManager.GameManager.Cutscene.onCutscene -= DisableCameraLook;
            GlobalManager.GameManager.Cutscene.onCutscene += DisableCameraLook;

            GlobalManager.GameManager.Default.onDefault -= EnableCameraLook;
            GlobalManager.GameManager.Default.onDefault += EnableCameraLook;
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