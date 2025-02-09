 /* This class was generated based upon Vault Entity Editor Configurations. */

namespace VDM
{
    using System.Collections.Generic;
    using System;
    using UnityEngine;

    [System.Serializable]
    public class DataEntity
    {

        /* Game Settings Attributes */
        public float sfxVolume { get; set; }
        public float musicVolume { get; set; }
        public float ambienceVolume { get; set; }
        public float screenBrightness { get; set; }
        public Vector2Int resolution { get; set; }

        /* Temporal System Attributes */
        public int inGameTimeOfDay { get; set; }
        public string currentTimeOfDay { get; set; }
        public int inGameDays { get; set; }
        public string currentWeatherCondition { get; set; }

        /* Inventory */
        public List<Tuple<string, int>> inventory { get; set; }

        /* World Data */
        public Dictionary<TCG.Scenes.World, string> worlds { get; set; }


        /* Overloaded Constructor. */
        public DataEntity(
            List<string> unlockedItems,
            float sfxVolume,
            float musicVolume,
            float ambienceVolume,
            float screenBrightness,
            Vector2Int resolution,
            int inGameTimeOfDay,
            string currentTimeOfDay,
            int inGameDays,
            string currentWeatherCondition,
            List<Tuple<string, int>> inventory,
            Dictionary<TCG.Scenes.World, string> worlds
            )
        {
            this.sfxVolume = sfxVolume;
            this.musicVolume = musicVolume;
            this.ambienceVolume = ambienceVolume;
            this.screenBrightness = screenBrightness;
            this.resolution = resolution;
            this.inGameTimeOfDay = inGameTimeOfDay;
            this.currentTimeOfDay = currentTimeOfDay;
            this.inGameDays = inGameDays;
            this.currentWeatherCondition = currentWeatherCondition;
            this.inventory = inventory;
            this.worlds = worlds;
        }

        /* Empty Constructor. */
        public DataEntity() {
            this.sfxVolume = 1;
            this.musicVolume = 1;
            this.ambienceVolume = 1;
            this.screenBrightness = 1;
            this.resolution = new Vector2Int(1920, 1080);
            this.inGameTimeOfDay = 28800;
            this.currentTimeOfDay = "Morning";
            this.inGameDays = 1;
            this.currentWeatherCondition = "Clear";
            this.inventory = new List<Tuple<string, int>> { };
            this.worlds = new Dictionary<TCG.Scenes.World, string> { };
        }
    }
};