namespace Amplifi
{
    using UnityEditor;

    [CustomEditor(typeof(AmplifiInsights))]
    public class AmplifiInsightsEditor : AmplifiEditorBase
    {
        public void OnEnable()
        {
            SetIcon("Icons/Insights Icon");
        }

        public override void OnInspectorGUI()
        {
            DrawLabelSection("Insights", "The AmplifiInsights component is a tool that allows developers to peer into some backend activities taking place in the Amplifi engine. This component is not required and may be safely removed.");
            DrawDefaultProperties();
        }
    }
}