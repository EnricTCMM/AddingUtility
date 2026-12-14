using UnityEngine;
using BTs;

public class ACTION_Destroy : Action
{
    
    string keyTarget;
    
    // construtor
    public ACTION_Destroy(string keyTarget)  { 
        this.keyTarget = keyTarget;
    }
    
    /* Declare private attributes here */

   
    public override Status OnTick ()
    {
       GameObject target = blackboard.Get<GameObject>(keyTarget);
       if (target==null) return Status.FAILED;
       GameObject.Destroy(target);
       return Status.SUCCEEDED;
    }

    
}
