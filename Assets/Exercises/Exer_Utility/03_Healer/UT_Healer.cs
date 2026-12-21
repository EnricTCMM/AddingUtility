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
        
        
        // --- HEAL SOLDIER (depends on group health plus a veto: cannot heal if mana is not enough )
        Consideration groupHealthConsideration = new Consideration("groupHealth", Curves.INVERTED_MILD_EXPONENTIAL, "Group Health Consideration");
        Consideration canHealSoldierConsideration = new Consideration("canHealSoldier", Curves.Linear, "Can Heal Soldier Consideration");
        Scorer healSoldierScorer = new Scorer("Heal Soldier Scorer", AggregationPolicy.MULTIPLY, groupHealthConsideration, canHealSoldierConsideration);
        
        // --- HEAL YOURSELF (depends on selfHealth plus a veto: cannot heal if mana is not enough)
        Consideration selfHealthConsideration = new Consideration("selfHealth", Curves.INVERTED_MILD_EXPONENTIAL, "Self Health Consideration");
        Consideration canHealYourselfConsideration = new Consideration("canHealSelf", Curves.Linear, "Can Heal Yourself Consideration");
        Scorer healYourselfScorer = new Scorer("Heal Yourself Scorer", AggregationPolicy.MULTIPLY, selfHealthConsideration, canHealYourselfConsideration);
        
        // --- ABSORB MANA (depends on mana)
        Consideration manaConsideration = new Consideration("mana", Curves.INVERTED_MEDIUM_EXPONENTIAL, "Mana Consideration");
        
        // --- COLLECT STONE (depends on distance to nearest stone)
        // Maxium utility is 0.3 no matter how near the stone may be
        Consideration distanceToNearestStoneConsideration = new Consideration("distanceToNearestStone",
            (t) =>
            {
                return Mathf.Max(0.3f, Curves.INVERTED_MEDIUM_LOGARITHMIC(t));
            } ,
            "Distance to Nearest Stone Consideration");
        
        // --- PRAY (fallback action. Depend on constant value in prayUtility)
        Consideration prayConsideration = new Consideration("prayUtility", Curves.Linear, "Pray Consideration");
        
        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
     
        Bind(healSoldier, healSoldierScorer);
        Bind(healYourSelf, healYourselfScorer);
        Bind(absorbMana, manaConsideration);
        Bind(collectSone, distanceToNearestStoneConsideration);
        Bind(pray, prayConsideration);


        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================

        SetInertia(healSoldier, 0.3f);
        SetInertia(healYourSelf, 0.4f);
        SetInertia(absorbMana, 0.5f);  // too high? mana absorption not interrupted even if badly injured soldier
        

    } // OnConstruction ends here
    
    
    
} // UtilityActionSet ends here
