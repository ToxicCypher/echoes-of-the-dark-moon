namespace TCG.Input
{
    using UnityEngine.InputSystem;
    using UnityEngine.InputSystem.UI;

    public static class ControlSchemeUtils
    {

        public static ControlScheme StringToControlScheme(string name)
        {
            switch (name)
            {
                case "Keyboard":
                    return ControlScheme.Keyboard;
                case "Controller":
                    return ControlScheme.Controller;
                default:
                    throw new System.Exception($"Control Scheme '{name}' is not supported.");
            }
        }

        public static string ControlSchemeToString(ControlScheme scheme)
        {
            switch (scheme)
            {
                case ControlScheme.Keyboard:
                    return "Keyboard";
                case ControlScheme.Controller:
                    return "Controller";
                default:
                    throw new System.Exception($"Control Scheme '{scheme.ToString()}' is not supported.");
            }
        }

    } 
}