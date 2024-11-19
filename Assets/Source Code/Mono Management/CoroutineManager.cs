using System.Collections;
using UnityEngine;

public class CoroutineManager: MonoBehaviour
{

    public IEnumerator GenericTimer(float duration, System.Action<bool> callback)
    {
        yield return new WaitForSeconds(duration);
        callback(true);
    }

    public IEnumerator AnimationClipTimer(AnimationClip clip, bool delay, System.Action<bool> callback)
    {
        if (delay == true)
        {
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(clip.length);
        callback(true);
    }
}