namespace TCG.Temporal
{
    using UnityEngine;
    using System.Collections.Generic;
    using System.Collections;

    public class RaindropSimulator : MonoBehaviour
    {
        [Header("Raindrop Ripple Components")]
        [Tooltip("Prefab to spawn when colliding with an object on the water layer.")]
        [SerializeField] private GameObject ripple;
        [Tooltip("Layers to spawn the ripple prefab on.")]
        [SerializeField] private LayerMask rippleMask;

        [Header("Raindrop Splash Components")]
        [Tooltip("Prefab to spawn when colliding with an object on the ground layer.")]
        [SerializeField] private GameObject splash;
        [Tooltip("Layers to spawn the splash prefab on.")]
        [SerializeField] private LayerMask splashMask;

        [Header("Simulation Attributes")]
        [Tooltip("Likelihood that the secondary particle will spawn. [0-100].")]
        [Range(0, 100)]
        [SerializeField] private float spawnProbability;
        [Tooltip("How long the instanced object should stay in the scene for.")]
        [Range(0, 3)]
        [SerializeField] private float timeToLive;

        /* Originating Particle System */
        private ParticleSystem system;
        private ParticleSystem.MainModule main;
        private ParticleSystem.CollisionModule collision;

        /* Spawned References */
        private Animator animator;

        void Start()
        {
            system = GetComponent<ParticleSystem>();
            main = system.main;
            collision = system.collision;
        }

        private void OnParticleCollision(GameObject other)
        {
            if (MathUtils.IsInRange(spawnProbability) == false) { return; }

            List<ParticleCollisionEvent> events = new List<ParticleCollisionEvent>(system.GetSafeCollisionEventSize());

            int count = system.GetCollisionEvents(other, events);

            for (int i = 0; i < count; i++)
            {
                Vector3 position = events[i].intersection;

                if (LayerMaskUtils.IsLayerInLayerMask(other.layer, splashMask))
                {
                    StartCoroutine(SpawnParticle(splash, position, events[i].normal));
                }
                else if (LayerMaskUtils.IsLayerInLayerMask(other.layer, rippleMask))
                {
                    StartCoroutine(SpawnParticle(ripple, position, events[i].normal));
                }
            }
        }

        private IEnumerator SpawnParticle(GameObject particle, Vector3 position, Vector3 normal)
        {
            GameObject instance = Instantiate(particle, position, Quaternion.LookRotation(normal), gameObject.transform);
            float alpha = instance.GetComponent<SpriteRenderer>().color.a;
            Color systemColor = main.startColor.color;
            instance.GetComponent<SpriteRenderer>().color = new Color(systemColor.r, systemColor.g, systemColor.b, alpha);
            yield return new WaitForSeconds(timeToLive);
            Destroy(instance);
        }
    }

}