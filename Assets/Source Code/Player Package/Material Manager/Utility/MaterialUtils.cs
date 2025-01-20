namespace TCG.Material
{
    using System.Collections.Generic;
    using UnityEngine;

    public static class MaterialUtils
    {

        public static Material GetMaterialByName(string name)
        {
            Material material = Resources.Load<Material>(name);
            if (material != null)
            {
                return material;
            }
            else
            {
                /* If all efforts fail. */
                throw new System.Exception($"The provided material name {name} is not cached.");
            }
        }

        public static List<Material> GetMaterialsFromObject(GameObject target, bool children = true)
        {
            List<Material> discovered = new List<Material>();

            /* Check Children for Materials. */
            if (children)
            {
                Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
                foreach (Renderer value in renderers)
                {
                    discovered.AddRange(value.materials);
                }
            }

            /* Then check root for Materials. */
            Renderer renderer;
            if (target.TryGetComponent<Renderer>(out renderer))
            {
                discovered.AddRange(renderer.materials);
            }

            /* De-duplicate discovery. */
            HashSet<Material> deduped = new HashSet<Material>(discovered);
            discovered = new List<Material>(deduped);

            return discovered;
        }

        public static Material InstanceMaterial(Material material)
        {
            /* Isntance the material. */
            Material instanced = new Material(material);
            return instanced;
        }

        public static void AlterMatrix4x4(Material material, string property, Matrix4x4 value)
        {
            material.SetMatrix(property, value);
        }

        public static void AlterInt(Material material, string property, int value)
        {
            material.SetInt(property, value);
        }

        public static void AlterFloat(Material material, string property, float value)
        {
            material.SetFloat(property, value);
        }

        public static void AlterVector4(Material material, string property, Vector4 value)
        {
            material.SetVector(property, value);
        }

        public static void AlterTexture(Material material, string property, Texture value)
        {
            material.SetTexture(property, value);
        }

        public static void AlterColor(Material material, string property, Color value)
        {
            material.SetColor(property, value);
        }

    }

}