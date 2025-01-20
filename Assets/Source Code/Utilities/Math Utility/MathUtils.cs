using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public static class MathUtils
{

    public static bool IsInRange(float probability, float bottom = 0.0f, float top = 100.0f)
    {
        if (probability <= 0.0f)
        {
            return false;
        }
        else
        {
            float chance = Random.Range(bottom, top);
            if (chance <= probability)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public static float NormalizeFloat(float value)
    {
        return (value - 0.0f) / (100.0f - 0.0f);
    }

}