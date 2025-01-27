namespace TCG.Timeline
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Cutscene", menuName = "Cutscene/Cutscene")]
    public class Cutscene : ScriptableObject
    {

        /* All possible cutscene content should go here. */

        [Header("Post-cutscene Actions")]
        [Tooltip("This is the cutscene packet that will be invoked which this cutscene completes.")]
        [SerializeField] private Cutscene next;

    }

}