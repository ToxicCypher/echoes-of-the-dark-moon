namespace Amplifi
{
    using Unity.VisualScripting;
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.Audio;

    [CustomEditor(typeof(AmplifiNode))]
    public class AmplifiNodeEditor : AmplifiEditorBase
    {

        public void OnEnable()
        {
            SetIcon("Icons/Node Icon");
        }

        public override void OnInspectorGUI ()
        {
            AmplifiNode node = (AmplifiNode)target;

            Undo.RecordObject(node, $"Update {node.name}");

            if (node.type == NodeType.Music)
            {
                EditorGUILayout.BeginHorizontal();
                node.type = (NodeType)EditorGUILayout.EnumPopup("", node.type);
                node.musicNodeType = (MusicSubNodeType)EditorGUILayout.EnumPopup(new GUIContent("", "The behavior rule set that this Amplifi [Music] Node will adhere to."), node.musicNodeType);
                EditorGUILayout.EndHorizontal();
            }
            else if (node.type == NodeType.SFX)
            {
                EditorGUILayout.BeginHorizontal();
                node.type = (NodeType)EditorGUILayout.EnumPopup("", node.type);
                node.sfxNodeType = (SFXSubNodeType)EditorGUILayout.EnumPopup(new GUIContent("", "The behavior rule set that this Amplifi [SFX] Node will adhere to."), node.sfxNodeType);
                EditorGUILayout.EndHorizontal();
            }
            else if (node.type == NodeType.Utility)
            {
                EditorGUILayout.BeginHorizontal();
                node.type = (NodeType)EditorGUILayout.EnumPopup("", node.type);
                node.utilityNodeType = (UtilitySubNodeType)EditorGUILayout.EnumPopup(new GUIContent("", "The behavior rule set that this Amplifi [Utility] Node will adhere to."), node.utilityNodeType);
                EditorGUILayout.EndHorizontal();
            }

            else
            {
                node.type = (NodeType)EditorGUILayout.EnumPopup("", node.type);
            }

            GenerateBehaviorBlock(node);

            EditorGUILayout.Space(10);
             switch (node.type)
             {
                case NodeType.Music:
                    node.music = (AudioClip)EditorGUILayout.ObjectField(new GUIContent("Music Track", "The AudioClip that plays when this Node detects the player."), node.music, typeof(AudioClip), false);
                    if (node.musicNodeType == MusicSubNodeType.Proximity)
                    {
                        node.overrideTrack = (AudioClip)EditorGUILayout.ObjectField(new GUIContent("Reversion Track Override", "If a clip is provided, the provided clip will be transitioned to when the target collider exits the Proximity node, instead of the previous Audio Clip."), node.overrideTrack, typeof(AudioClip), false);
                        if (node.transform.parent == null)
                        {
                            if (node.follow == true)
                            {
                                EditorGUILayout.BeginHorizontal();
                                node.follow = EditorGUILayout.Toggle(new GUIContent("Follow", "If true, this Node will follow the supplied transform."), node.follow);
                                node.followTarget = (Transform)EditorGUILayout.ObjectField(new GUIContent("", "The Transform of the Game Object in the scene that the proximity node will follow."), node.followTarget, typeof(Transform), true);
                                EditorGUILayout.EndHorizontal();
                            }
                            else
                            {
                                node.followTarget = null;
                                if (Application.isPlaying == true)
                                {
                                    EditorGUI.BeginDisabledGroup(Application.isPlaying);
                                    node.follow = EditorGUILayout.Toggle(new GUIContent("Follow", "If true, this Node will follow the supplied transform."), node.follow);
                                    EditorGUI.EndDisabledGroup();
                                }
                                else
                                {

                                    node.follow = EditorGUILayout.Toggle(new GUIContent("Follow", "If true, this Node will follow the supplied transform."), node.follow);
                                }
                            }
                        }
                        else
                        {
                            node.follow = false;
                            node.followTarget = null;
                        }
                    }
                    node.musicContext = (AmplifiContext)EditorGUILayout.ObjectField(new GUIContent("Context", "The AmplifiContext object used to drive the behavior of the music AudioClip. If context is null, default AudioSource values will be used."), node.musicContext, typeof(AmplifiContext), false);
                    node.duration = EditorGUILayout.Slider(new GUIContent("Transition Duration", "How long it takes for the current audio track and pending audio track to cross fade."), node.duration, 0.0f, 60.0f);
                    node.maintain = EditorGUILayout.Toggle(new GUIContent("Maintain Timestamp", "If true, Amplifi will attempt to maintain the same timestamp when transitioning tracks."), node.maintain);
                    break;
                case NodeType.Ambience:
                    node.ambience = (AudioClip)EditorGUILayout.ObjectField(new GUIContent("Ambience Track", "The AudioClip that plays when this Node detects the player."), node.ambience, typeof(AudioClip), false);
                    node.ambienceContext = (AmplifiContext)EditorGUILayout.ObjectField("Context", node.ambienceContext, typeof(AmplifiContext), false);
                    node.duration = EditorGUILayout.Slider(new GUIContent("Escalation Duration", "How long it takes for Ambience to initially escalate in volume."), node.duration, 0.0f, 60.0f);
                    node.triggerAmbienceOnLoad = EditorGUILayout.Toggle(new GUIContent("Trigger Ambience Immediately", "If true, the Ambience node will immediately escalate the ambient audio source on scene load."), node.triggerAmbienceOnLoad);
                    break;
                case NodeType.Snapshot:
                    node.mixer = (AudioMixer)EditorGUILayout.ObjectField(new GUIContent("Target Audio Mixer", "The AudioMixer that will be affected by the Snapshot blend process."), node.mixer, typeof(AudioMixer), false);
                    node.target = (AudioMixerSnapshot)EditorGUILayout.ObjectField(new GUIContent("Target Mixer Snapshot", "The AudioMixerSnapshot that is transitioned to when this Node detects the player."), node.target, typeof(AudioMixerSnapshot), false);
                    node.previous = (AudioMixerSnapshot)EditorGUILayout.ObjectField(new GUIContent("Reversion Mixer Snapshot", "The AudioMixerSnapshot that is reverted to when this Node no longer detects the player."), node.previous, typeof(AudioMixerSnapshot), false);
                    node.duration = EditorGUILayout.Slider(new GUIContent("Blend Duration", "How long it takes for Audio Mixer Snapshots to blend."), node.duration, 0.0f, 60.0f);
                    break;
                case NodeType.SFX:
                    DrawTargetProperty("soundEffects");
                    node.sfxContext = (AmplifiContext)EditorGUILayout.ObjectField(new GUIContent("Context", "The AmplifiContext object used to drive the behavior of the SFX AudioClip. If context is null, default AudioSource values will be used."), node.sfxContext, typeof(AmplifiContext), false);
                    EditorGUI.BeginDisabledGroup(node.destroy);
                    node.loopingSfx = EditorGUILayout.Toggle(new GUIContent("Loop Sound Effect", "If true, the SFX Node will generate a looping sound effect which will continue to play until the node no longer detects the specified game object(s)."), node.loopingSfx);
                    EditorGUI.EndDisabledGroup();
                    EditorGUI.BeginDisabledGroup(node.loopingSfx);
                    node.destroy = EditorGUILayout.Toggle(new GUIContent("Destroy When Triggered", "If true, the SFX Node Component will self-destruct when triggered."), node.destroy);
                    EditorGUI.EndDisabledGroup();
                    break;
                case NodeType.Utility:
                    if (node.utilityNodeType == UtilitySubNodeType.DecommissionAudio || node.utilityNodeType == UtilitySubNodeType.RestartEngine)
                    {
                        node.DecommissionDuration = EditorGUILayout.Slider(new GUIContent("Decommission Duration", "The speed at which all AudioSource components and Amplifi-related coroutines will be Decommissioned."), node.DecommissionDuration, 0.0f, 60.0f);
                    }
                    node.utilityNodeSingleUse = EditorGUILayout.Toggle(new GUIContent("Single Use", "If true, the Utility Node Component will self-destruct when triggered."), node.utilityNodeSingleUse);
                    break;
             }

            EditorGUILayout.Space(10);
            DrawLabelSection("Tags", "Provide a list of GameObject tags that will be able to trigger this Node.");
            DrawTargetProperty("allowedTags");

            if (GUI.changed)
            {
                EditorUtility.SetDirty(node);
            }
        }

        private void GenerateBehaviorBlock(AmplifiNode node)
        {

            string template = "";
            switch (node.type)
            {
                case NodeType.Music:
                    string transition = "";
                    if (node.music == null)
                    {
                        transition = "silence";
                    }
                    else
                    {
                        transition = $"the \"{node.music.name}\" track";
                    }
                    template += $"This {node.musicNodeType} node will transition the current track to {transition}, when the collider is triggered.";
                    switch (node.musicNodeType)
                    {
                        case MusicSubNodeType.Gate:
                            template += $" The Gate sub-type is considered a one-way track transition, track transitions only take place when the trigger is entered.\n\n";
                            break;
                        case MusicSubNodeType.Proximity:
                            template += $" The Proximity sub-type will transition when the trigger is entered and when exited.";
                            if (node.overrideTrack != null)
                            {
                                template += $" When exiting this node, the \"{node.overrideTrack.name}\" track will be transitioned to.\n\n";
                            }
                            else
                            {
                                template += $" This node will remember the track that was transitioned from and revert back to it when this node is exited.\n\n";
                            }
                            if (node.transform.parent != null)
                            {
                                template += "Proximity Music Nodes will not revert to the previous audio track when the parent object is destroyed if the target game object is within the bounding volume at time of destruction. For greater results, unparent this node and use the \"follow\" property instead.\n\n";
                            }
                            else if (node.follow == true)
                            {
                                if (node.followTarget == null)
                                {
                                    template += $"This node does not have a follow target. If the follow target is null, this node will be destroyed.\n\n";
                                }
                                else
                                {
                                    template += $"This node will follow the \"{node.followTarget.name}\" game object.\n\n";
                                }
                            }
                            break;
                    }
                    if (node.duration > 0.0f)
                    {
                        template += $"The transition will take {node.duration} seconds";
                    }
                    else
                    {
                        if (node.music == null)
                        {
                            template += "The transition will take place immediately, disregarding any attempt to blend the previous track into silence";
                        }
                        else
                        {
                            template += $"The transition will take place immediately, disregarding any attempt to blend the previous track with \"{node.music.name}\"";
                        }
                    }
                    if (node.music != null)
                    {
                        if (node.maintain == true)
                        {
                            template += $" while making an attempt to transpose the current timestamp on to the \"{node.music.name}\" track. If a matching timestamp cannot be established, the \"{node.music.name}\" track will simply start from the beginning";
                        }
                        else
                        {
                            template += $" while making no attempt at transposing the current timestamp on to the \"{node.music.name}\" track";
                        }
                    }
                    template += ".\n\n";
                    if (node.musicContext != null)
                    {
                        template += $"Context is not null, the AmplifiContext object provided will drive the AudioSource behavior of this node when this track transition is performed.\n\n";
                    }
                    else
                    {
                        template += "Context is null, Unity's default AudioSource values will be used when track transitions are performed using this node.\n\n";
                    }
                    if (node.allowedTags != null)
                    {
                        if (node.allowedTags.Count > 0)
                        {
                            template += $"Only game objects tagged with the following tag(s) can trigger this node: {string.Join(", ", node.allowedTags)}";
                        }
                        else
                        {
                            template += $"The allowed tags list is empty, allowing game objects with any tag to trigger this node.";
                        }
                    }
                    break;
                case NodeType.Ambience:
                    if (node.ambience == null)
                    {
                        transition = "not introduce any ambience";
                    }
                    else
                    {
                        transition = $"introduce the ambient track \"{node.ambience.name}\",";
                    }
                    template += $"The Ambience node will {transition} when {(node.triggerAmbienceOnLoad == true ? "the scene is loaded" : "the collider is triggered")}. Ambience nodes will persist until the Node is destroyed.\n\n";
                    if (node.duration > 0.0f && node.ambience != null)
                    {
                        template += $"The ambient track \"{node.ambience.name}\" will take {node.duration} seconds to escalate to its specified volume.\n\n";
                    }
                    else if (node.duration == 0.0f && node.ambience != null)
                    {
                        template += $"The ambient track \"{node.ambience.name}\" will immediately escalate to its specified volume.\n\n";
                    }
                    if (node.ambienceContext != null)
                    {
                        template += $"Context is not null, the AmplifiContext object provided will drive the AudioSource behavior of this node when the ambience track is triggered.\n\n";
                    }
                    else
                    {
                        template += "Context is null, Unity's default AudioSource values will be used when this ambience track is introduced.\n\n";
                    }
                    if (node.allowedTags != null)
                    {
                        if (node.allowedTags.Count > 0)
                        {
                            template += $"Only game objects tagged with the following tag(s) can trigger this node: {string.Join(", ", node.allowedTags)}";
                        }
                        else
                        {
                            template += $"The allowed tags list is empty, allowing game objects with any tag to trigger this node.";
                        }
                    }
                    break;
                case NodeType.Snapshot:
                    if (node.mixer != null && node.target != null)
                    {
                        template += $"The Snapshot node will set the \"{node.mixer.name}\"'s mixer snapshot to the \"{node.target.name}\" snapshot when the collider is triggered.{(node.previous == null ? "" : $" When the node is exited, the mixer snapshot will revert to the \"{node.previous.name}\" mixer snapshot.")}\n\n";
                    }
                    else {
                        template += $"The Snapshot node will not operate correctly if at least the \"Target Audio Mixer\" and \"Target Mixer Snapshot\" are provided.\n\n";
                    }
                    if (node.duration > 0.0f)
                    {
                        template += $"The current and target snapshots will be crossfaded in {node.duration} seconds.\n\n";
                    }
                    else
                    {
                        template += $"The current and {(node.target == null ? "next" : $"\"{node.target.name}\"")} snapshots will be crossfaded immediately.\n\n";
                    }
                    if (node.allowedTags != null)
                    {
                        if (node.allowedTags.Count > 0)
                        {
                            template += $"Only game objects tagged with the following tag(s) can trigger this node: {string.Join(", ", node.allowedTags)}";
                        }
                        else
                        {
                            template += $"The allowed tags list is empty, allowing game objects with any tag to trigger this node.";
                        }
                    }
                    break;
                case NodeType.SFX:
                    if (node.soundEffects != null)
                    {
                        if (node.soundEffects.Count > 0)
                        {
                            if (node.loopingSfx == true)
                            {
                                template += $"The SFX node invokes {(node.soundEffects.Count == 1 ? $"the \"{(node.soundEffects[0] == null ? "(null)" : node.soundEffects[0].name)}\" sound effect " : "one of the specified sound effects at random, ")}when the collider is triggered. The selected sound effect will loop until the specified game object(s) has exited the node's bounding volume.\n\n";
                            }
                            else
                            {
                                template += $"The SFX node invokes {(node.soundEffects.Count == 1 ? $"the \"{(node.soundEffects[0] == null ? "(null)" : node.soundEffects[0].name)}\" sound effect " : "one of the specified sound effects at random, ")}when the collider is triggered.{(node.destroy == true ? " This node will be destroyed when triggered." : " This node will persist, even after the node has been triggered.")}\n\n";
                            }
                        }
                        else
                        {
                            template += $"The SFX node will not invoke any sound effect(s) when the collider is triggered.{(node.destroy == true ? " This node will be destroyed when triggered." : " This node will persist, even after the node has been triggered.")}\n\n";
                        }
                        if (node.ambienceContext != null)
                        {
                            template += $"Context is not null, the AmplifiContext object provided will drive the AudioSource behavior of this node when the sound effect is triggered.\n\n";
                        }
                        else
                        {
                            template += "Context is null, Unity's default AudioSource values will be used when this sound effect is introduced.\n\n";
                        }
                        switch (node.sfxNodeType)
                        {
                            case SFXSubNodeType.Orphan:
                                template += $"As an Orphan sub-type node, the sound effect(s) will be spawned at the location of this node.\n\n";
                                break;
                            case SFXSubNodeType.ChildOfOther:
                                template += $"As a Child Of Other sub-type node, the sound effect(s) will be spawned as a child of the game object that collided with this node.\n\n";
                                break;
                            case SFXSubNodeType.ChildOfNode:
                                template += $"As a Child Of Node sub-type node, the sound effect(s) will be spawned as a child of this node.\n\n";
                                break;
                        }
                        if (node.allowedTags != null)
                        {
                            if (node.allowedTags.Count > 0)
                            {
                                template += $"Only game objects tagged with the following tag(s) can trigger this node: {string.Join(", ", node.allowedTags)}";
                            }
                            else
                            {
                                template += $"The allowed tags list is empty, allowing game objects with any tag to trigger this node.";
                            }
                        }
                    }
                    else
                    {
                        template += $"The SFX node does not have any specified sound effects. This node will render no results when triggered.";
                    }
                    break;
                case NodeType.Utility:
                    if (node.utilityNodeType == UtilitySubNodeType.DecommissionAudio)
                    {
                        template += $"The Decommission Audio node initiates a shutdown process for all audio sources over {node.DecommissionDuration} second(s). It locks audio source creation, stops ongoing Amplifi-related coroutines, and gradually reduces the volume of all active audio sources when the collider is triggered.";
                    }
                    else if (node.utilityNodeType == UtilitySubNodeType.RestartEngine)
                    {
                        template += $"The Restart Engine node initiates a shutdown process for all audio sources over {node.DecommissionDuration} second(s). It stops ongoing Amplifi-related coroutines, and gradually reduces the volume of all active audio sources all without locking the engine from creating new audio sources with Amplifi when the collider is triggered.";
                    }
                    else if (node.utilityNodeType == UtilitySubNodeType.LockEngine)
                    {
                        template += $"The Lock Engine node locks audio source creation via the AmplifiEngine when the collider is triggered.";
                    }
                    else if (node.utilityNodeType == UtilitySubNodeType.UnlockEngine)
                    {
                        template += $"The Unlock Engine node unlocks audio source creation via the AmplifiEngine when the collider is triggered.";
                    }
                    if (node.utilityNodeSingleUse == true)
                    {
                        template += "\n\nThis node will self-destruct when triggered.";
                    }
                    if (node.allowedTags != null)
                    {
                        if (node.allowedTags.Count > 0)
                        {
                            template += $"\n\nOnly game objects tagged with the following tag(s) can trigger this node: {string.Join(", ", node.allowedTags)}";
                        }
                        else
                        {
                            template += $"\n\nThe allowed tags list is empty, allowing game objects with any tag to trigger this node.";
                        }
                    }
                    break;
            }
            DrawToggledLabelSection("Behavior", template);
        }
    }
}