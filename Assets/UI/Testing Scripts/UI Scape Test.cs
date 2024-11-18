using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIScapeTest : MonoBehaviour
{

    public Vector3 direction;
    public float speed;

    private void Start()
    {
    }

    void Update()
    {
        gameObject.transform.Rotate(direction, speed, Space.World);
    }
}
