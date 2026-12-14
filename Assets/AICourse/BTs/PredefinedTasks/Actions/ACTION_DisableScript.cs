using UnityEngine;
using BTs;


public class ACTION_DisableScript<T> : BTs.Action where T : MonoBehaviour
{
    string keyTarget;

    public ACTION_DisableScript()
    {
        this.keyTarget = null;
    }
    
    public ACTION_DisableScript(string keyTarget)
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

        script.enabled = false;

        return Status.SUCCEEDED;
    }
}