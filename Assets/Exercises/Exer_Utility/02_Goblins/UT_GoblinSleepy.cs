using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_GoblinSleepy", menuName = "Utility/UT_GoblinSleepy", order = 1)]
public class UT_GoblinSleepy : UtilityActionSet
{
    public override void OnConstruction()
    {
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================


        Action sleep = ScriptableObject.CreateInstance<GoblinActions.Sleep>();
        sleep.Name = "SLEEP";
        Action eat = ScriptableObject.CreateInstance<GoblinActions.Eat>();
        eat.Name = "EAT";
        Action steal = ScriptableObject.CreateInstance<GoblinActions.Steal>();
        steal.Name = "STEAL";


        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================


        // --- SLEEP (depends on fatigue)
        Consideration fatigueConsideration =
            new Consideration("fatigue", Curves.MILD_LOGARITHMIC, "Fatigue consideration");
        
        // --- EAT (depends on hunger and on food availability)
        Consideration hungerConsideration =
            new Consideration("hunger", Curves.MEDIUM_EXPONENTIAL, "hunger consideration");
        Consideration foodAvailableConsideration = 
            new Consideration("foodAvailable", Curves.Linear, "food available consideration");
        Scorer eatScorer = new Scorer("Eat scorer", AggregationPolicy.MULTIPLY, hungerConsideration, foodAvailableConsideration);
        
        // --- STEAL (depends on greed, treasure availability and fatigue -sleepy goblins are less prone to stealing-)
        Consideration greedConsideration =
            new Consideration("greed", Curves.MEDIUM_EXPONENTIAL, "greed consideration");
        Consideration fatigueForStealConsideration = 
            new Consideration("fatigue", Curves.INVERTED_MILD_EXPONENTIAL);
        Consideration treasureAvailableConsideration = 
            new Consideration("treasureAvailable", Curves.Linear, "treasure available consideration");
        Scorer stealScorer = new Scorer("Scorer Steal", AggregationPolicy.MULTIPLY, greedConsideration,
            fatigueForStealConsideration, treasureAvailableConsideration);

        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================


        Bind(sleep, fatigueConsideration);
        Bind(eat, eatScorer);
        Bind(steal, stealScorer);


        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================

        SetInertia(sleep, 0.5f);
    } // OnConstruction ends here
} // UtilityActionSet ends here