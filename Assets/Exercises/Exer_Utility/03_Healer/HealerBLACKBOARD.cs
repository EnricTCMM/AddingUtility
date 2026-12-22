using System;
using UnityEngine;

public class HealerBLACKBOARD : DynamicBlackboard
{
    [Header("Health")] 
    [Range(0f, 100f)] public float groupHealth = 100f;
    [Range(0f, 100f)] public float selfHealth = 100f;
    public float damageQuantum = 10f;

    [Header("Mana")] 
    [Range(0f, 100f)] public float mana = 100f;
    public float manaRecoveryRate = 10f;
    public float healManaCost = 5f;
    public float selfHealManaCost = 5f;

    [Header("Healing")] 
    public float healthIncrementPerHeal = 10f;
    public float selfHealthIncrementPerHeal = 15f;
    public float healTime = 1f;
    public float selfHealTime = 3f;
    // a couple of calculated boolean-like properties, useful in vetoes.
    [Range(0,1)] public float canHealSoldier => mana >= healManaCost ? 1 : 0;
    [Range(0,1)] public float canHealSelf => mana >= selfHealManaCost ? 1 : 0;

    [Header("Stone Collection")] 
    public string stoneTag = "STONE";
    public float stoneDetectionRadius = 20f;
    [Range(0f, 21)] [HideInInspector] public float distanceToNearestStone = 21f; // 21 means no stone around
    public int stonesCollected = 0;

    [Header("Default Action")] [Range(0f, 1f)]
    public float prayUtility = 0.1f;

    [Header("Sensoring")] 
    public float sensorInterval = 0.4f;
    [HideInInspector] private float timeSinceLastSensor = 0;

    [Header("Scene References")] 
    public GameObject army;
    public GameObject manaCrystal;
    public GameObject altar;
    [HideInInspector] public GameObject nearestStone;
    [HideInInspector] public GameObject soldierToHeal;

    public void Awake()
    {
        Sensor();
    }
    
    public void Update()
    {
        // every sensor interval 
        // sensor the surroundings for objects and stuff of interest
        timeSinceLastSensor += Time.deltaTime;
        if (timeSinceLastSensor >= sensorInterval)
        {
            Sensor();
            timeSinceLastSensor = 0;
        }
    }

    public void OnHeal()
    {
        mana = Mathf.Max(0f, mana - healManaCost);
    }

    public void OnSelfHeal()
    {
        mana = Math.Max(0, mana-selfHealManaCost);
        selfHealth = Mathf.Min(100, selfHealth + selfHealthIncrementPerHeal);
    }

    public void OnCollectStone()
    {
        stonesCollected++;
    }

    public void AbsorbMana()
    {
        mana = Mathf.Min(100f, mana + manaRecoveryRate * Time.deltaTime);
    }
    
    public void OnDamage ()
    {
        selfHealth = Mathf.Max(0f, selfHealth - damageQuantum);
    }

    public GameObject GetMostInjuredSoldier()
    {
        GameObject result = army.transform.GetChild(0).gameObject;
        float lowest = result.GetComponent<SoldierBlackboard>().health;

        foreach (Transform child in army.transform)
        {
            GameObject soldier = child.gameObject;
            if (soldier.GetComponent<SoldierBlackboard>().health < lowest)
            {
                result = soldier;
                lowest = soldier.GetComponent<SoldierBlackboard>().health;
            }
        }

        if (lowest == 100) return null;
        else return result;
    }

    public GameObject GetNearestStone()
    {
        return SensingUtils.FindInstanceWithinRadius(gameObject, stoneTag, stoneDetectionRadius);
    }

    public void Sensor()
    {
        // Find the most injured soldier.
        GameObject mostInjured = GetMostInjuredSoldier();

        // Group health always reflects the lowest health.
        groupHealth = mostInjured != null
            ? mostInjured.GetComponent<SoldierBlackboard>().health
            : 100f;

        // Select the soldier to heal, applying hysteresis.
        if (mostInjured == null)
        {
            soldierToHeal = null;
        }
        else if (soldierToHeal == null)
        {
            soldierToHeal = mostInjured;
        }
        else
        {
            float previousHealth =
                soldierToHeal.GetComponent<SoldierBlackboard>().health;

            // Keep the previous target if still injured and
            // no more than 20 health points above the minimum.
            if (previousHealth >= 100f ||
                previousHealth - groupHealth > 20f)
            {
                soldierToHeal = mostInjured;
            }
        }

        // Detect the nearest stone.
        nearestStone = GetNearestStone();

        if (nearestStone != null)
            distanceToNearestStone =
                SensingUtils.DistanceToTarget(gameObject, nearestStone);
        else
            distanceToNearestStone = stoneDetectionRadius + 1f;
    }
}