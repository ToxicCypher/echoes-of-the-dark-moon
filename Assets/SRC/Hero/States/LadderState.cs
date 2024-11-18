using UnityEngine;

public class LadderState : IHeroState
{
    const float STEP_DISTANCE = 0.812157f;
    float lastStepTime;

    public void EnterState(Hero hero)
    {
        Debug.Log("Ladder state active.");
        // Initialize state behaviour
        hero.currentStep = 0;
        lastStepTime = Time.time + hero.ladderStepSpeed;
        hero.transform.parent = hero.currentLadder.transform;
        
        if(hero.transform.position.y > hero.currentLadder.transform.position.y + STEP_DISTANCE * hero.currentLadder.steps) 
        {
            hero.transform.position = hero.currentLadder.transform.position + hero.currentLadder.transform.forward * hero.heroCol.radius + new Vector3(0, STEP_DISTANCE * hero.currentLadder.steps, 0);
            hero.currentStep = (short)(hero.currentLadder.steps - 1);
        }
        else hero.transform.position = hero.currentLadder.transform.position + hero.currentLadder.transform.forward * hero.heroCol.radius + new Vector3(0, STEP_DISTANCE, 0);
        
        hero.transform.rotation = Quaternion.LookRotation(-hero.currentLadder.transform.forward);
    }

    public void UpdateState(Hero hero)
    {
        if(hero.currentStep < hero.currentLadder.steps && hero.currentStep >= 0)
        {
            if(hero.MovementInput() > 0.5f && Time.time > lastStepTime + hero.ladderStepSpeed)
            {
                if(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).y > 0f)
                {
                    hero.transform.position += hero.currentLadder.transform.up * STEP_DISTANCE;
                    hero.currentStep++;
                }
                else if (GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).y < 0f)
                {
                    // Prevent hero from falling through floor!
                    if(hero.currentStep > 0) hero.transform.position -= hero.currentLadder.transform.up * STEP_DISTANCE;
                    hero.currentStep--;
                }
                
                lastStepTime = Time.time;
            }
        }
        else
        {
            hero.TransitionToState(hero.freemoveState);
        }
    }

    public void ExitState(Hero hero)
    {
        // Clean up or reset variables when exiting
        hero.ladderExitTime = Time.time;
    }
}