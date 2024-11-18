
using UnityEngine;

public class Rotator : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(1440f * Time.deltaTime * transform.parent.forward, Space.World);
    }
}
