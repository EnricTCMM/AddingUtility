using UnityEngine;
using BTs;
using MotorBehaviours;

class ACTION_Arrive : Action
{
    public string keyTarget;
    public string keyTolerance;
    public string keySlowDownRadius;
    
    public ACTION_Arrive(string keyTarget, string keyTolerance="1.0", string keySlowDownRadius="10.0")
    {
        this.keyTarget=keyTarget;
        this.keyTolerance = keyTolerance;
        this.keySlowDownRadius = keySlowDownRadius;
    }

    private MB_Arrive arrive;
    
    private GameObject target;
    private float tolerance;

    public override void OnInitialize()
    {
        arrive = GetComponent<MB_Arrive>();
        
        arrive.target = blackboard.Get<GameObject>(keyTarget);
        arrive.toleranceRadius = 0.0f; // minimum tolerance.
                                       // OnTick will check if the target is within the tolerance
                                       // in keyTolerance
        arrive.slowdownRadius = blackboard.Get<float>(keySlowDownRadius);
        
        // keep values. They'll persist even if values bound to keys change
        // (it also alleviates blackboard.Get calls)
        target = arrive.target;
        tolerance = blackboard.Get<float>(keyTolerance);
        
        arrive.Enable();
    }

    public override Status OnTick()
    {
        if (SensingUtils.DistanceToTarget(gameObject, target) <= tolerance)
        {
            arrive.Disable();
            return Status.SUCCEEDED;
        }
        else return Status.RUNNING;
    }

    public override void OnAbort()
    {
        arrive.Disable();
    }
}
