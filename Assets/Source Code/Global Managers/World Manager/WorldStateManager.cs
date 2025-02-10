namespace TCG.Scenes
{

    using System;
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using VDM;

    public class WorldStateManager : MonoBehaviour
    {
        /* Delegates */
        public Action sceneLoaded; /* Grants More Control Over Sceene Loads. */ 
        public Action<World> worldLoaded;

        [Header("World Definitions")]
        [SerializeField] public HubworldState Hubworld;
        [SerializeField] public NeonMetropolisState NeonMetropolis;

        void Start()
        {
            WorldTranslator.DetermineStartingState(World.Hubworld);

            /* Temporarily Subscribe to SceneLoaded Event. */
            SceneManager.sceneLoaded += SceneLoaded;
        }

        public void SwitchScene(WorldMetadata metadata)
        {
            /* Is there a World to exit? */
            if (WorldLineage.GetCurrentState() != null)
            {

                /* If the world is not the same? */
                if (WorldLineage.GetCurrentState().GetWorld() != metadata.GetWorld())
                {
                    /* If so Exit it. */
                    WorldTranslator.ToBaseWorld(WorldLineage.GetCurrentState().GetWorld()).ExitWorld(this);

                    /* Fire Delegate on World Change. */
                    worldLoaded?.Invoke(metadata.GetWorld());
                }

            }

            /* Record new State in World Lineage. */
            WorldLineage.RecordState(metadata);

            /* Entering New World. */
            WorldTranslator.ToBaseWorld(WorldLineage.GetCurrentState().GetWorld()).EnterWorld(this);

            /* Remove Player from Nested Hierarchy. */
            GlobalManager.Player.transform.parent = null;

            /* Move Player to DontDestroyOnLoad Scene. */
            DontDestroyOnLoad(GlobalManager.Player);

            /* Switch to Scene. */
            SceneManager.LoadScene(WorldLineage.GetCurrentState().GetScene(), WorldLineage.GetCurrentState().GetMode());
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            /* Update Save Data. */
            Vault.Data().lastWorldLoaded = WorldLineage.GetCurrentState().GetWorld().ToString();
            Vault.Data().lastSceneLoaded = scene.name;

            /* Transition in. */
            /* This should eventually be driven by a TransitionType parameter in WorldMetadata but for now keep it a simple fade. */
            StartCoroutine(UIScreenTransitions.Transition(gameObject, Color.black, new Color(0, 0, 0, 0), 3.0f, () => { }));

            /* Set Active Scene - Assuming LoadScene Does not Already do this. */
            SceneManager.SetActiveScene(scene);

            /* Invoke Delegate so downstream Managers can handle the Scene Load. */
            sceneLoaded?.Invoke(); /* WorldManager.sceneLoaded */
        }

    }
}
