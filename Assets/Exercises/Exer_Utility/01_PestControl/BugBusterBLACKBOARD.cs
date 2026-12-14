using UnityEngine;

public class BugBusterBLACKBOARD : DynamicBlackboard
{
    [Header("Battery")]
    [Range(0f, 100f)]
    public float battery = 100f;
    [Min(0f)]
    public float batteryDrainRate = 1f;

    [Header("Pest Control")]
    [Range(0, 20)]
    public int pestLevel = 0;

    [Header("Patrol")]
    [Range(0f, 1f)]
    public float patrolUtility = 0.15f;
    
    [Header("Bug Detection")]
    public string bugTag = "BUG";
    [Min(0.1f)]
    public float detectionRadius = 60f;
    [Min(0.1f)]
    public float detectionInterval = 1f;

    [Header("Laser configuration")] 
    public float laserDuration = 0.5f;
    
    [Header("Recharge parameters")]
    public GameObject rechargingStation;
    public float rechargeRate = 10f;
    
    [Header("Arrive parameters")]
    public float arrivalTolerance = 2f;
    public float slowdownRadius = 5f;
    
    private float detectionTimer;
    
    private void Update()
    {
        // Battery consumption
        battery = Mathf.Max(
            0f,
            battery - batteryDrainRate * Time.deltaTime
        );

        // Periodic pest detection
        detectionTimer += Time.deltaTime;

        if (detectionTimer >= detectionInterval)
        {
            detectionTimer = 0f;
            UpdatePestLevel();
        }
    }

    private void UpdatePestLevel()
    {
        GameObject[] bugs = GameObject.FindGameObjectsWithTag(bugTag);

        int count = 0;
        float radiusSquared = detectionRadius * detectionRadius;

        foreach (GameObject bug in bugs)
        {
            if ((bug.transform.position - transform.position).sqrMagnitude
                <= radiusSquared)
            {
                count++;

                if (count >= 20)
                    break;
            }
        }

        pestLevel = count;
    }

    public void RechargeBattery()
    {
        battery = Mathf.Min(100f, battery + rechargeRate * Time.deltaTime);
    }
}
