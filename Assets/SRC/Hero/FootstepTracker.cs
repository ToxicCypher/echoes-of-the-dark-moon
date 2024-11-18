using UnityEngine;

public class FootstepTracker : MonoBehaviour
{
    [SerializeField] GameObject footstepObject;
    [SerializeField] AudioClip[] sounds;
    [SerializeField] ParticleSystem particles;
    [SerializeField] Transform leftFoot, rightFoot;
    [SerializeField] float timer = 200;
    Vector3 left_footPosition, right_footPosition;
    AudioSource audioSource;
    RaycastHit raycastHit;
    bool grounded;

    float currentTime, previousTime;
    float TimeSinceLastStep => currentTime - previousTime;

    void Start()
    {
        if(!footstepObject) footstepObject = transform.GetChild(0).gameObject;
        audioSource = footstepObject.GetComponent<AudioSource>();
        particles = footstepObject.GetComponent<ParticleSystem>();
    }

    public void PlayFootstepSound()
    {
        audioSource.clip = sounds[Random.Range(0,sounds.Length)];
        
        if(grounded && TimeSinceLastStep > timer * 0.001f)
        {
            audioSource.Play();
            
            if(right_footPosition.y < left_footPosition.y)
                particles.transform.position = right_footPosition;
            else
                particles.transform.position = left_footPosition;
            
            particles.Play();

            previousTime = currentTime;
        }
    }

    // Update is called once per frame
    void Update()
    {
        grounded = Physics.Raycast(transform.position + transform.up, -transform.up, out raycastHit, 1.440f);
        Debug.DrawRay(transform.position, -transform.up);
        currentTime = Time.time;

        left_footPosition = leftFoot.position;
        right_footPosition = rightFoot.position;
        Material[] materials = raycastHit.collider.GetComponent<Renderer>().materials;
    }
}
