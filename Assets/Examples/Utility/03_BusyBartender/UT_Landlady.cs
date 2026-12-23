using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_Landlady", menuName = "Utility/UT_Landlady", order = 1)]
public class UT_Landlady : UtilityActionSet
{
    /*
    [Range(0, 20)]  public int clientsWaitingBeer = 0;
    [Range(0, 5)] public int dirtyTables = 0;
    [Range(0, 4)] public int sleepingDrunkards = 0;
    [Range(0, 1)] public int activeQuarrels = 0;
    [Range(0, 100)] public int tankardsInBarrel = 0;
    [Range(0, 1)] public float baselineUtility = 0.1f;
    */
    
    public override void OnConstruction()
    {
        
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================
        Action serveBeer = ScriptableObject.CreateInstance<LandladyActions.BT_ServeBeer>();
        serveBeer.Name = "SERVE BEER";
        Action cleanTables = ScriptableObject.CreateInstance<LandladyActions.BT_CleanTable>();
        cleanTables.Name = "CLEAN TABLES";
        Action refill = ScriptableObject.CreateInstance<LandladyActions.BT_Refill>();
        refill.Name = "REFILL";
        Action kickOutDrunkards = ScriptableObject.CreateInstance<LandladyActions.BT_KickOutDrunkards>();
        kickOutDrunkards.Name = "KICK OUT DRUNKARDS";
        Action stopQuarrel = ScriptableObject.CreateInstance<LandladyActions.BT_StopQuarrel>();
        stopQuarrel.Name = "STOP QUARREL";
        Action contemplateUniverse = ScriptableObject.CreateInstance<LandladyActions.BT_Contemplate>();
        contemplateUniverse.Name = "CONTEMPLATE UNIVERSE";
        
        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================
        
        // --- SERVE BEER (clientsWaitingbeer, tankardsInBarrel, clientsQuarreling)
        Scorer serveBeerScorer = new Scorer("ServeBeerScorer", AggregationPolicy.MULTIPLY);
        // the more clients waiting for beer, the more urgent it is to serve them
        serveBeerScorer.AddConsideration(new Consideration("clientsWaitingBeer", Curves.AGGRESSIVE_LOGARITHMIC, "clients consid."));
        // zero tankards makes serving beer impossible (veto). Else go ahead and serve
        serveBeerScorer.AddConsideration(new Consideration("tankardsInBarrel",
            (x) => { return x == 0 ? 0 : 1;}, "tankardsInBarrel"));
        // A quarrel makes any other activity impossible (veto)
        serveBeerScorer.AddConsideration(new Consideration("activeQuarrels", Curves.InverseLinear, "quarrels/serve consid."));
        
        
        // --- CLEAN TABLE (dirtyTables, clientsQuarreling)
        Scorer cleanTablesScorer = new Scorer("CleanTablesScorer", AggregationPolicy.MULTIPLY);
        // the more dirty tables, the more urgent it is to clean them
        cleanTablesScorer.AddConsideration(new Consideration("dirtyTables", Curves.Linear, "dirtyTables"));
        // A quarrel makes any other activity almost impossible
        cleanTablesScorer.AddConsideration(new Consideration("activeQuarrels", Curves.InverseLinear, "clientsQuarreling"));
        
        
        // --- REFILL (tankardsInBarrel, clientsQuarreling)
        Scorer refillScorer = new Scorer("RefillScorer", AggregationPolicy.MULTIPLY);
        refillScorer.AddConsideration(new Consideration("tankardsInBarrel", Curves.INVERTED_AGGRESSIVE_LOGARITHMIC, "tankardsInBarrel"));
        // A quarrel makes any other activity impossible (veto)
        refillScorer.AddConsideration(new Consideration("activeQuarrels", Curves.InverseLinear, "clientsQuarreling"));
        
        
        // --- KICK OUT DRUNKARDS (sleepingDrunkards, clientsQuarreling) 
        Scorer kickOutDrunkardsScorer = new Scorer("KickOutDrunkardsScorer", AggregationPolicy.MULTIPLY);
        // the more drunkards sleeping, the more urgent it is to kick them out
        kickOutDrunkardsScorer.AddConsideration(new Consideration("sleepingDrunkards", Curves.MEDIUM_EXPONENTIAL, "sleepingDrunkards"));
        // A quarrel makes any other activity impossible (veto)
        kickOutDrunkardsScorer.AddConsideration(new Consideration("activeQuarrels", Curves.InverseLinear, "clientsQuarreling"));
        
        
        // --- STOP QUARREL (clientsQuarreling) 
        Consideration conClientsQuarreling = new Consideration("activeQuarrels", Curves.Linear, "activeQuarrels");
        // this action does not need inertia. Its utility is 0 or 1. If it starts, it will go uniterrupted to the end.

        
        // --- CONTEMPLATE THE UNIVERSE [FALLBACK ACTION]
        Consideration conBaseLine = new Consideration("baselineUtility", Curves.Linear, "baselineUtility");
        
        
        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        Bind(serveBeer, serveBeerScorer);
        Bind(cleanTables, cleanTablesScorer);
        Bind(refill, refillScorer);
        Bind(kickOutDrunkards, kickOutDrunkardsScorer);
        Bind(stopQuarrel, conClientsQuarreling);
        Bind(contemplateUniverse, conBaseLine);
        
        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
        SetInertia(serveBeer, 0.35f); // high inertia for serving a single beer
        SetInertia(cleanTables, 0.2f); // mid inertia for cleaning tables
        SetInertia(refill, 0.4f); // very high inertia for refilling the barrel
        SetInertia(kickOutDrunkards, 0.25f); // once started, end the job 
        // stopping a quarrel does not need inertia
        // contemplating the universe does not need inertia since it's just a fallback action
        
    }
}

 
