using UnityEngine;

public static class LayerMaskUtils
{

    public static bool IsLayerInLayerMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }

    public static bool IsMatchingLayer(int layer, string layerName)
    {
        return LayerMask.LayerToName(layer) == layerName;
    }
}