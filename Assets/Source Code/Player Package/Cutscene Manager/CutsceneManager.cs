namespace TCG.Timeline
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;

    /* Designed with the fact in mind that only one cutscene will play at any given time. */

    public class CutsceneManager : MonoBehaviour
    {

        private Queue<CutsceneTriggerHandler> cutscenes = new Queue<CutsceneTriggerHandler>();

        private void Update()
        {
            /* Check if a cutscene is queued. */
            if (cutscenes.Count == 0 ) { 
                return;
            }

            /* Iterate each available cutscene. */
            foreach (CutsceneTriggerHandler handler in cutscenes)
            {

                /* If any cutscene is playing, return. */
                if (handler.director.state == PlayState.Playing)
                {
                    if (PlayerPackage.GameManager.GetGameState() != Game.State.Cutscene)
                    {
                        PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Cutscene);
                    }
                    return;
                }
            }

            /* No cutscene is playing but there are queued cutscene(s). */
            CutsceneTriggerHandler next = null;
            if (cutscenes.TryPeek(out next))
            {
                next.director.stopped -= DequeueCutscene;
                next.director.stopped += DequeueCutscene;
                PackDynamicBindings();
                PlayCutscene();
            }
        }

        public void QueueCutscene(CutsceneTriggerHandler cutscene)
        {
            /* Queue the cutscene. */
            cutscenes.Enqueue(cutscene);
        }

        public void DequeueCutscene(PlayableDirector director)
        {
            /* Dequeue the cutscene. */
            cutscenes.Dequeue();

            /* Reset Game State. */
            if (PlayerPackage.GameManager.GetGameState() != Game.State.Default)
            {
                PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
            }
        }

        private void PlayCutscene()
        {
            CutsceneTriggerHandler handler = null;
            if (cutscenes.TryPeek(out handler))
            {
                if (handler.director.state != PlayState.Playing)
                {
                    handler.director.Play();
                }
            }
        }

        public void PauseCutscene()
        {
            CutsceneTriggerHandler handler = null;
            if (cutscenes.TryPeek(out handler))
            {
                if (handler.director.state == PlayState.Playing)
                {
                    handler.director.Pause();
                }
            }
        }

        public void ResumeCutscene()
        {
            CutsceneTriggerHandler handler = null;
            if (cutscenes.TryPeek(out handler))
            {
                if (handler.director.state == PlayState.Paused)
                {
                    handler.director.Resume();
                }
            }
        }

        public void StopCutscene()
        {
            CutsceneTriggerHandler handler = null;
            if (cutscenes.TryPeek(out handler))
            {
                if (handler.director.state == PlayState.Playing || handler.director.state == PlayState.Paused)
                {
                    handler.director.Stop();
                    cutscenes.Dequeue();
                }
            }
        }

        private void PackDynamicBindings()
        {
            CutsceneTriggerHandler handler = null;
            if (cutscenes.TryPeek(out handler))
            {
                if (handler.packPlayer)
                {
                    TrackAsset track = GetTrackInGroup(handler.director, "Player Group", "Player Animator");
                    handler.director.SetGenericBinding(track, PlayerPackage.Player.GetComponent<Animator>());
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
