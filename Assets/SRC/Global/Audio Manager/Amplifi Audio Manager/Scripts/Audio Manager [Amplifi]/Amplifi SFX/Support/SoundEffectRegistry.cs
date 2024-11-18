namespace Amplifi
{
    using System.Collections.Generic;
    using UnityEngine;

    /*
     Monitor the currently instanced SFX.
     */

    public class SoundEffectRegistry
    {
        private List<string> register;

        public SoundEffectRegistry() {
            register = new List<string>();
        }

        public void Record(string clip)
        {
            register.Add(clip);
        }

        public void Remove(string clip)
        {
            register.Remove(clip);
        }

        public void ClearRegister()
        {
            register.Clear();
        }

        public bool IsEligible(string clip, AmplifiContext context, int duplicateLimit)
        {
            if (context != null)
            {
                if (context.GetIgnoreDuplicateLimit() == true) { return true; }
            }
            if (duplicateLimit == 0) { return true; }
            int counter = 0;
            foreach (string entry in register)
            {
                if (entry == clip)
                {
                    counter++;
                }
            }
            if (counter >= duplicateLimit)
            {
                Debug.LogWarning($"{duplicateLimit} AudioClip(s) with name {clip} are already playing, skipping SFX instancing.");
                return false;
            }
            else
            {
                return true;
            }
        }

        public List<string> GetRecords()
        {
            return register;
        }
    }
}