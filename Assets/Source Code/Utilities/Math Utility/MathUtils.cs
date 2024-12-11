using UnityEngine;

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

}