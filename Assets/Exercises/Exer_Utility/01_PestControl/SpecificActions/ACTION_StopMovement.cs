using UnityEngine;
using BTs;
using MotorBehaviours;

public class ACTION_StopMovement : BTs.Action
{
    private string keyTarget;

    public ACTION_StopMovement(string keyTarget)
    {
        this.keyTarget = keyTarget;
    }

    public override Status OnTick()
    {
        GameObject target = blackboard.Get<GameObject>(keyTarget);

        if (target == null)
            return Status.FAILED;

        MotorManager motor = target.GetComponent<MotorManager>();

        if (motor == null)
            return Status.FAILED;

        motor.enabled = false;

        return Status.SUCCEEDED;
    }
}