using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_Goblin", menuName = "Utility/UT_Goblin", order = 1)]
public class UT_Goblin : UtilityActionSet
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
        Consideration fatigueConsideration = new Consideration ("fatigue", Curves.Linear, "Fatigue consideration");
        // --- EAT (depends on hunger)
        Consideration hungerConsideration = new Consideration ("hunger", Curves.Linear, "hunger consideration");
        // --- STEAL (depends on greed)
        Consideration greedConsideration = new Consideration ("greed", Curves.Linear, "greed consideration");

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

    } // OnConstruction ends here
    
    
    
} // UtilityActionSet ends here
