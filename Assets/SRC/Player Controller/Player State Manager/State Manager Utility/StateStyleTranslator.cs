using UnityEngine;

public static class StateStyleTranslator
{
    public static float DetermineStyleModifier()
    {
        switch (StateMetadataInterface.GetStateStyle())
        {
            case "Grounded":
                return GlobalObjectController.Player.config.agility;

            case "Airborne":
                return GlobalObjectController.Player.config.aerodynamics;
        }
        Debug.LogError("[StyleTranslator.DetermineStyleModifier]: Style parameter is not recognized. Defaulting function return value to 0.0f.");
        return 0.0f;
    }
}
