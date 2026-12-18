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


        // --- SLEEP (depends on fatigue)
        Consideration fatigueConsideration =
            new Consideration("fatigue", Curves.MEDIUM_EXPONENTIAL, "Fatigue consideration");
        // --- EAT (depends on hunger)
        Consideration hungerConsideration =
            new Consideration("hunger", Curves.MEDIUM_EXPONENTIAL, "hunger consideration");
        // --- STEAL (depends on greed and hunger -hungry goblins are less prone to stealing-)
        Consideration greedConsideration =
            new Consideration("greed", Curves.MILD_LOGARITHMIC, "greed consideration");
       

        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================


        Bind(sleep, fatigueConsideration);
        Bind(eat, hungerConsideration);
        Bind(steal, greedConsideration);


        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================

        SetInertia(sleep, 0.5f);
    }

} // UtilityActionSet ends here

