using UnityEngine;

public class BillboardHandler: MonoBehaviour
{
    [Header("Offset Settings")]
    [Tooltip("Offset the X axis by 90 degrees.")]
    [SerializeField] private bool offsetX;
    [Tooltip("Offset the Y axis by 90 degrees.")]
    [SerializeField] private bool offsetY;
    [Tooltip("Offset the Z axis by 90 degrees.")]
    [SerializeField] private bool offsetZ;
    private Vector3 offset;

    [Header("Flip Settings")]
    [Tooltip("Flip the X axis.")]
    [SerializeField] private bool flipX;
    [Tooltip("Flip the Y axis.")]
    [SerializeField] private bool flipY;
    [Tooltip("Flip the Z axis.")]
    [SerializeField] private bool flipZ;

    private void Update()
    {
        offset = new Vector3(offsetX ? 90.0f : 0.0f, offsetY ? 90.0f : 0.0f, offsetZ ? 90.0f : 0.0f);
        offset = new Vector3(flipX ? -offset.x : offset.x, flipY ? -offset.y : offset.y, flipZ ? -offset.z : offset.z);
        Quaternion look = Quaternion.LookRotation(-PlayerPackage.CameraManager.Camera.transform.forward, Vector3.up);
        Quaternion rotation = look * Quaternion.Euler(offset);
        transform.rotation = rotation;
    }
}