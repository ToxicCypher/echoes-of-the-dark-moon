using UnityEngine;
using UnityEngine.InputSystem;

public static class InputManagerUtils
{

    /* Get Input Action Asset from Resources Folder. */
    public static InputActionAsset GetInputActionAsset(string resourcePath)
    {
        InputActionAsset asset = Resources.Load<InputActionAsset>(resourcePath);
        if (asset != null)
        {
            return asset;
        }
        else
        {
            throw new System.Exception($"InputActionAsset at Resource path \"{resourcePath}\" not found.");
        }
    }

    /* Enable & Return Individual Action. */
    public static InputAction EnableInputAction(InputActionAsset asset, InputType input)
    {
        InputAction action = asset.FindAction(input.ToString(), throwIfNotFound: true);
        action.Enable();
        return action;
    }

    /* Disable & Return Individual Action. */
    public static InputAction DisableInputAction(InputActionAsset asset, InputType input)
    {
        InputAction action = asset.FindAction(input.ToString(), throwIfNotFound: true);
        action.Disable();
        return action;
    }

    /* Rebind an Input Action. */
    public static void RebindAction(InputActionAsset asset, InputType action)
    {
        /* Disable Target Action. */
        InputAction candidate = DisableInputAction(asset, action);

        /* Perform Rebind. */
        candidate.PerformInteractiveRebinding()
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation => candidate.Enable())
            .Start();
    }

    /* Remove Customized Bindings from Action. */
    public static void ResetBinding(InputAction action)
    {
        action.RemoveAllBindingOverrides();
    }
}