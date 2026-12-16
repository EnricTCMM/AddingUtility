using UnityEngine;

public class BugBusterBLACKBOARD : DynamicBlackboard
{
    [Header("Battery")]
    [Range(0f, 100f)]
    public float battery = 100f;
    public float batteryNormalDrainRate = 1f;
    public float batteryIdleDrainRate = 0.2f;
    public float rechargeRate = 10f;
    public GameObject rechargingStation;

    [Header("Pest Control")]
    [Range(0, 20)]
    public int pestLevel = 0;
    
    [Header("Bug Detection")]
    public string bugTag = "BUG";
    public float detectionRadius = 60f;
    public float detectionInterval = 1f;

    [Header("Laser configuration")] 
    public float laserDuration = 0.5f;
    
    [Header("Arrive parameters")]
    public float arrivalTolerance = 2f;
    public float slowdownRadius = 5f;
    
    [Header("Idle")]
    public bool isIdle = false;
    [Range(0f, 1f)]
    public float idleUtility = 0.05f;
    
    private float detectionTimer;
    
    private void Update()
    {
        // Battery consumption
        if (isIdle)
            battery = Mathf.Max(0f, battery - batteryIdleDrainRate * Time.deltaTime);
        else 
            battery = Mathf.Max(0f, battery - batteryNormalDrainRate * Time.deltaTime);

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
