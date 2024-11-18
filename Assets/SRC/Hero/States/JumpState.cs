using System;
using UnityEngine;

public class JumpState : IHeroState
{
    Vector3 currentVelocity = Vector3.zero;
    float targetDirection, angularVelocity;
    Vector3 entryPoint;

    public void EnterState(Hero hero)
    {
        Debug.Log("Jump state active.");
        
        // Initialize state behaviour
        entryPoint = hero.transform.position;
        currentVelocity = Vector3.zero;
        currentVelocity = hero.movement;
        currentVelocity.y = 0;
        currentVelocity.y += 4;
    }

    public void UpdateState(Hero hero)
    {
        //hero.transform.TransformDirection();

        //hero.transform.Rotate(90 * hero.leftAnalog.x * Time.deltaTime * hero.transform.up);
        
        if(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).sqrMagnitude > 0.05f)
        {
            targetDirection = Mathf.Atan2(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).x, GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).y) * Mathf.Rad2Deg + hero.camera_transform.eulerAngles.y;
        }

        float direction = Mathf.SmoothDampAngle(hero.transform.eulerAngles.y, targetDirection, ref angularVelocity, 1f);
        //hero.transform.rotation = Quaternion.Euler(hero.transform.rotation.eulerAngles.x, direction, hero.transform.eulerAngles.z);

        if(hero.heroCol.isGrounded)
        {
            hero.TransitionToState(hero.freemoveState);
        }

        if(hero.transform.position.y < entryPoint.y - 5)
        {
            hero.TransitionToState(hero.fallState);
        }

        Vector3 fudging = hero.camera_transform.TransformDirection(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE));

        hero.heroCol.Move((currentVelocity + fudging + hero.transform.forward * 0.25f + hero.additionalForces) * Time.deltaTime);
        
        currentVelocity += (hero.additionalForces + Physics.gravity) * Time.deltaTime;
        Vector3.ClampMagnitude(currentVelocity, hero.terminalVelocity);
    }

    public void ExitState(Hero hero)
    {
        // Clean up or reset variables when exiting
        //hero.movement = currentVelocity;
        currentVelocity = Vector3.zero;
    }
}