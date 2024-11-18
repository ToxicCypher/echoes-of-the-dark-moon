namespace Expressions
{

    using UnityEngine;

    public class ExpressionManagerDebugger : MonoBehaviour
    {

        [Header("Material Definition")]
        [Tooltip("The material that contains the expressions texture.")]
        [SerializeField] private Material material;
        [Tooltip("The name of the material property that contains the texture.")]
        [SerializeField] private string property;

        [Header("Blinking Parameters")]
        [Tooltip("The minimum duration in seconds, between blinks.")]
        [Range(0,5)]
        [SerializeField] private float minimumBlinkInterval;
        [Tooltip("The maximum duration in seconds, between blinks.")]
        [Range(0, 5)]
        [SerializeField] private float maximumBlinkInterval;
        [Tooltip("The total duration of a blink in seconds.")]
        [Range(0, 5)]
        [SerializeField] private float blinkDuration;

        [Header("Expression")]
        [Tooltip("The active expression.")]
        [SerializeField] private Expression expression;
        private Expression previous;

        ExpressionManager exp;

        void Start()
        {
            exp = new ExpressionManager(gameObject, expression, material, property, minimumBlinkInterval, maximumBlinkInterval, blinkDuration);
            previous = expression;
        }

        private void Update()
        {
            if (previous != expression)
            {
                previous = expression;
                exp.Update(expression);
            }
        }
    }
}
