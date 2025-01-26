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

    public static float NormalizeFloat(float value, float min = 0.0f, float max = 100.0f)
    {
        float original = value;
        value = (value - min) / (max - min);
        if (original < 0.0f)
        {
            return -value;
        }
        else
        {
            return value;
        }
    }

}