namespace Expressions
{
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;

    /// <summary>
    /// Manages expressions for a given material, providing functionality to perform
    /// timed actions like blinking and updating the material's properties.
    /// </summary>
    public class ExpressionManager
    {

        /* Class Properties */
        private Expression initial { get; set; }
        private Material material { get; set; }
        private string property { get; set; }
        private float minimum { get; set; }
        private float maximum { get; set; }
        private float duration { get; set; }
        private bool active = false;
        private CancellationTokenSource source;
        private Expression current;

        /// <summary>
        /// Initializes a new instance of the ExpressionManager class.
        /// </summary>
        /// <param name="initial">The initial expression to set.</param>
        /// <param name="material">The material to control.</param>
        /// <param name="property">The name of the property in the material to manipulate.</param>
        /// <param name="minimum">The minimum interval (in seconds) for expression changes.</param>
        /// <param name="maximum">The maximum interval (in seconds) for expression changes.</param>
        /// <param name="duration">The duration (in seconds) for which certain expression actions last.</param>
        public ExpressionManager(GameObject obj, Expression initial, Material material, string property, float minimum, float maximum, float duration)
        {
            this.initial = initial;
            this.property = property;   
            this.minimum = minimum;
            this.maximum = maximum;
            this.duration = duration;
            this.material = GameObject.Instantiate(material);
            this.source = new CancellationTokenSource();
            obj.GetComponent<Renderer>().material = this.material;
            Application.quitting += OnApplicationQuit;
            ExpressionUtils.SetExpression(initial, material, property);
            Start();
        }

        /// <summary>
        /// Asynchronously performs periodic expression-related tasks like blinking.
        /// </summary>
        /// <param name="token">A CancellationToken used to manage task cancellation.</param>
        private async void PerformTask(CancellationToken token)
        {
            try
            {
                while (active == true)
                {
                    await Task.Delay(Mathf.FloorToInt(Random.Range(minimum, maximum) * 1000), token);
                    current = ExpressionUtils.GetExpression(material, property);
                    ExpressionUtils.Blink(material, property);
                    await Task.Delay(Mathf.FloorToInt(duration * 1000));
                    ExpressionUtils.SetExpression(current, material, property);
                }
            }
            catch
            {
                return;
            }
        }

        /// <summary>
        /// Stops the expression manager, halting any ongoing tasks.
        /// </summary>
        public void Stop()
        {
            if (active == true)
            {
                active = false;
            }
        }

        /// <summary>
        /// Starts the expression manager, initiating periodic expression-related tasks.
        /// </summary>
        public void Start()
        {
            if (active == false)
            {
                active = true;
                PerformTask(source.Token);
            }
        }

        /// <summary>
        /// Updates the current expression to a new one, if it differs from the current expression.
        /// </summary>
        /// <param name="expression">The new expression to set.</param>
        public void Update(Expression expression)
        {
            if (expression == current) { return; }
            ExpressionUtils.SetExpression(expression, material, property);
            current = expression;
        }

        /// <summary>
        /// Checks if the expression manager is currently running the blinking task.
        /// </summary>
        /// <returns>True if the blinking feature is active, false otherwise.</returns>
        public bool IsActive()
        {
            return active;
        }

        /// <summary>
        /// Handles application quitting events to cancel any ongoing tasks.
        /// </summary>
        private void OnApplicationQuit()
        {
            source.Cancel();
        }
    }
}
