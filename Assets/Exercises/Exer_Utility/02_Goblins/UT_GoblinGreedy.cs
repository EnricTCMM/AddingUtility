using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_GoblinGreedy", menuName = "Utility/UT_GoblinGreedy", order = 1)]
public class UT_GoblinGreedy : UtilityActionSet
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


        // --- SLEEP (depends on fatigue and greed. Greedy goblins are less prone to sleeping)
        Consideration fatigueConsideration =
            new Consideration("fatigue", Curves.MEDIUM_EXPONENTIAL, "Fatigue consideration");
        Consideration greedForSleepConsideration = 
            new Consideration("greed", Curves.INVERTED_MILD_EXPONENTIAL, "Greed for Sleep Consideration");
        Scorer sleepScorer = new Scorer("Sleep scorer", AggregationPolicy.MULTIPLY, fatigueConsideration, greedForSleepConsideration);
        
        // --- EAT (depends on hunger but also on food availability)
        Consideration hungerConsideration =
            new Consideration("hunger", Curves.MEDIUM_EXPONENTIAL, "hunger consideration");
        Consideration foodAvailableConsideration = 
            new Consideration("foodAvailable", Curves.Linear, "food available consideration");
        Scorer eatScorer = new Scorer("Eat scorer", AggregationPolicy.MULTIPLY, hungerConsideration, foodAvailableConsideration);
        
        // --- STEAL (depends on greed but also treaseure availability)
        Consideration greedConsideration =
            new Consideration("greed", Curves.MILD_LOGARITHMIC, "greed consideration");
        Consideration treasureAvailableConsideration = 
            new Consideration("treasureAvailable", Curves.Linear, "treasure available consideration");
        Scorer stealScorer = new Scorer("Steal scorer", AggregationPolicy.MULTIPLY, greedConsideration, treasureAvailableConsideration);

        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================


        Bind(sleep, sleepScorer);
        Bind(eat, eatScorer);
        Bind(steal, stealScorer);


        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================

        SetInertia(sleep, 0.5f);
    }

} // UtilityActionSet ends here

