namespace TCG.Material
{
    using System.Collections.Generic;
    using UnityEngine;

    public class MaterialManager : MonoBehaviour
    {

        [Header("Environmental Material Configuration")]
        [Tooltip("Supply ice materials to this list that should be cached at run-time.")]
        [SerializeField] private List<Material> iceMaterials;
        [Tooltip("Supply mud materials to this list that should be cached at run-time.")]
        [SerializeField] private List<Material> mudMaterials;
        [Tooltip("Supply acid materials to this list that should be cached at run-time.")]
        [SerializeField] private List<Material> acidMaterials;
        [Tooltip("Supply lava materials to this list that should be cached at run-time.")]
        [SerializeField] private List<Material> lavaMaterials;

        public bool IsIceMaterial(Material material)
        {
            return iceMaterials.Contains(material) ? true : false;
        }

        public bool IsMudMaterial(Material material)
        {
            return mudMaterials.Contains(material) ? true : false;
        }

        public bool IsAcidMaterial(Material material)
        {
            return acidMaterials.Contains(material) ? true : false;
        }

        public bool IsLavaMaterial(Material material)
        {
            return lavaMaterials.Contains(material) ? true : false;
        }

    }

}