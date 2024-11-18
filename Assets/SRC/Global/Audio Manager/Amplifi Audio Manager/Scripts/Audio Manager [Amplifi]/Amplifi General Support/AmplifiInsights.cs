namespace Amplifi
{
    using System.Collections.Generic;
    using UnityEngine;

    public class AmplifiInsights : MonoBehaviour
    {
        [Tooltip("Amplifi Sound effects currently registered in the sound effect registry.")]
        [SerializeField] private List<string> soundEffectRegistry;
        [Tooltip("Currently monitored Amplifi AudioSources in the active scene.")]
        [SerializeField] private List<string> audioSourceRegistry;
        [Tooltip("Currently monitored Amplifi Coroutines in the active scene.")]
        [SerializeField] private List<string> coroutineRegistry;

        private void LateUpdate()
        {
            soundEffectRegistry = AmplifiEngine.Core.GetSoundEffectRegistry().GetRecords();
            audioSourceRegistry = AmplifiEngine.Core.GetAudioSourceRegistry().RegistryToString(key: true, value: true);
            coroutineRegistry = AmplifiEngine.Core.GetCoroutineRegistry().RegistryToString(key: true, value: true);
        }
    }
}

