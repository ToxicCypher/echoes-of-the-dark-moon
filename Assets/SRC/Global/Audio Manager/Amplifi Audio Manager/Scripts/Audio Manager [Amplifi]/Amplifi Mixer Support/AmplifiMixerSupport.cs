namespace Amplifi
{

using UnityEngine.Audio;
using UnityEngine;

    public static class AmplifiMixerSupport
    {
        #region Function Documentation
        /// <summary>
        /// Retrieves an AudioMixer by searching for a specified pattern in the Resources directory.
        /// </summary>
        /// <param name="pattern">The pattern to search for in the AudioMixer names.</param>
        /// <returns>
        /// The AudioMixer found by the specified pattern. Returns the first match if multiple AudioMixers are found.
        /// Returns null if no matches are found.
        /// </returns>
        #endregion  
        public static AudioMixer GetAudioMixerByName(string pattern)
        {
            AudioMixer[] candidates = Resources.LoadAll<AudioMixer>(pattern);
            if (candidates.Length == 1)
            {
                return candidates[0];
            }
            else if (candidates.Length > 0)
            {
                Debug.LogWarning($"Multiple AudioMixer's found when searching with the pattern \"{pattern}\". Returning index [0] by default.");
                return candidates[0];
            }
            else
            {
                Debug.LogWarning($"No AudioMixer containing the pattern \"{pattern}\" found, make sure the AudioMixer is located in a 'Resources' directory. Returning null by default.");
                return null;
            }
        }


        #region Function Documentation
        /// <summary>
        /// Retrieves an AudioMixerGroup from a specified AudioMixer by searching for a pattern.
        /// </summary>
        /// <param name="mixer">The AudioMixer to search within.</param>
        /// <param name="pattern">The pattern to search for in the AudioMixerGroup names.</param>
        /// <returns>
        /// The AudioMixerGroup found by the specified pattern. Returns the first match if multiple groups are found.
        /// Returns null if no matches are found.
        /// </returns>
        #endregion  
        public static AudioMixerGroup GetAudioMixerGroupByName(AudioMixer mixer, string pattern)
        {
            AudioMixerGroup[] candidates = mixer.FindMatchingGroups(pattern);
            if (candidates.Length == 1)
            {
                return candidates[0];
            }
            else if (candidates.Length > 0)
            {
                Debug.LogWarning($"AudioMixer {mixer.name} contains multiple AudioMixerGroup matching the pattern {pattern}. Returning index [0] by default.");
                return candidates[0];
            }
            else
            {
                Debug.LogWarning($"AudioMixer {mixer.name} does not contain an AudioMixerGroup matching the pattern {pattern}. Returning null by default.");
                return null;
            }
        }

        #region Function Documentation
        /// <summary>
        /// Retrieves an AudioMixerSnapshot from a specified AudioMixer by searching for a pattern.
        /// </summary>
        /// <param name="mixer">The AudioMixer to search within.</param>
        /// <param name="pattern">The pattern to search for in the AudioMixerSnapshot names.</param>
        /// <returns>
        /// The AudioMixerSnapshot found by the specified pattern. Returns null if no matches are found.
        /// </returns>
        #endregion  
        public static AudioMixerSnapshot GetAudioMixerSnapshotByName(AudioMixer mixer, string pattern)
        {
            AudioMixerSnapshot snapshot = mixer.FindSnapshot(pattern);
            if (snapshot != null)
            {
                return snapshot;
            }
            else
            {       
                Debug.LogWarning($"AudioMixer {mixer.name} did not contain a Snapshot by the title {pattern}. Returning null by default.");
                return null;
            }
        }
    }
}