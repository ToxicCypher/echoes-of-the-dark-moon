namespace Amplifi
{
    using System.Collections.Generic;
    using UnityEngine;
    using System;

    /*
     Monitor all active Coroutines in scene.

     SFX Coroutines are coupled with their active AudioSources via the registry key (GUID)
     Ambience Coroutines are coupled with their active AudioSources via the registry key (GUID)
     Music Coroutines are coupled with their active AudioSources via the registry key (GUID)
     */

    public class CoroutineRegistry
    {
        private Dictionary<Guid, Coroutine> register;

        public CoroutineRegistry()
        {
            register = new Dictionary<Guid, Coroutine>();
        }

        public void Record(Guid guid, Coroutine coroutine)
        {
            if (register.ContainsKey(guid))
            {
                Debug.LogWarning($"The CoroutineRegistry already contains the GUID: {guid}");
                return;
            }
            register.Add(guid, coroutine);
        }

        public void Remove(Guid guid)
        {
            register.Remove(guid);
        }

        public Coroutine GetRegistrant(Guid guid, bool unregister = false)
        {
            Debug.Log(guid);
            if (register.ContainsKey(guid))
            {
                Coroutine coroutine = register[guid];
                if (unregister)
                {
                    Remove(guid);
                }
                return coroutine;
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

        public List<Coroutine> GetCoroutines()
        {
            List<Coroutine> coroutines = new List<Coroutine>();
            if (register.Count > 0)
            {
                foreach (Coroutine coroutine in register.Values)
                {
                    if (coroutine != null)
                    {
                        coroutines.Add(coroutine);
                    }
                }
            }
            return coroutines;
        }

        public Dictionary<Guid, Coroutine> GetRegistry()
        {
            return register;
        }

        public List<string> RegistryToString(bool key = true, bool value = true)
        {
            List<string> records = new List<string>();
            if (register.Count > 0)
            {
                foreach (var k in register.Keys)
                {
                    if (register[k] != null)
                    {
                        records.Add($"{(key == true ? k : "")}{(key == true && value == true ? "-" : "")}{(value == true ? register[k] : "")}");
                    }
                }
            }
            return records;
        }
    }
}
