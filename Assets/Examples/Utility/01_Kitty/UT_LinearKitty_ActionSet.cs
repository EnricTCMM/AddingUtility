using UnityEngine;
using Utility;
using BTs;

// removing inertia shows what thrashing means in this context

[CreateAssetMenu(fileName = "UT_LinearKitty_ActionSet", menuName = "Utility/UT_LinearKitty_ActionSet", order = 1)]
public class UT_LinearKitty_ActionSet : UtilityActionSet
{
    public override void OnConstruction()
    {
        // ==========================================
        // 1. ACTION INSTANTIATION
        // ==========================================
        Action feedAction = ScriptableObject.CreateInstance<KittyActions.FeedAction>();
        Action sleepAction = ScriptableObject.CreateInstance<KittyActions.SleepAction>();
        Action playAction = ScriptableObject.CreateInstance<KittyActions.PlayAction>();
        feedAction.Name = "FEED";
        sleepAction.Name = "SLEEP";
        playAction.Name = "PLAY";

        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================
        
        // --- FEED (Hunger) ---
        Consideration hungerConsideration = new Consideration("Hunger", Curves.Linear, "Hunger Consid.");
        
        // --- SLEEP (Fatigue) ---
        Consideration fatigueConsideration = new Consideration("Fatigue", Curves.Linear, "Sleep Fatigue Consid.");
        
        // --- PLAY (Boredom + Fatigue Inhibitor) ---
        Consideration boredomConsideration = new Consideration("Boredom", Curves.Linear, "Boredom Consid.");
        
        // 2nd Consideration: Fatigue inhibits play. INVERTED CURVE
        // As Fatigue goes from 0 to 100, the output of this consideration goes from 1 to 0.
        Consideration playFatigueInhibitor = new Consideration("Fatigue", Curves.InverseLinear, "Fatigue Inhibitor Consid.");
        
        // The Scorer multiplies both. If the kitty is too tired, the inhibitor approaches 0,
        // dragging the total play score down regardless of how bored the kitty is.
        Scorer playScorer = new Scorer("Play Scorer", AggregationPolicy.MULTIPLY, boredomConsideration, playFatigueInhibitor);

        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        Bind(feedAction, hungerConsideration);
        Bind(sleepAction, fatigueConsideration);
        Bind(playAction, playScorer);

        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
        // Prevents state thrashing when scores are too close.
        SetInertia(feedAction, 0.40f);  // Keep eating once started
        SetInertia(sleepAction, 0.65f); // Vey high inertia: do not wake up easily (sleep soundly)
        SetInertia(playAction, 0.25f);  // Not easily distracted from playing
    }
    
} // UtilityActionSet ends here
