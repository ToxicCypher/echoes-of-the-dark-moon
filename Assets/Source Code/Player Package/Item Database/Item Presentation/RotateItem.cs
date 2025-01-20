namespace TCG.Items
{

using UnityEngine;

    public class RotateItem : MonoBehaviour
    {

        private float rotationSpeed = 50;
        private Vector3 rotationDirection = Vector3.up;

        private void Update()
        {
            transform.Rotate(rotationDirection * (Time.deltaTime * rotationSpeed));
        }

    }
}