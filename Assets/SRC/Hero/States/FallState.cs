using UnityEngine;

public class FallState : IHeroState
{
    Vector3 currentVelocity = Vector3.zero;
    float targetDirection, angularVelocity, vectorVelocity, currentVectorVelocity;
    RaycastHit hit;

    public void EnterState(Hero hero)
    {
        Debug.Log("Fall state active.");
        // Initialize state behaviour
        currentVelocity = Vector3.zero;
        currentVelocity = hero.movement;
        currentVelocity.y = 0;
    }

    public void UpdateState(Hero hero)
    {
        bool detectGround = Physics.Raycast(hero.transform.position - new Vector3(0,0.85f,0), -hero.transform.up, out hit, 0.5f);
        
        if(hero.heroCol.isGrounded)
        {
            hero.TransitionToState(hero.fallRecoverState);
        }

        if(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).sqrMagnitude > 0.05f)
        {
            targetDirection = Mathf.Atan2(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).x, GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).y) * Mathf.Rad2Deg + hero.camera_transform.eulerAngles.y;
        }

        float direction = Mathf.SmoothDampAngle(hero.transform.eulerAngles.y, targetDirection, ref angularVelocity, 0.5f);
        hero.transform.rotation = Quaternion.Euler(hero.transform.rotation.eulerAngles.x, direction, hero.transform.eulerAngles.z);
        
        vectorVelocity = Mathf.SmoothDamp(vectorVelocity, hero.MovementInput(), ref currentVectorVelocity, 1.33f);

        hero.heroCol.Move((vectorVelocity * (hero.speed * 0.75f) * hero.transform.forward + currentVelocity) * Time.deltaTime);

        currentVelocity += (hero.additionalForces + Physics.gravity) * Time.deltaTime;
        Vector3.ClampMagnitude(currentVelocity, hero.terminalVelocity);
    }

    public void ExitState(Hero hero)
    {
        vectorVelocity = 0;
        angularVelocity = 0;
        currentVectorVelocity = 0;
        targetDirection = 0;
    }
}