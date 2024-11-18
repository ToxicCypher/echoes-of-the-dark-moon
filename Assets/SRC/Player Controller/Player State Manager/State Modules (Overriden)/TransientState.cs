using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TransientState : BaseState
{
    /* State Duration Coroutine */
    private Coroutine stateDurationTimer;
    private bool canChangeState;

    /* Fluid State Metadata */
    private Dictionary<string, dynamic> meta = new Dictionary<string, dynamic>();

    /* Override State Behavior Parameters. */
    private TransientStateType transientStateType;
    private BaseState mockedState;
    private int animation;
    private float speed;
    private float targetYRotation;
    private float duration;

    public override Dictionary<string, dynamic> GetMetadata()
    {
        /* This Metadata is equal to the forced state meta. */
        return meta;
    }

    public override void SetMetadata(Dictionary<string, dynamic> meta)
    {
        /* Assign Mocked State meta to Overriden State. */
        this.meta = meta;
    }

    public override void EnterState(StateManagerCore core)
    {
        canChangeState = false;

        /* Assign Relevant Metadata directly from meta. */
        AssignMetadata();

        /* Adopt the Forced State animation. */
        AnimationManager.Overriden.CrossfadeAnimation(animation);

        /* Start State Timer [CAUTION: This can programatically be set to Mathf.Infinity ] */
        stateDurationTimer = core.StartCoroutine(GlobalObjectController.CoroutineManager.GenericTimer(duration, (canChangeState) => { this.canChangeState = canChangeState; }));
    }

    public override void OnEnableState(StateManagerCore core)
    {
        /* No Input to Enable */
    }

    public override void UpdateState(StateManagerCore core)
    {
        /* Perform Specific Actions Depending on StateOverrideType. */
        if (transientStateType == TransientStateType.SceneTransition)
        {
            /*Character not moving yet - work todo here.*/
            RotationManager.Overriden.SetRotation(targetYRotation);
            MovementManager.ApplyGravity();
            DirectionManager.Overriden.SetDirection();
            SpeedManager.Overriden.SetSmoothSpeed(speed);
            SpeedManager.ApplySpeed();
            MovementManager.ApplyMovement();
        }
        StateCheck(core);
    }

    public override void LateUpdateState(StateManagerCore core)
    {

    }

    public override void FixedUpdateState(StateManagerCore core)
    {

    }

    public override void OnDisableState(StateManagerCore core)
    {

    }

    public override void ExitState(StateManagerCore core)
    {
        GlobalObjectController.CoroutineManager.StopCoroutine(stateDurationTimer);
        canChangeState = false;
    }

    public override void OnCollisionEnter(StateManagerCore core, Collision collision)
    {

    }

    public override void OnTriggerEnter(StateManagerCore core, Collider other)
    {

    }

    public override void OnTriggerExit(StateManagerCore core, Collider other)
    {

    }

    private void StateCheck(StateManagerCore core)
    {
        if (canChangeState == true)
        {
            core.SwitchState(mockedState);
        }
    }

    private void AssignMetadata()
    {
        if (meta.ContainsKey("Transient State Type"))
        {
            transientStateType = meta["Transient State Type"];
        }
        else
        {
            Debug.LogWarning($"The 'Transient State Type' Key is not present in the Transient State meta dictionary. Expecting failures to follow.");
        }

        if (meta.ContainsKey("Mocked State"))
        {
            mockedState = meta["Mocked State"];
        }
        else
        {
            Debug.LogWarning($"The 'Mocked State' Key is not present in the Transient State meta dictionary. Expecting failures to follow.");
        }

        if (meta.ContainsKey("Animation"))
        {
            animation = meta["Animation"];
        }
        else
        {
            Debug.LogWarning($"The 'Animation' Key is not present in the Transient State meta dictionary. Expecting failures to follow.");
        }

        if (meta.ContainsKey("Max Speed"))
        {
            speed = meta["Max Speed"];
        }
        else
        {
            Debug.LogWarning($"The 'Max Speed' Key is not present in the Transient State meta dictionary. Expecting failures to follow.");
        }

        if (meta.ContainsKey("State Duration"))
        {
            duration = meta["State Duration"];
        }
        else
        {
            Debug.LogWarning($"The 'State Duration' Key is not present in the Transient State meta dictionary. Expecting failures to follow.");
        }

        if (meta.ContainsKey("Target Y Rotation"))
        {
            targetYRotation = meta["Target Y Rotation"];
        }
        else
        {
            Debug.LogWarning($"The 'Target Y Rotation' Key is not present in the Transient State meta dictionary. Expecting failures to follow.");
        }
    }
}
