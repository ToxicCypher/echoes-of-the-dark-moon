namespace Amplifi
{
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.Audio;

    [CustomEditor(typeof(AmplifiEngine))]
    public class AmplifiEngineEditor : AmplifiEditorBase
    {
        public void OnEnable()
        {
            SetIcon("Icons/Engine Icon");
        }

        public override void OnInspectorGUI()
        {
            AmplifiEngine amplifi = (AmplifiEngine)target;

            Undo.RecordObject(amplifi, $"Update {amplifi.name}");

            DrawLabelSection("Configuration", "The Amplifi configuration for the current scene. These values provid a basis for the overall behavior of Amplifi in the current context.");

            amplifi.baseSnapshot = (AudioMixerSnapshot)EditorGUILayout.ObjectField(new GUIContent("Default Snapshot", "The default AudioMixerSnapshot for the active scene."), amplifi.baseSnapshot, typeof(AudioMixerSnapshot), false);
            amplifi.baseTrack = (AudioClip)EditorGUILayout.ObjectField(new GUIContent("Default Music", "The default AudioClip (Music Track) for the active scene. This AudioClip will be instantiated at run-time and will be reverted to unless otherwise specified when the current Music nodes is destroyed. This value may be null, resulting in silence."), amplifi.baseTrack, typeof(AudioClip), false);
            amplifi.baseTrackContext = (AmplifiContext)EditorGUILayout.ObjectField(new GUIContent("Default Context", "The default AmplifiContext used to apply configuration to the default track."), amplifi.baseTrackContext, typeof(AmplifiContext), false);
            amplifi.initialAudioEscalation = EditorGUILayout.Slider(new GUIContent("Initial Audio Escalation", "The speed at which the base track volume is initially smoothed into its target volume."), amplifi.initialAudioEscalation, 0.0f, 10.0f);
            amplifi.duplicateLimit = EditorGUILayout.IntSlider(new GUIContent("SFX Duplicate Limit", "Specifies the number of duplicate SFX clips of the same title that can be instanced at a time. For unlimited duplicates, set this value to 0."), amplifi.duplicateLimit, 0, 100);
        }
    }
}