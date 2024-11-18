using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WindGenerator : ForceGenerator
{
    Hero hero;

    [SerializeField] Collider size;
    [SerializeField] float windForceMultiplier = 10;
    bool heroPresence = false;

    void Start()
    {
        size = GetComponent<Collider>();
    }

    void Update()
    {
        if(heroPresence)
        {
            float intensity;
            float exp = Mathf.Pow(1f / Vector3.Distance(hero.transform.position, transform.position), 0.75f);
            exp = Mathf.Clamp(exp, 0, 1);
            intensity = exp * windForceMultiplier;
            hero.additionalForces = intensity * transform.forward;
        }
        else
        {
            if(hero)
                hero.additionalForces = Vector3.Lerp(hero.additionalForces, Vector3.zero, 10 * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<Hero>(out hero))
        {
            heroPresence = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            heroPresence = false;
        }
    }
}
