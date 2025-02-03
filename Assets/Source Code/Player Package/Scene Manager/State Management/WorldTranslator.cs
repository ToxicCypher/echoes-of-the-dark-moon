namespace TCG.Scenes
{
    using UnityEngine;

    public static class WorldTranslator
    {

        public static World ToWorld(BaseWorld world)
        {
            switch (world)
            {
                case HubworldState:
                    {
                        return World.Hubworld;
                    }
                case NeonMetropolisState:
                    {
                        return World.NeonMetropolis;
                    }
                default:
                    {
                        Debug.LogWarning($"[WorldTranslator.ToWorld]: No suitable case found for {world}.");
                        return World.Hubworld;
                    }

            }
        }

        public static BaseWorld ToBaseWorld(World? world)
        {
            switch (world)
            {
                case (World.Hubworld):
                    {
                        return PlayerPackage.ScenesManager.Hubworld;
                    }
                case (World.NeonMetropolis):
                    {
                        return PlayerPackage.ScenesManager.NeonMetropolis;
                    }
                default:
                    {
                        Debug.LogWarning($"[WorldTranslator.ToBaseWorld]: No suitable case found for {world}.");
                        return PlayerPackage.ScenesManager.Hubworld;
                    }
            }
        }

        public static BaseWorld StringToBaseWorld(string world)
        {
            switch (world)
            {
                case ("Hubworld"):
                    {
                        return PlayerPackage.ScenesManager.Hubworld;
                    }
                case ("NeonMetropolis"):
                    {
                        return PlayerPackage.ScenesManager.NeonMetropolis;
                    }
                default:
                    {
                        Debug.LogWarning($"[WorldTranslator.StringToBaseWorld]: No suitable case found for {world}.");
                        return PlayerPackage.ScenesManager.Hubworld;
                    }
            }
        }
    }

}