namespace TCG.Camera
{
    using Cinemachine;
    using TCG.Scenes;
    using TCG.Timeline;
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
            GlobalManager.GameManager.Inventory.onInventory -= DisableCameraInputProvider;
            GlobalManager.GameManager.Inventory.onInventory += DisableCameraInputProvider;

            GlobalManager.GameManager.Cutscene.onCutscene -= DisableCameraInputProvider;
            GlobalManager.GameManager.Cutscene.onCutscene += DisableCameraInputProvider;

            GlobalManager.GameManager.Default.onDefault -= EnableCameraInputProvider;
            GlobalManager.GameManager.Default.onDefault += EnableCameraInputProvider;

            /* Subscribe to SceneLoaded Event. */
            GlobalManager.WorldManager.sceneLoaded += SceneLoaded;
        }

        private void EnableCameraInputProvider()
        {
            CinemachineInputProvider.enabled = true;
        }

        private void DisableCameraInputProvider()
        {
            CinemachineInputProvider.enabled = false;
        }

        private void EnableFreeLookCamera()
        {
            CinemachineFreelookCamera.enabled = true;
        }

        private void DisableFreeLookCamera()
        {
            CinemachineFreelookCamera.enabled = false;
        }

        public void WarpCamera(Vector3 position, Quaternion rotation)
        {
            DisableCameraInputProvider();
            DisableFreeLookCamera();
            gameObject.transform.SetPositionAndRotation(position, rotation);
            EnableFreeLookCamera();
            EnableCameraInputProvider();
        }

        private void SceneLoaded()
        {
            /* Find Spawn Point in new Scene. */
            CutsceneTriggerHandler handler = SceneSearchUtils.FindTargetLoadingZone();

            /* Position the camera at the discovered spawn location in the new scene. */
            WarpCamera(handler.spawnTransform.position, handler.spawnTransform.rotation);
        }

    }
}