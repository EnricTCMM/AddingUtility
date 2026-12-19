using UnityEngine;

public class GoblinBLACKBOARD : DynamicBlackboard
{
    [Header("Needs")]

    [Range(0f, 100f)]
    public float greed = 40f;
    [Range(0f, 100f)]
    public float hunger = 50f;
    [Range(0f, 100f)]
    public float fatigue = 60f;
    
    [Header("Need Increase Rates")]
    public float greedIncreaseRate = 1f;
    public float hungerIncreaseRate = 1f;
    public float fatigueIncreaseRate = 1f;
    
    [Header("Eating")]
    public float hungerReductionPerUnit = 25;
    [HideInInspector]public GameObject theFood;
    [HideInInspector] public int foodConsumed = 0;
    public GameObject myBowl;
    public GameObject kitchen;
    [HideInInspector] public string onFoodEaten = "OnFoodEaten";

    [Header("Sleeping")]
    public float fatigueRecoveryRate = 5f;
    [HideInInspector] public float timeSpentSleeping = 0;
    public GameObject myBed;
    
    [Header("Stealing")]
    public float greedReductionPerUnit = 25;
    [HideInInspector]public GameObject theStolenThing;
    [HideInInspector] public int itemsStolen = 0;
    public GameObject mySafe;
    public GameObject treasureChamber;
    [HideInInspector]public string onItemStolen = "OnItemStolen";

    // "veto" properties
    [HideInInspector] [Range(0,1)] public int foodAvailable = 0; 
    [HideInInspector] [Range(0,1)] public int treasureAvailable = 0; 
    

    private void Update()
    {
        greed = Mathf.Min(100f,
            greed + greedIncreaseRate * Time.deltaTime);

        hunger = Mathf.Min(100f,
            hunger + hungerIncreaseRate * Time.deltaTime);

        fatigue = Mathf.Min(100f,
            fatigue + fatigueIncreaseRate * Time.deltaTime);
        
        foodAvailable = kitchen.GetComponent<SimpleCounter>().count>0?1:0;
        treasureAvailable = treasureChamber.GetComponent<SimpleCounter>().count>0?1:0;
    }


    public void OnItemStolen()
    {
        greed = Mathf.Max(0f, greed - greedReductionPerUnit);
        itemsStolen++;
    }

    public void OnFoodEaten()
    {
        hunger = Mathf.Max(0f, hunger - hungerReductionPerUnit);
        foodConsumed++;
    }

    public void SleepABit()
    {
        fatigue = Mathf.Max(0f, fatigue - fatigueRecoveryRate * Time.deltaTime);
        timeSpentSleeping += Time.deltaTime;
    }
}