using UnityEngine;
using BTs;


public class ACTION_EnableScript<T> : BTs.Action where T : MonoBehaviour
{
    string keyTarget;

    public ACTION_EnableScript()
    {
        this.keyTarget = null;
    }
    
    public ACTION_EnableScript(string keyTarget)
    {
        this.keyTarget = keyTarget;
    }

    public override Status OnTick()
    {
        GameObject target = keyTarget == null
            ? gameObject
            : blackboard.Get<GameObject>(keyTarget);

        if (target == null)
            return Status.FAILED;

        T script = target.GetComponent<T>();

        if (script == null)
            return Status.FAILED;

        script.enabled = true;

        return Status.SUCCEEDED;
    }
}