using UnityEngine;
using BTs;

public class ACTION_SendMessage : Action
{
    public string keyTarget;
    public string keyMessage;
    

    public ACTION_SendMessage(string keyMessage, string keyTarget = null)
    {
        this.keyMessage = keyMessage;
        this.keyTarget = keyTarget;
    }

    public override Status OnTick()
    {
        // If no target is specified, send the message to the
        // GameObject executing this action.
        GameObject target = keyTarget == null
            ? gameObject
            : blackboard.Get<GameObject>(keyTarget);

        if (target == null)
            return Status.FAILED;

        string message = blackboard.Get<string>(keyMessage);

        target.SendMessage(
            message,
            SendMessageOptions.DontRequireReceiver
        );

        return Status.SUCCEEDED;
    }
}