using System.Collections;
using UnityEngine;

public class MotionHandler : MonoBehaviour
{
    [Header("Motion Type")]
    [SerializeField] private MotionType type;

    [Header("Rotation Configuration")]
    [SerializeField] private float rotationSpeed;
    [SerializeField] private Vector3 rotationDirection;

    [Header("Movement Configuration")]
    [SerializeField] private float pauseDuration;
    [SerializeField] private float travelSpeed;
    [SerializeField] private Vector3 endPosition;
    private Vector3 startPosition;
    private bool reverse = false;
    private bool pause = false;

    [Header("Trigger Configuration")]
    [SerializeField] private bool pauseOnExit;

    [Header("Teeter Configuration")]
    [SerializeField] private float teeterAngle;
    [SerializeField] private float teeterSpeed;
    [SerializeField] private float originalAngle;
    [SerializeField] private bool X;
    [SerializeField] private bool Y;
    [SerializeField] private bool Z;
    private float targetAngle;

    private bool triggered;
    private bool isTriggerable;

    private bool HasFlag(MotionType flag)
    {
        return (type & flag) == flag;
    }

    private void Start()
    {
        startPosition = transform.position;
        if (HasFlag(MotionType.Triggered))
        {
            triggered = false;
            isTriggerable = true;
        }
        else
        {
            triggered = true;
            isTriggerable = false;
        }
        targetAngle = originalAngle + teeterAngle;
    }

    private void Update()
    {
        if (triggered == true)
        {
            if (HasFlag(MotionType.Teeter))
            {
                Teeter();
            }
            if (HasFlag(MotionType.Rotate))
            {
                Rotate();
            }
            if (HasFlag(MotionType.Move))
            {
                if (pause == true)
                {
                    return;
                }

                if (reverse == false)
                {
                    MoveTo();
                }
                else
                {
                    MoveFrom();
                }
            }
        }
    }

    private void Teeter()
    {
        float currentAngle;
        Quaternion newRotation;
        if (X)
        {
            currentAngle = Mathf.Lerp(originalAngle, targetAngle, Mathf.PingPong(Time.time * teeterSpeed, 1f));
            newRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, currentAngle);
            transform.rotation = newRotation;
        }

        if (Y)
        {
            currentAngle = Mathf.Lerp(originalAngle, targetAngle, Mathf.PingPong(Time.time * teeterSpeed, 1f));
            newRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, currentAngle, transform.rotation.eulerAngles.z);
            transform.rotation = newRotation;
        }

        if (Z)
        {
            currentAngle = Mathf.Lerp(originalAngle, targetAngle, Mathf.PingPong(Time.time * teeterSpeed, 1f));
            newRotation = Quaternion.Euler(currentAngle, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
            transform.rotation = newRotation;
        }
    }

    private void Rotate()
    {
        transform.Rotate(rotationDirection * (Time.deltaTime * rotationSpeed));
    }

    private void MoveTo()
    {
        transform.position = Vector3.MoveTowards(transform.position, endPosition, travelSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, endPosition) < 0.5f)
        {
            if (isTriggerable == true)
            {
                triggered = false;
            }
            StartCoroutine(Pause());
            reverse = true;
        }
    }

    private void MoveFrom()
    {
        transform.position = Vector3.MoveTowards(transform.position, startPosition, travelSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, startPosition) < 0.5f)
        {
            if (isTriggerable == true)
            {
                triggered = false;
            }
            StartCoroutine(Pause());
            reverse = false;
        }
    }

    private IEnumerator Pause()
    {
        pause = true;
        yield return new WaitForSeconds(pauseDuration);
        pause = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(TagMap.player))
        {
            if (isTriggerable == true)
            {
                triggered = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (pauseOnExit == true)
        {
            if (other.CompareTag(TagMap.player))
            {
                if (isTriggerable == true)
                {
                    triggered = false;
                }
            }
        }
    }
}
