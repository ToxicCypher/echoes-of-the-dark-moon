using UnityEngine;

public class DefaultState : IHeroState
{
    public void EnterState(Hero hero)
    {
        Debug.Log("Default state entered.");
        // Initialize state behaviour
    }

    public void UpdateState(Hero hero)
    {
        // Follows the main Update cycle!
    }

    public void ExitState(Hero hero)
    {
        // Clean up or reset variables when exiting
    }
}