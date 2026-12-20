using System;
using UnityEngine;

public class HealerBLACKBOARD : DynamicBlackboard
{
    [Header("Health")]
    [Range(0f, 100f)]
    public float groupHealth = 100f;
    [Range(0f, 100f)]
    public float selfHealth = 100f;

    [Header("Mana")]
    [Range(0f, 100f)]
    public float mana = 100f;
    public float manaRecoveryRate = 10f;
    public float healManaCost = 20f;
    public float selfHealManaCost = 15f;

    [Header("Healing")]
    public float healthIncrementPerHeal = 30f;
    public float selfHealthIncrementPerHeal = 25f;
    public float selfHealTime = 10f;

    [Header("Stone Collection")]
    public string stoneTag = "STONE";
    public float stoneDetectionRadius = 20f;
    [Range(0f, 20f)]
    [HideInInspector]public float distanceToNearestStone = 20f;
    public int stonesCollected = 0;

    [Header("Default Action")]
    [Range(0f, 1f)]
    public float prayUtility = 0.1f;

    [Header("Scene References")]
    [HideInInspector] public GameObject mostInjuredSoldier;
    public GameObject manaCrystal;
    public GameObject altar;
    [HideInInspector] public GameObject nearestStone;

    public void OnHeal()
    {
        mana -= healManaCost;
    }

    public void OnSelfHeal()
    {
        mana = Math.Max(0, selfHealManaCost);
        selfHealth = Mathf.Min(100, selfHealth+selfHealthIncrementPerHeal);
    }

    public void OnCollectStone()
    {
        stonesCollected++;
    }
    
    public void AbsorbMana()
    {
        mana = Mathf.Min(100f, mana + manaRecoveryRate*Time.deltaTime);
    }
    
    // TODO cal incloure tota la sensorica...
}