namespace TCG.Player
{
    using UnityEngine;

    public static class StateStyleTranslator
    {
        public static float DetermineStyleModifier()
        {
            switch (StateMetadataInterface.GetStateStyle())
            {
                case StateStyle.Grounded:
                    return PlayerPackage.Player.config.agility;

                case StateStyle.Airborne:
                    return PlayerPackage.Player.config.aerodynamics;
            }
            Debug.LogError("[StyleTranslator.DetermineStyleModifier]: Style parameter is not recognized. Defaulting function return value to 0.0f.");
            return 0.0f;
        }
    }

}