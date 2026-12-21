using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_Goat", menuName = "Utility/UT_Goat", order = 1)]
public class UT_Goat : UtilityActionSet
{
    public override void OnConstruction()
    {
        // ==========================================
        // 1. ACTION INSTANTIATION 
        // ==========================================
        // All goat-specific actions are defined in GoatActions.cs 
        Action eat = ScriptableObject.CreateInstance<GoatActions.BT_Eat>();
        Action sleep = new GoatActions.ACTION_Sleep();
        Action evade = new GoatActions.ACTION_Evade("predator");
        Action wander = ScriptableObject.CreateInstance<GoatActions.BT_GoatConstrainedWander>();
        eat.Name = "Eat";
        wander.Name = "Wander";
        
        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================

        //--- EATING (hunger, distance to cabbage)
        Scorer eatScorer = new Scorer("EatScorer", AggregationPolicy.MULTIPLY);
        eatScorer.AddConsideration(new Consideration("hunger", Curves.Linear, "hunger/eat consid."));
        eatScorer.AddConsideration(new Consideration("DistanceToCabbage", Curves.INVERTED_AGGRESSIVE_EXPONENTIAL, "dist cabbage consid."));

        // --- SLEEPING (energy, panicLevel)
        Scorer sleepScorer = new Scorer("SleepScorer", AggregationPolicy.MULTIPLY);
        sleepScorer.AddConsideration(new Consideration("energy", Curves.InvertedSigmoid(24f, 0.2f), "energy consid."));
        sleepScorer.AddConsideration(new Consideration("panicLevel", Curves.INVERTED_AGGRESSIVE_LOGARITHMIC, "panic/sleep consid"));
        

        // --- FLEEING (panicLevel)
        // panic is a very strong emotion. Very little panic is enough
        Consideration fleeingConsideration = new Consideration("panicLevel", Curves.MEDIUM_LOGARITHMIC, "panic/flee consid.");

        // --- WANDERING (fallback action)
        Consideration wanderingConsideration = new Consideration("WanderDrive", Curves.Linear, "wanderDrive consid.");


        // ============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // ============================================
        Bind(eat, eatScorer);
        Bind(sleep, sleepScorer);
        Bind(evade, fleeingConsideration);
        Bind(wander, wanderingConsideration);

        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
           SetInertia(eat, 0.10f); // some commitment to eating make come handy 
           SetInertia(sleep, 0.2f); // sleep has a considerable inertia (inertia being higher than wander drive, only hunger or wolf wake up goat)
        // fleeing has no inertia
        // wandering has no inertia
    }
}
