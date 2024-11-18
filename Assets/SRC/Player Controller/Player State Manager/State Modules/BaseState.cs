using System.Collections.Generic;
using UnityEngine;

public abstract class BaseState
{
    public abstract Dictionary<string, dynamic> GetMetadata();

    public abstract void SetMetadata(Dictionary<string, dynamic> meta);

    public abstract void OnEnableState(StateManagerCore core);

    public abstract void EnterState(StateManagerCore core);

    public abstract void ExitState(StateManagerCore core);

    public abstract void OnDisableState(StateManagerCore core);

    public abstract void UpdateState(StateManagerCore core);

    public abstract void LateUpdateState(StateManagerCore core);

    public abstract void FixedUpdateState(StateManagerCore core);

    public abstract void OnCollisionEnter(StateManagerCore core, Collision collision);

    public abstract void OnTriggerEnter(StateManagerCore core, Collider other);

    public abstract void OnTriggerExit(StateManagerCore core, Collider other);
}