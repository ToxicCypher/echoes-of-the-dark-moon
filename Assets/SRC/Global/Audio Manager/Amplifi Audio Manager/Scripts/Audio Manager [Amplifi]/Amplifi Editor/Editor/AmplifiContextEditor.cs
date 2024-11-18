namespace Amplifi
{
    using UnityEditor;
    using UnityEngine;

    [CustomEditor(typeof(AmplifiContext))]
    public class AmplifiContextEditor : AmplifiEditorBase
    {
        public void OnEnable()
        {
            SetIcon("Icons/Context Icon");
        }

        public override void OnInspectorGUI()
        {
            AmplifiContext context = (AmplifiContext)target;

            Undo.RecordObject(context, $"Update {context.name}");

            context.type = (AmplifiContextType)EditorGUILayout.EnumPopup("", context.type);

            switch (context.type)
            {
                case AmplifiContextType.Music:
                    DrawLabelSection("Context", "The AmplifiContext configuration for Music. This object provides configuration values for the target audio type which affects the behavior or the target audio source.");
                    DrawLabelOnly("Audio Configuration");
                    DrawTargetProperty("priority");
                    DrawTargetProperty("scrub");
                    DrawTargetProperty("volume");
                    DrawTargetProperty("stereoPan");
                    context.spacialBlend = 0.0f;
                    DrawTargetProperty("reverbZoneMix");
                    DrawTargetProperty("bypassReverbZones");
                    DrawTargetProperty("bypassEffects");
                    DrawTargetProperty("bypassListenerEffects");
                    DrawTargetProperty("ignoreListenerPause");
                    DrawTargetProperty("ignoreListenerVolume");
                    DrawTargetProperty("mute");
                    DrawTargetProperty("loop");
                    DrawTargetProperty("adjustablePitch");
                    context.adjustablePitch = EditorGUILayout.Toggle(new GUIContent("Custom Pitch", "If true, the pitch of the AudioSource will be adjusted according to the values provided. If the minimum and maximum values varie, the pitch will be randomly selected within the bounds provided."), context.adjustablePitch);
                    if (context.adjustablePitch == true)
                    {
                        EditorGUILayout.BeginVertical(GUI.skin.box);
                        context.minimumPitch = EditorGUILayout.Slider(new GUIContent("Minimum Pitch", "The lowest pitch the target AudioSource can be."), context.minimumPitch, -3.0f, 3.0f);
                        context.maximumPitch = EditorGUILayout.Slider(new GUIContent("Maximum Pitch", "The highest pitch the target AudioSource can be."), context.maximumPitch, -3.0f, 3.0f);
                        EditorGUILayout.EndVertical();
                    }
                    EditorGUILayout.Space(10);

                    if (context.spacialBlend != 0.0f)
                    {
                        DrawLabelOnly("3D Sound Configuration");
                        DrawTargetProperty("dopplerLevel");
                        DrawTargetProperty("spread");
                        DrawTargetProperty("volumeRolloff");
                        DrawTargetProperty("minimumDistance");
                        DrawTargetProperty("maximumDistance");
                        EditorGUILayout.Space(10);
                    }

                    DrawLabelOnly("Mixer Configuration");
                    DrawTargetProperty("mixerGroup");
                    break;

                case AmplifiContextType.Ambience:
                    DrawLabelSection("Context", "The AmplifiContext configuration for Ambience. This object provides configuration values for the target audio type which affects the behavior or the target audio source.");
                    DrawLabelOnly("Audio Configuration");
                    DrawTargetProperty("priority");
                    DrawTargetProperty("scrub");
                    DrawTargetProperty("volume");
                    DrawTargetProperty("stereoPan");
                    DrawTargetProperty("spacialBlend");
                    DrawTargetProperty("reverbZoneMix");
                    DrawTargetProperty("bypassReverbZones");
                    DrawTargetProperty("bypassEffects");
                    DrawTargetProperty("bypassListenerEffects");
                    DrawTargetProperty("ignoreListenerPause");
                    DrawTargetProperty("ignoreListenerVolume");
                    DrawTargetProperty("mute");
                    DrawTargetProperty("loop");
                    DrawTargetProperty("adjustablePitch");
                    context.adjustablePitch = EditorGUILayout.Toggle(new GUIContent("Custom Pitch", "If true, the pitch of the AudioSource will be adjusted according to the values provided. If the minimum and maximum values vary, the pitch will be randomly selected within the bounds provided."), context.adjustablePitch);
                    if (context.adjustablePitch == true)
                    {
                        EditorGUILayout.BeginVertical(GUI.skin.box);
                        context.minimumPitch = EditorGUILayout.Slider(new GUIContent("Minimum Pitch", "The lowest pitch the target AudioSource can be."), context.minimumPitch, -3.0f, 3.0f);
                        context.maximumPitch = EditorGUILayout.Slider(new GUIContent("Maximum Pitch", "The highest pitch the target AudioSource can be."), context.maximumPitch, -3.0f, 3.0f);
                        EditorGUILayout.EndVertical();
                    }
                    EditorGUILayout.Space(10);

                    if (context.spacialBlend != 0.0f)
                    {
                        DrawLabelOnly("3D Sound Configuration");
                        DrawTargetProperty("dopplerLevel");
                        DrawTargetProperty("spread");
                        DrawTargetProperty("volumeRolloff");
                        DrawTargetProperty("minimumDistance");
                        DrawTargetProperty("maximumDistance");
                        EditorGUILayout.Space(10);
                    }
                    DrawLabelOnly("Mixer Configuration");
                    DrawTargetProperty("mixerGroup");
                    break;

                case AmplifiContextType.SFX:
                    DrawLabelSection("Context", "The AmplifiContext configuration for SFX. This object provides configuration values for the target audio type which affects the behavior or the target audio source.");
                    DrawLabelOnly("Audio Configuration");
                    DrawTargetProperty("priority");
                    DrawTargetProperty("volume");
                    DrawTargetProperty("stereoPan");
                    DrawTargetProperty("spacialBlend");
                    DrawTargetProperty("reverbZoneMix");
                    DrawTargetProperty("bypassReverbZones");
                    DrawTargetProperty("bypassEffects");
                    DrawTargetProperty("bypassListenerEffects");
                    DrawTargetProperty("ignoreListenerPause");
                    DrawTargetProperty("ignoreListenerVolume");
                    DrawTargetProperty("mute");
                    DrawTargetProperty("ignoreDuplicateLimit");
                    DrawTargetProperty("adjustablePitch");
                    context.adjustablePitch = EditorGUILayout.Toggle(new GUIContent("Custom Pitch", "If true, the pitch of the AudioSource will be adjusted according to the values provided. If the minimum and maximum values varie, the pitch will be randomly selected within the bounds provided."), context.adjustablePitch);
                    if (context.adjustablePitch == true)
                    {
                        EditorGUILayout.BeginVertical(GUI.skin.box);
                        context.minimumPitch = EditorGUILayout.Slider(new GUIContent("Minimum Pitch", "The lowest pitch the target AudioSource can be."), context.minimumPitch, -3.0f, 3.0f);
                        context.maximumPitch = EditorGUILayout.Slider(new GUIContent("Maximum Pitch", "The highest pitch the target AudioSource can be."), context.maximumPitch, -3.0f, 3.0f);
                        EditorGUILayout.EndVertical();
                    }
                    EditorGUILayout.Space(10);

                    if (context.spacialBlend != 0.0f)
                    {
                        DrawLabelOnly("3D Sound Configuration");
                        DrawTargetProperty("dopplerLevel");
                        DrawTargetProperty("spread");
                        DrawTargetProperty("volumeRolloff");
                        DrawTargetProperty("minimumDistance");
                        DrawTargetProperty("maximumDistance");
                        EditorGUILayout.Space(10);
                    }

                    DrawLabelOnly("Mixer Configuration");
                    DrawTargetProperty("mixerGroup");
                    break;
            }
        }
    }
}