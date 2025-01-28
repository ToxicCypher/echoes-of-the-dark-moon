namespace TCG.Timeline
{

    using System;
    using UnityEngine;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;

    public class TimelineManager : MonoBehaviour
    {

        [Header("Timeline System Configuration")]
        [Tooltip("The Timeline director, responsible for playing each Timeline/Cutscene.")]
        [SerializeField] private PlayableDirector director;

        public PlayableDirector GetDirector()
        {
            if (director != null)
            {
                return director;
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
                    PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Cutscene);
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
                    PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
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
                    PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);
                }
            }
            else
            {
                throw new Exception("Director component must not be null.");
            }
        }

    }

}