namespace TCG.Player
{
    using System.Collections.Generic;
    using UnityEngine;

    public abstract class BaseState
    {
        public abstract StateMetadata GetMetadata();

        public abstract void OnEnableState(PlayerStateManager core);

        public abstract void EnterState(PlayerStateManager core);

        public abstract void ExitState(PlayerStateManager core);

        public abstract void OnDisableState(PlayerStateManager core);

        public abstract void UpdateState(PlayerStateManager core);

        public abstract void LateUpdateState(PlayerStateManager core);

        public abstract void FixedUpdateState(PlayerStateManager core);

        public abstract void OnCollisionEnter(PlayerStateManager core, Collision collision);

        public abstract void OnTriggerEnter(PlayerStateManager core, Collider other);

        public abstract void OnTriggerExit(PlayerStateManager core, Collider other);
    } 
}