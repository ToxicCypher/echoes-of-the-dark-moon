using UnityEngine;
using UnityEngine.AI;
using Amplifi;

public class FootstepController: MonoBehaviour
{
    [Header("Footstep System Components")]
    [Tooltip("Particle System for footstep dust.")]
    [SerializeField] private ParticleSystem dust;
    [Tooltip("The CharacterController containing the velocity attribute. Can be null if NavMeshAgent is provided.")]
    [SerializeField] private CharacterController controller;
    [Tooltip("The NavMeshAgent containing the velocity attribute. Can be null if CharacterController is provided.")]
    [SerializeField] private NavMeshAgent agent;

    [Header("Particle Adjustment Configuration")]
    [Range(0,1)]
    [SerializeField] private float startLifeTimeAdjustmentStrength;
    [Range(0, 1)]
    [SerializeField] private float rateOverTimeAdjustmentStrength;
    [Range(0, 1)]
    [SerializeField] private float startSizeAdjustmentStrength;

    //[Header("SFX Configuration")]
    //[Tooltip("The Sound Effect that will play when a footstep occurs.")]
    //[SerializeField] private AudioClip footStepSoundEffect;
    //[Tooltip("The Amplifi Context.")]
    //[SerializeField] private AmplifiContext context;

    /* Private Members. */
    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;
    private float magnitude = 0.0f;

    private void Start()
    {
        /* Set module references that we want access to. */
        main = dust.main;
        emission = dust.emission;
    }

    private void Update()
    {
        /* Each frame, poll the current movement velocity. */
        if (controller != null)
        {
            /* Set magnitude to 0 if the player is not grounded based on the CharacterController. */
            magnitude = controller.isGrounded ? controller.velocity.magnitude : 0.0f;
        }
        else
        {
            /* Set magnitude based on the NavMeshAgent */
            magnitude = agent.velocity.magnitude;
        }

        /* Set values based on movement magnitude. */
        main.startLifetime = magnitude * startLifeTimeAdjustmentStrength;
        main.startSize = magnitude * startSizeAdjustmentStrength;
        emission.rateOverTime = magnitude * rateOverTimeAdjustmentStrength;
    }

    //public void PlayFootStepSoundEffect()
    //{
    //    AmplifiEngine.Core.InvokeSoundEffect(footStepSoundEffect, context);
    //}
}