namespace Amplifi
{

    using UnityEditor;
    using UnityEngine;

    /* All base Amplifi Editor Logic here. */

    public class AmplifiEditorBase : Editor
    {
        private bool showBehavior = false;

        public void SetIcon(string relPath)
        {
            try
            {
                Texture2D icon = Resources.Load<Texture2D>(relPath);
                EditorGUIUtility.SetIconForObject(target, icon);
            }
            catch { }
        }

        public void DrawLabelSection(string title, string description)
        {
            GUIStyle style = new GUIStyle(EditorStyles.label);
            style.fontSize = 9;
            style.wordWrap = true;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.LabelField(description, style, GUILayout.ExpandWidth(true));
            EditorGUILayout.EndVertical();
        }

        public void DrawToggledLabelSection(string title, string description)
        {
            GUIStyle style = new GUIStyle(EditorStyles.label);
            style.fontSize = 9;
            style.wordWrap = true;

            EditorGUILayout.BeginVertical(GUI.skin.box);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.padding = new RectOffset(0, 0, 0, 0);
            if (GUILayout.Button(showBehavior ? "Hide" : "Show", buttonStyle, GUILayout.Width(45), GUILayout.Height(20)))
            {
                showBehavior = !showBehavior;
            }
            EditorGUILayout.EndHorizontal();
            
            if (showBehavior == true)
            {
                EditorGUILayout.LabelField(description, style, GUILayout.ExpandWidth(true));
            }
            EditorGUILayout.EndVertical();
        }

        public void DrawLabelOnly(string title)
        {
            GUIStyle style = new GUIStyle(EditorStyles.label);
            style.fontSize = 9;
            style.wordWrap = true;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.EndVertical();
        }

        public void DrawDefaultProperties()
        {
            SerializedProperty property = serializedObject.GetIterator();
            property.NextVisible(true);
            while (property.NextVisible(false))
            {
                EditorGUILayout.PropertyField(property, true);
            }
            serializedObject.ApplyModifiedProperties();
        }

        public void DrawTargetProperty(string name)
        {
            SerializedProperty property = serializedObject.GetIterator();
            property.NextVisible(true);
            while (property.NextVisible(false))
            {
                if (property.name == name)
                {
                    EditorGUILayout.PropertyField(property, true);
                }
            }
            serializedObject.ApplyModifiedProperties();
        }

    }
}