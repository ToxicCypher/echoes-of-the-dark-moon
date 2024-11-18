namespace Expressions
{
    using UnityEngine;

    /// <summary>
    /// A utility class that provides methods to manage expressions by adjusting
    /// UV offsets for material textures in Unity.
    /// </summary>
    public static class ExpressionUtils
    {

        /* Offset Declarations */
        private static Vector2 NEUTRAL_UV_OFFSET = new Vector2(0, 0);
        private static Vector2 HAPPY_UV_OFFSET = new Vector2(0.25f, 0);
        private static Vector2 SAD_UV_OFFSET = new Vector2(0.5f, 0);
        private static Vector2 SURPRISE_UV_OFFSET = new Vector2(0.75f, 0);
        private static Vector2 ANGER_UV_OFFSET = new Vector2(0, -0.25f);
        private static Vector2 FEAR_UV_OFFSET = new Vector2(0.25f, -0.25f);
        private static Vector2 DISGUST_UV_OFFSET = new Vector2(0.5f, -0.25f);
        private static Vector2 CUSTOM1_UV_OFFSET = new Vector2(0.75f, -0.25f);
        private static Vector2 CUSTOM2_UV_OFFSET = new Vector2(0, -0.5f);
        private static Vector2 CUSTOM3_UV_OFFSET = new Vector2(0.25f, -0.5f);
        private static Vector2 CUSTOM4_UV_OFFSET = new Vector2(0.5f, -0.5f);
        private static Vector2 CUSTOM5_UV_OFFSET = new Vector2(0.75f, -0.5f);
        private static Vector2 CUSTOM6_UV_OFFSET = new Vector2(0, -0.75f);
        private static Vector2 CUSTOM7_UV_OFFSET = new Vector2(0.25f, -0.75f);
        private static Vector2 CUSTOM8_UV_OFFSET = new Vector2(0.5f, -0.75f);
        private static Vector2 ASLEEP_UV_OFFSET = new Vector2(0.75f, -0.75f);
        private static Vector2 BLINK_UV_OFFSET = new Vector2(0.75f, -0.75f);

        /// <summary>
        /// Sets the expression for the given material by changing its texture offset.
        /// </summary>
        /// <param name="expression">The expression to apply (enum type).</param>
        /// <param name="material">The material whose texture will be adjusted.</param>
        /// <param name="property">The property name of the texture to be modified. Defaults to "_MainTex".</param>
        public static void SetExpression(Expression expression, Material material, string property = "_MainTex")
        {
            switch (expression)
            {
                case Expression.NEUTRAL:
                    material.SetTextureOffset(property, NEUTRAL_UV_OFFSET);
                    break;
                case Expression.HAPPY:
                    material.SetTextureOffset(property, HAPPY_UV_OFFSET);
                    break;
                case Expression.ANGER:
                    material.SetTextureOffset(property, ANGER_UV_OFFSET);
                    break;
                case Expression.SAD:
                    material.SetTextureOffset(property, SAD_UV_OFFSET);
                    break;
                case Expression.SURPRISE:
                    material.SetTextureOffset(property, SURPRISE_UV_OFFSET);
                    break;
                case Expression.FEAR:
                    material.SetTextureOffset(property, FEAR_UV_OFFSET);
                    break;
                case Expression.DISGUST:
                    material.SetTextureOffset(property, DISGUST_UV_OFFSET);
                    break;
                case Expression.ASLEEP:
                    material.SetTextureOffset(property, ASLEEP_UV_OFFSET);
                    break;
                case Expression.CUSTOM1:
                    material.SetTextureOffset(property, CUSTOM1_UV_OFFSET);
                    break;
                case Expression.CUSTOM2:
                    material.SetTextureOffset(property, CUSTOM2_UV_OFFSET);
                    break;
                case Expression.CUSTOM3:
                    material.SetTextureOffset(property, CUSTOM3_UV_OFFSET);
                    break;
                case Expression.CUSTOM4:
                    material.SetTextureOffset(property, CUSTOM4_UV_OFFSET);
                    break;
                case Expression.CUSTOM5:
                    material.SetTextureOffset(property, CUSTOM5_UV_OFFSET);
                    break;
                case Expression.CUSTOM6:
                    material.SetTextureOffset(property, CUSTOM6_UV_OFFSET);
                    break;
                case Expression.CUSTOM7:
                    material.SetTextureOffset(property, CUSTOM7_UV_OFFSET);
                    break;
                case Expression.CUSTOM8:
                    material.SetTextureOffset(property, CUSTOM8_UV_OFFSET);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Sets the material's texture to a 'blink' state by adjusting its UV offset.
        /// </summary>
        /// <param name="material">The material to blink.</param>
        /// <param name="property">The property name of the texture to blink. Defaults to "_MainTex".</param>
        public static Expression GetExpression(Material material, string property)
        {
            Vector2 offset = material.GetTextureOffset(property);
            if (offset == NEUTRAL_UV_OFFSET)
            {
                return Expression.NEUTRAL;
            }
            else if (offset == HAPPY_UV_OFFSET)
            {
                return Expression.HAPPY;
            }
            else if (offset == ANGER_UV_OFFSET)
            {
                return Expression.ANGER;
            }
            else if (offset == SAD_UV_OFFSET)
            {
                return Expression.SAD;
            }
            else if (offset == SURPRISE_UV_OFFSET)
            {
                return Expression.SURPRISE;
            }
            else if (offset == FEAR_UV_OFFSET)
            {
                return Expression.FEAR;
            }
            else if (offset == DISGUST_UV_OFFSET)
            {
                return Expression.DISGUST;
            }
            else if (offset == ASLEEP_UV_OFFSET)
            {
                return Expression.ASLEEP;
            }
            else if (offset == CUSTOM1_UV_OFFSET)
            {
                return Expression.CUSTOM1;
            }
            else if (offset == CUSTOM2_UV_OFFSET)
            {
                return Expression.CUSTOM2;
            }
            else if (offset == CUSTOM3_UV_OFFSET)
            {
                return Expression.CUSTOM3;
            }
            else if (offset == CUSTOM4_UV_OFFSET)
            {
                return Expression.CUSTOM4;
            }
            else if (offset == CUSTOM5_UV_OFFSET)
            {
                return Expression.CUSTOM5;
            }
            else if (offset == CUSTOM6_UV_OFFSET)
            {
                return Expression.CUSTOM6;
            }
            else if (offset == CUSTOM7_UV_OFFSET)
            {
                return Expression.CUSTOM7;
            }
            else if (offset == CUSTOM8_UV_OFFSET)
            {
                return Expression.CUSTOM8;
            }
            else
            {
                throw new System.Exception("Current texture offset is not supported.");
            }
        }

        public static void Blink(Material material, string property)
        {
            material.SetTextureOffset(property, BLINK_UV_OFFSET);
        }
    }
}