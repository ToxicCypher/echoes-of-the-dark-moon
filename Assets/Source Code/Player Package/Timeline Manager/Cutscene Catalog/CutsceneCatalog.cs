namespace TCG.Timeline
{

    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(fileName = "Cutscene Catalog", menuName = "Cutscene/Cutscene Catalog")]
    public class CutsceneCatalog : ScriptableObject
    {

        [Header("Item Catalog")]
        [Tooltip("All items that are by default available in this catalog. May be a shop or some other method of getting items.")]
        [SerializeField] private List<Cutscene> catalog;

        public List<Cutscene> GetCutscenes()
        {
            return catalog;
        }

        public Cutscene GetCutsceneByName(string title)
        {
            foreach (Cutscene cutscene in catalog)
            {
                if (cutscene.name == title)
                {
                    return cutscene;
                }
            }
            return null;
        }
    } 
}