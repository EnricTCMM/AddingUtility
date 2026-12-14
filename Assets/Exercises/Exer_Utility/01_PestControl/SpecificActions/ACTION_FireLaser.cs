using UnityEngine;
using BTs;

public class ACTION_FireLaser : Action
{
    public string keyTarget;
    public string keyDuration;

    private LineRenderer laser;
    private GameObject target;
    private float duration;
    private float elapsed;

    public ACTION_FireLaser(string keyTarget, string keyDuration)
    {
        this.keyTarget = keyTarget;
        this.keyDuration = keyDuration;
    }

    public override void OnInitialize()
    {
        laser = GetComponent<LineRenderer>();

        target = blackboard.Get<GameObject>(keyTarget);
        duration = blackboard.Get<float>(keyDuration);

        elapsed = 0f;

        if (laser == null || target == null)
            return;

        laser.positionCount = 2;
        laser.useWorldSpace = true;

        UpdateLaser();

        laser.enabled = true;
    }

    public override Status OnTick()
    {
        if (laser == null || target == null)
        {
            DisableLaser();
            return Status.FAILED;
        }

        elapsed += Time.deltaTime;

        if (elapsed >= duration)
        {
            DisableLaser();
            return Status.SUCCEEDED;
        }

        UpdateLaser();

        return Status.RUNNING;
    }

    public override void OnAbort()
    {
        DisableLaser();
    }

    private void UpdateLaser()
    {
        laser.SetPosition(0, gameObject.transform.position);
        laser.SetPosition(1, target.transform.position);
    }

    private void DisableLaser()
    {
        if (laser != null)
            laser.enabled = false;
    }
    

}
