using UnityEngine;

public class FallRecoverState : IHeroState
{
    float timer;

    public void EnterState(Hero hero)
    {
        Debug.Log("Fall Recovery State Active");
        timer = Time.time;
    }

    public void UpdateState(Hero hero)
    {
        // Play an animation & sound here later!
        // bonus: apply hp damage if the fall was high enough, and include several different animations for different ranges of height

        if(Time.time > timer + 0.5f)
        {
            hero.TransitionToState(hero.freemoveState);
        }
    }

    public void ExitState(Hero hero)
    {
        timer = 0;
    }
}