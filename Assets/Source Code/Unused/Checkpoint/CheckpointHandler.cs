using System.Collections.Generic;
using UnityEngine;
using VDM;

public class CheckpointHandler : MonoBehaviour
{

    [Header("Configuration")]
    [Tooltip("A unique identifier for this checkpoint.")]
    [SerializeField] private string identifier;
    [Tooltip("If True, this checkpoint can only ever be used once.")]
    [SerializeField] private bool ephemeral;

    private void Start()
    {
        /* Check if the checkpoint has been used - assuming ephemeral is true. */
        if (ephemeral)
        {
            //if (new List<string>(Vault.Data().checkpoints.Keys).Contains(identifier))
            //{
            //    gameObject.SetActive(false);
            //}
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(TagMap.player))
        {
            //if (ephemeral)
            //{
            //    /* Record use and destroy. */
            //    Vault.Data().checkpoints[identifier] = gameObject.transform.position;
            //}
            Vault.Save();
            gameObject.SetActive(false);
        }
    }
}