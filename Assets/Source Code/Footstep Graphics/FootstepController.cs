using UnityEngine;

/* This should eventually be made more dynamic so it will work with NPC's, Enemies, etc. (NavMeshAgent) */

public class FootstepController: MonoBehaviour
{
    [Header("Footstep Particle System")]
    [Tooltip("Particle System for footstep dust.")]
    [SerializeField] private ParticleSystem dust;

    [Header("Particle Adjustment Configuration")]
    [Range(0,1)]
    [SerializeField] private float startLifeTimeAdjustmentStrength;
    [Range(0, 1)]
    [SerializeField] private float rateOverTimeAdjustmentStrength;
    [Range(0, 1)]
    [SerializeField] private float startSizeAdjustmentStrength;

    /* Private Members. */
    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;
    private CharacterController controller;

    private void Start()
    {
        /* Set module references that we want access to. */
        main = dust.main;
        emission = dust.emission;
        controller = PlayerPackage.Player.GetComponent<CharacterController>();
    }

    private void Update()
    {
        /* Each frame, poll the current movement speed. If controller is not grounded, magnitude should be considered 0.0f. */
        float magnitude = controller.isGrounded ? controller.velocity.magnitude : 0.0f;

        /* Set values based on movement magnitude. */
        main.startLifetime = magnitude * startLifeTimeAdjustmentStrength;
        main.startSize = magnitude * startSizeAdjustmentStrength;
        emission.rateOverTime = magnitude * rateOverTimeAdjustmentStrength;

    }
}