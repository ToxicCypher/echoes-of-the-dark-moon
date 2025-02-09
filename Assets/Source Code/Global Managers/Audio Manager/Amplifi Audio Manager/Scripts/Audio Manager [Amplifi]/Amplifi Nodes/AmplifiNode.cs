namespace Amplifi
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Audio;

    public class AmplifiNode: MonoBehaviour
    {
        [HideInInspector] public NodeType type;
        [HideInInspector] public UtilitySubNodeType utilityNodeType;
        [HideInInspector] public float DecommissionDuration;
        [HideInInspector] public bool utilityNodeSingleUse;
        [HideInInspector] public MusicSubNodeType musicNodeType;
        [HideInInspector] public SFXSubNodeType sfxNodeType;
        [Tooltip("GameObject's with a tag in the provided list will be able to trigger this node. If no tags are provided, all tags will be allowed to trigger this Node.")]
        [SerializeField] public List<string> allowedTags;
        [HideInInspector] public Collider dependantCollision;
        [HideInInspector] public AudioClip music;
        [HideInInspector] public AudioClip overrideTrack;
        [HideInInspector] public Transform followTarget;
        [HideInInspector] public bool follow;
        [HideInInspector] public bool loopingSfx;
        [HideInInspector] public AudioClip ambience;
        [HideInInspector] public bool triggerAmbienceOnLoad;
        [Tooltip("A list of SFX AudioClip's. If more than one list item is provided, the SFX will be randomly selected.")]
        [SerializeField] public List<AudioClip> soundEffects;
        [HideInInspector] public bool maintain;
        [HideInInspector] public AudioMixerSnapshot target;
        [HideInInspector] public AudioMixerSnapshot previous;
        [HideInInspector] public AudioMixer mixer;
        [HideInInspector] public AmplifiContext musicContext;
        [HideInInspector] public AmplifiContext ambienceContext;
        [HideInInspector] public AmplifiContext sfxContext;
        [HideInInspector] public float duration;
        [HideInInspector] public bool destroy;
        [HideInInspector] public bool destroyComp;
        [HideInInspector] public bool destroyGO;

        private Collider col;
        private Collider2D col2D;
        private bool isImploding = false;
        private AudioClip previousTrack;
        private GameObject loopedSoundEffect;

        private void Start ()
        {
            if (type == NodeType.Ambience)
            {
                if (triggerAmbienceOnLoad == true) {
                    if (ambience != null)
                    {
                        AmplifiEngine.Core.EnableAmbience(gameObject, duration, ambience, ambienceContext);
                        Destroy(this);
                    }
                }
            }

            /* Dont' need a collider if we trigger on load. */
            Collider[] cols = GetComponents<Collider>();
            foreach (Collider collider in cols)
            {
                if (collider.enabled)
                {
                    if (collider.isTrigger == true)
                    {
                        col = collider;
                        return;
                    }
                }
            }

            Collider2D[] cols2D = GetComponents<Collider2D>();
            foreach (Collider2D collider2D in cols2D)
            {
                if (collider2D.enabled)
                {
                    if (collider2D.isTrigger == true)
                    {
                        col2D = collider2D;
                        return;
                    }
                }
            }

            if (triggerAmbienceOnLoad) { return; }
            Debug.LogWarning($"{gameObject.name} does not contain a triggerable Collider component. If a triggerable collider is not provided, the Amplifi Node will not work correctly.");
        }

        private void FixedUpdate ()
        {
            if (type != NodeType.Music)
            {
                return;
            }
            if (musicNodeType == MusicSubNodeType.Proximity && isImploding == false) {
                if (followTarget == null && follow == true) {
                    isImploding = true;
                    StartCoroutine(ImplodeNode());
                }
                else if (followTarget != null) 
                {
                    gameObject.transform.position = followTarget.position;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (allowedTags.Contains(other.tag) == true || allowedTags.Count == 0 && isImploding == false)
            {
                if (type == NodeType.Music)
                {
                    previousTrack = AmplifiEngine.Core.UpdateMusic(music, duration, maintain, musicContext);
                }
                else if (type == NodeType.Ambience)
                {
                    if (ambience == null) { return; }
                    AmplifiEngine.Core.EnableAmbience(gameObject, duration, ambience, ambienceContext);
                    col.enabled = false;
                }
                else if (type == NodeType.Snapshot)
                {
                    if (target == null || mixer == null) { return; }
                    AmplifiEngine.Core.BlendSnapshot(mixer, target, duration);
                }
                else if (type == NodeType.SFX)
                {
                    if (soundEffects.Count == 0) { return; }
                    if (sfxNodeType == SFXSubNodeType.Orphan)
                    {
                        if (loopingSfx == false)
                        {
                            AmplifiEngine.Core.InvokeSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                        else
                        {
                            loopedSoundEffect = AmplifiEngine.Core.InvokeLoopingSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                    }
                    else if (sfxNodeType == SFXSubNodeType.ChildOfNode)
                    {
                        if (loopingSfx == false)
                        {
                            AmplifiEngine.Core.InvokeSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                        else
                        {
                            loopedSoundEffect = AmplifiEngine.Core.InvokeLoopingSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                    }
                    else if (sfxNodeType == SFXSubNodeType.ChildOfOther)
                    {
                        if (loopingSfx == false)
                        {
                            AmplifiEngine.Core.InvokeSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                        else
                        {
                            loopedSoundEffect = AmplifiEngine.Core.InvokeLoopingSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                    }
                    if (destroy)
                    {
                        Destroy(this);
                    }
                }
                else if (type == NodeType.Utility)
                {
                    if (utilityNodeType == UtilitySubNodeType.DecommissionAudio)
                    {
                        AmplifiControlTower.Decommission(DecommissionDuration);
                    }
                    else if (utilityNodeType == UtilitySubNodeType.RestartEngine)
                    {
                        AmplifiControlTower.RestartEngine(DecommissionDuration);
                    }
                    else if (utilityNodeType == UtilitySubNodeType.LockEngine)
                    {
                        AmplifiControlTower.BlockAudioSourceCreation();
                    }
                    else if (utilityNodeType == UtilitySubNodeType.UnlockEngine)
                    {
                        AmplifiControlTower.UnBlockAudioSourceCreation();
                    }

                    if (utilityNodeSingleUse)
                    {
                        Destroy(this);
                    }
                }
                else
                {
                    Debug.LogError("Unsupported AmplifiNodeType selected.");
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (allowedTags.Contains(other.tag) == true || allowedTags.Count == 0)
            {
                if (type == NodeType.Music)
                {
                    if (musicNodeType == MusicSubNodeType.Proximity)
                    {
                        if (overrideTrack != null)
                        {
                            AmplifiEngine.Core.UpdateMusic(overrideTrack, duration, maintain, musicContext);
                        }
                        else
                        {
                            AmplifiEngine.Core.UpdateMusic(previousTrack, duration, maintain, musicContext);
                        }
                    }
                }
                else if (type == NodeType.Snapshot)
                {
                    if (previous == null || mixer == null) { return; }
                    AmplifiEngine.Core.BlendSnapshot(mixer, previous, duration);
                }
                else if (type == NodeType.SFX)
                {
                    if (loopingSfx == true && loopedSoundEffect != null)
                    {
                        GameObject.Destroy(loopedSoundEffect);
                    }
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (allowedTags.Contains(other.tag) == true || allowedTags.Count == 0 && isImploding == false)
            {
                if (type == NodeType.Music)
                {
                    previousTrack = AmplifiEngine.Core.UpdateMusic(music, duration, maintain, musicContext);
                }
                else if (type == NodeType.Ambience)
                {
                    if (ambience == null) { return; }
                    AmplifiEngine.Core.EnableAmbience(gameObject, duration, ambience, ambienceContext);
                    col2D.enabled = false;
                }
                else if (type == NodeType.Snapshot)
                {
                    if (target == null || mixer == null) { return; }
                    AmplifiEngine.Core.BlendSnapshot(mixer, target, duration);
                }
                else if (type == NodeType.SFX)
                {
                    if (soundEffects.Count == 0) { return; }
                    if (sfxNodeType == SFXSubNodeType.Orphan)
                    {
                        if (loopingSfx == false)
                        {
                            AmplifiEngine.Core.InvokeSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                        else
                        {
                            loopedSoundEffect = AmplifiEngine.Core.InvokeLoopingSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                    }
                    else if (sfxNodeType == SFXSubNodeType.ChildOfNode)
                    {
                        if (loopingSfx == false)
                        {
                            AmplifiEngine.Core.InvokeSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                        else
                        {
                            loopedSoundEffect = AmplifiEngine.Core.InvokeLoopingSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                    }
                    else if (sfxNodeType == SFXSubNodeType.ChildOfOther)
                    {
                        if (loopingSfx == false)
                        {
                            AmplifiEngine.Core.InvokeSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                        else
                        {
                            loopedSoundEffect = AmplifiEngine.Core.InvokeLoopingSoundEffect(soundEffects[Random.Range(0, soundEffects.Count)], sfxContext, gameObject.transform, true);
                        }
                    }
                    if (destroy)
                    {
                        Destroy(this);
                    }
                }
                else if (type == NodeType.Utility)
                {
                    if (utilityNodeType == UtilitySubNodeType.DecommissionAudio)
                    {
                        AmplifiControlTower.Decommission(DecommissionDuration);
                    }
                    else if (utilityNodeType == UtilitySubNodeType.RestartEngine)
                    {
                        AmplifiControlTower.RestartEngine(DecommissionDuration);
                    }
                    else if (utilityNodeType == UtilitySubNodeType.LockEngine)
                    {
                        AmplifiControlTower.BlockAudioSourceCreation();
                    }
                    else if (utilityNodeType == UtilitySubNodeType.UnlockEngine)
                    {
                        AmplifiControlTower.UnBlockAudioSourceCreation();
                    }

                    if (utilityNodeSingleUse)
                    {
                        Destroy(this);
                    }
                }
                else
                {
                    Debug.LogError("Unsupported AmplifiNodeType selected.");
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (allowedTags.Contains(other.tag) == true || allowedTags.Count == 0)
            {
                if (type == NodeType.Music)
                {
                    if (musicNodeType == MusicSubNodeType.Proximity)
                    {
                        if (overrideTrack != null)
                        {
                            AmplifiEngine.Core.UpdateMusic(overrideTrack, duration, maintain, musicContext);
                        }
                        else
                        {
                            AmplifiEngine.Core.UpdateMusic(previousTrack, duration, maintain, musicContext);
                        }
                    }
                }
                else if (type == NodeType.Snapshot)
                {
                    if (previous == null || mixer == null) { return; }
                    AmplifiEngine.Core.BlendSnapshot(mixer, previous, duration);
                }
                else if (type == NodeType.SFX)
                {
                    if (loopingSfx == true && loopedSoundEffect != null)
                    {
                        GameObject.Destroy(loopedSoundEffect);
                    }
                }
            }
        }

        private IEnumerator ImplodeNode()
        {
            yield return new WaitForEndOfFrame();
            float time = 0.0f;
            Vector3 initialScale = gameObject.transform.localScale;
            while (gameObject.transform.localScale != Vector3.zero)
            {
                time += Time.unscaledDeltaTime;
                gameObject.transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, time / 1.0f);
                yield return null;
            }
            Destroy(gameObject);
        }
    }   
}
