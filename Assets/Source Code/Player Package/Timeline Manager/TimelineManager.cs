namespace TCG.Timeline
{
    using System;
    using System.Linq;
    using UnityEngine;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;

    /* Designed with the fact in mind that only one cutscene will play at any given time. */

    public class TimelineManager : MonoBehaviour
    {

        public void Subscribe(PlayableDirector director)
        {
            director.played -= HandlePlayedCutscene;
            director.paused -= HandlePlayedCutscene;
            director.stopped -= HandlePlayedCutscene;

            director.played += HandlePlayedCutscene;
            director.paused += HandlePlayedCutscene;
            director.stopped += HandlePlayedCutscene;
        }

        private void HandlePlayedCutscene(PlayableDirector director)
        {
            PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Cutscene);
        }

        private void HandlePausedCutscene(PlayableDirector director)
        {
            PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
        }

        private void HandleStoppedCutscene(PlayableDirector director)
        {
            director.played -= HandlePlayedCutscene;
            director.paused -= HandlePlayedCutscene;
            director.stopped -= HandlePlayedCutscene;
            PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
        }

        public void PlayCutscene(PlayableDirector director)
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

        public void PauseCutscene(PlayableDirector director)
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

        public void ResumeCutscene(PlayableDirector director)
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

        public void StopCutscene(PlayableDirector director)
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

        public void PackDynamicBindings(PlayableDirector director, bool packPlayer)
        {
            if (packPlayer)
            {
                if (director != null)
                {
                    TrackAsset track = GetTrackInGroup(director, "Player Group", "Player Animator");
                    director.SetGenericBinding(track, PlayerPackage.Player.GetComponent<Animator>());
                }
                else
                {
                    throw new Exception("Director component must not be null.");
                }
            }
        }

        private TrackAsset GetTrackInGroup(PlayableDirector director, string group, string track)
        {
            TimelineAsset timeline = director.playableAsset as TimelineAsset;
            GroupTrack groupTrack = timeline.GetRootTracks().OfType<GroupTrack>().FirstOrDefault(g => g.name == group);
            TrackAsset asset = groupTrack.GetChildTracks().FirstOrDefault(t => t.name == track);
            return asset;
        }
    }
}
