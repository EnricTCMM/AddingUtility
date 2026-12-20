using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_Healer", menuName = "Utility/UT_Healer", order = 1)]
public class UT_Healer : UtilityActionSet
{
    public override void OnConstruction()
    {
    
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================
        
        Action healSoldier = ScriptableObject.CreateInstance<HealerActions.HealSoldier>();
        healSoldier.Name = "Heal Soldier";
        Action healYourSelf = ScriptableObject.CreateInstance<HealerActions.HealYourSelf>();
        healYourSelf.Name = "Heal Yourself";
        Action absorbMana = ScriptableObject.CreateInstance<HealerActions.AbsorbMana>();
        absorbMana.Name = "Absorb Mana";
        Action collectSone = ScriptableObject.CreateInstance<HealerActions.CollectStone>();
        collectSone.Name = "Collect Stone";
        Action pray = ScriptableObject.CreateInstance<HealerActions.Pray>();
        pray.Name = "Pray";

        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================

        /* --For each action create its considerations.

           // --- SLEEP (mention properties it depends on)
           Consideration considerationOne = new Consideration("BlackboardKey", Curves.Linear, "ConsiderationName")
           Consideration considerationTwo = new Consideration("AnotherKey", Curves.InvertedExponential(3f), "AnotherConsiderationName")
           ...
           --if an action has more than a consideration, create a scorer and add the considerations to the scorer
           Scorer myActionScorer = new Scorer("MyActionScorer", AggregationPolicy.ADJUSTED_MULTIPLY);
           myActionScorer.AddConsiderations(considerationOne, considerationTwo, ...)

        */

        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        /* bind each action to its consideration or scorer with Bind(action, consideration/scorer)
           Bind(walk, walkConsideration)
           Bind(sleep, sleepScorer);
           ...
        */


        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
        /* for each action that requiers it, set its appropiate inertia with SetInertia(action, inertiaLevel)
           SetInertia(sleep, 0.3);
           ...
        */

    } // OnConstruction ends here
    
    // (OPTIONAL) ACTION DEFINITION HERE
    // Actions defined here do not name-collide with actions defined elsewhere
    
} // UtilityActionSet ends here

//  (OPTIONAL) ACTION DEFINITION HERE 
// Actions defined here may name-collide with actions defined elsewhere 