namespace Amplifi
{
    using System.Collections.Generic;
    using UnityEngine;
    using System;

    /*
     Monitor all active AudioSources in scene.
     This module is used as a means to lower and raise volume for all available AudioSources at once.

     SFX AudioSources are coupled with their active Coroutines via the registry key (GUID)
     Ambience AudioSources are coupled with their active Coroutines via the registry key (GUID)
     Music AudioSources are coupled with their active Coroutines via the registry key (GUID)
     */

    public class AudioSourceRegistry
    {
        private Dictionary<Guid, AudioSource> register;

        public AudioSourceRegistry() {
            register = new Dictionary<Guid, AudioSource>();
        }

        public void Record(Guid guid, AudioSource source)
        {
            if (register.ContainsKey(guid))
            {
                Debug.LogWarning($"The AudioSourceRegistry already contains the GUID: {guid}");
                return;
            }
            register.Add(guid, source);
        }

        public void Remove(Guid guid)
        {
            if (register.ContainsKey(guid))
            {
                register.Remove(guid);
            }
            else
            {
                Debug.LogWarning($"The AudioSourceRegistry does not contain the GUID: {guid}");
            }
        }

        public AudioSource GetRegistrant(Guid guid, bool unregister = false)
        {
            if (register.ContainsKey(guid))
            {
                AudioSource source = register[guid];
                if (unregister)
                {
                    Remove(guid);
                }
                return source;
            }
            else
            {
                return null;
            }
        }

        public void ClearRegister()
        {
            register.Clear();
        }

        public List<AudioSource> GetAudioSources()
        {
            List<AudioSource> sources = new List<AudioSource>();
            if (register.Count > 0)
            {
                foreach (AudioSource source in register.Values)
                {
                    if (source != null)
                    {
                        sources.Add(source);
                    }
                }
            }
            return sources;
        }

        public Dictionary<Guid, AudioSource> GetRegistry()
        {
            return register;
        }

        public List<string> RegistryToString(bool key = true, bool value = true)
        {
            List<string> record = new List<string>();
            if (register.Count > 0)
            {
                foreach (var k in register.Keys)
                {
                    if (register[k] != null)
                    {
                        record.Add($"{(key == true ? k : "")}{(key == true && value == true ? "-" : "")}{(value == true ? register[k] : "")}");
                    }
                }
            }
            return record;
        }
    }
}