 /* This class was generated based upon Vault Entity Editor Configurations. */

namespace VDM
{
    using System.Collections.Generic;
    using UnityEngine;
    using System;

    [System.Serializable]
    public class DataEntity
    {

        /* Class Attributes. */
        public Dictionary<string, Vector3> checkpoints { get; set; }
        public List<string> unlockedItems { get; set; }
        public float sfxVolume { get; set; }
        public float musicVolume { get; set; }
        public float ambienceVolume { get; set; }
        public float screenBrightness { get; set; }
        public Vector2Int resolution { get; set; }
        public int inGameTimeSeconds { get; set; }
        public int inGameDays { get; set; }


        /* Overloaded Constructor. */
        public DataEntity(
            Dictionary<string, Vector3> checkpoints,
            List<string> unlockedItems,
            float sfxVolume,
            float musicVolume,
            float ambienceVolume,
            float screenBrightness,
            Vector2Int resolution,
            int inGameTimeSeconds,
            int inGameDays
            )
        {
            this.checkpoints = checkpoints;
            this.unlockedItems = unlockedItems;
            this.sfxVolume = sfxVolume;
            this.musicVolume = musicVolume;
            this.ambienceVolume = ambienceVolume;
            this.screenBrightness = screenBrightness;
            this.resolution = resolution;
            this.inGameTimeSeconds = inGameTimeSeconds;
            this.inGameDays = inGameDays;
        }

        /* Empty Constructor. */
        public DataEntity() {
            this.checkpoints = new Dictionary<string, Vector3> { };
            this.unlockedItems = new List<string>();
            this.sfxVolume = 1;
            this.musicVolume = 1;
            this.ambienceVolume = 1;
            this.screenBrightness = 1;
            this.resolution = new Vector2Int(1920, 1080);
            this.inGameTimeSeconds = 28800;
            this.inGameDays = 1;
        }
    }
};