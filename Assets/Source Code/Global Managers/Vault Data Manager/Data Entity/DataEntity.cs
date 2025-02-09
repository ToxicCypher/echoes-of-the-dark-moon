 /* This class was generated based upon Vault Entity Editor Configurations. */

namespace VDM
{
    using System.Collections.Generic;
    using System;
    using UnityEngine;
    using TCG.Scenes;

    [System.Serializable]
    public class DataEntity
    {

        /* Game Settings Attributes */
        public float sfxVolume { get; set; }
        public float musicVolume { get; set; }
        public float ambienceVolume { get; set; }
        public float screenBrightness { get; set; }
        public Vector2Int resolution { get; set; }

        /* World Data */
        public string lastWorldLoaded { get; set; }
        public string lastSceneLoaded { get; set; }
        public Vector3 lastSpawnPosition { get; set; }
        public Quaternion lastSpawnRotation { get; set; }

        /* Overloaded Constructor. */
        public DataEntity(
            List<string> unlockedItems,
            float sfxVolume,
            float musicVolume,
            float ambienceVolume,
            float screenBrightness,
            Vector2Int resolution,
            string lastWorldLoaded,
            string lastSceneLoaded,
            Vector3 lastSpawnPosition,
            Quaternion lastSpawnRotation
            )
        {
            this.sfxVolume = sfxVolume;
            this.musicVolume = musicVolume;
            this.ambienceVolume = ambienceVolume;
            this.screenBrightness = screenBrightness;
            this.resolution = resolution;
            this.lastWorldLoaded = lastWorldLoaded;
            this.lastSceneLoaded = lastSceneLoaded;
            this.lastSpawnPosition = lastSpawnPosition;
            this.lastSpawnRotation = lastSpawnRotation;
        }

        /* Empty Constructor. */
        public DataEntity() {
            this.sfxVolume = 1;
            this.musicVolume = 1;
            this.ambienceVolume = 1;
            this.screenBrightness = 1;
            this.resolution = new Vector2Int(1920, 1080);
            this.lastWorldLoaded = "";
            this.lastSceneLoaded = "";
            this.lastSpawnPosition = Vector3.zero;
            this.lastSpawnRotation = Quaternion.identity;
        }
    }
};