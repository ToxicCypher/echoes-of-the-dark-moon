namespace TCG.Timeline
{
    using Cinemachine;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;

    public class TimelineManager : MonoBehaviour
    {

        [Header("Timeline System Configuration")]
        [Tooltip("The Timeline director, responsible for playing each Timeline/Cutscene.")]
        [SerializeField] private PlayableDirector director;

        private void Start()
        {
            director.played += (director) => PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Cutscene);
            director.stopped += (director) => PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
            director.paused += (director) => PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
        }

        public void SetTimeline(TimelineAsset timeline)
        {
            if (director != null)
            {
                if (director.state != PlayState.Playing)
                {
                    director.playableAsset = timeline;
                }
                else
                {
                    throw new Exception("Cannot set Timeline while cutscene is playing.");
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }

        }

        public void PlayCutscene()
        {
            if (director != null)
            {
                if (director.state != PlayState.Playing)
                {
                    director.Play();
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }
        }

        public void PauseCutscene()
        {
            if (director != null)
            {
                if (director.state == PlayState.Playing)
                {
                    director.Pause();
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }
        }

        public void ResumeCutscene()
        {
            if (director != null)
            {
                if (director.state == PlayState.Paused)
                {
                    director.Resume();
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }
        }

        public void StopCutscene()
        {
            if (director != null)
            {
                if (director.state == PlayState.Playing || director.state == PlayState.Paused)
                {
                    director.Stop();
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }
        }

        public void PackDynamicBindings(bool packPlayer, bool packCamera)
        {
            if (director != null)
            {
                foreach (PlayableBinding output in director.playableAsset.outputs)
                {
                    if (output.outputTargetType == typeof(Animator))
                    {
                        if (output.streamName == "Player")
                        {
                            if (packPlayer)
                            {
                                // see if i can access the track in some other way instead of GetOutputTrack(0).
                                director.SetGenericBinding(((TimelineAsset)director.playableAsset).GetOutputTrack(0), PlayerPackage.Player.GetComponent<Animator>());
                            }
                        }

                        if (output.streamName == "Camera")
                        {
                            if (packCamera)
                            {
                                // see if i can access the track in some other way instead of GetOutputTrack(1).
                                director.SetGenericBinding(((TimelineAsset)director.playableAsset).GetOutputTrack(1), PlayerPackage.CameraManager);
                            }
                        }
                    }
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }
        }
    }
}

// output.streamName = name of the track.
// output.outputTargetType = component type

// DIRECTOR needs to be on each individual cutscene trigger so I can statically add cuscene tracks that live in scene.
