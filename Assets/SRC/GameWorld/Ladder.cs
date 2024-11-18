using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Ladder : MonoBehaviour
{
    public ushort steps;
    public Collider ladderCol;

    void Awake()
    {
        if(!ladderCol) ladderCol = GetComponent<Collider>();
    }
}