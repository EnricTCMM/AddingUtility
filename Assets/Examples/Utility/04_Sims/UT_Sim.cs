
using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_Sim", menuName = "Utility/UT_Sim", order = 1)]
public class UT_Sim : UtilityActionSet
{
    public override void OnConstruction()
    {
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================
        Action sleep = ScriptableObject.CreateInstance<SimActions.BT_Sleep>();
        sleep.Name = "SLEEP";
        Action work = ScriptableObject.CreateInstance<SimActions.BT_Work>();
        work.Name = "WORK";
        Action useBathroom = ScriptableObject.CreateInstance<SimActions.BT_UseBathroom>();
        useBathroom.Name = "USE BATHROOM";
        Action eat = ScriptableObject.CreateInstance<SimActions.BT_Eat>();
        eat.Name = "EAT";
        Action entertain = ScriptableObject.CreateInstance<SimActions.BT_Entertain>();
        entertain.Name = "ENTERTAIN";
        
        
        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================
        
        // --- SLEEP (sleepiness)
        Consideration sleepinessConsideration = new Consideration("sleepiness", 
            (t) =>
            {
                // at night sleepiness behaves different than at day.
                SIM_Blackboard bl = (SIM_Blackboard)blackboard;
                if (bl.timeOfDay >= 22 || bl.timeOfDay <= 7)
                    return Curves.MILD_EXPONENTIAL(t); // at night almost linear
                else return Curves.AGGRESSIVE_EXPONENTIAL(t); // at day more aggressive
            },
            "sleepiness consid."
        );
       

        // --- WORK (dayOfWeek, timeOfDay)
        // work Monday to Friday (do not normalize)
        Consideration dayOfWeekConsideration = new Consideration("dayOfWeek",
            (t) => { return t >= 6 ? 0f : 1f; }, 
            "dayOfWeek consid.", false);
        // work from 9 to 17 (do not normalize). Constant utility 0.9 during working hours. 0 at any other time
        Consideration timeOfDayConsideration = new Consideration("timeOfDay",
            (t) => { return t >= 9 && t <= 17 ? 0.9f : 0f; }, 
            "timeOfDay consid.", false);
        
        Scorer workScorer = new Scorer("WorkScorer", AggregationPolicy.MULTIPLY);
        workScorer.AddConsiderations(dayOfWeekConsideration, timeOfDayConsideration);
        
        
        // --- USE BATHROOM (bladder)
        Consideration bladderConsideration = new Consideration("bladder", 
            Curves.AGGRESSIVE_EXPONENTIAL, "bladder consid.");
       

        // --- EAT (hunger)
        // shifted sigmoid. 
        Consideration hungerConsideration = new Consideration("hunger", Curves.Sigmoid(12, 0.7f), "hunger consid.");
        
        
        // --- ENTERTAIN (boredom)
        // this action is a fallback. That's the reason of the 0.2
        Consideration entertainmentConsideration = new Consideration( "boredom",
            (v) =>
            {
                return Mathf.Max(0.2f, Curves.MILD_EXPONENTIAL(v)); 
            }, 
            "boredom consid."
        );
        
        
        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        Bind(sleep, sleepinessConsideration);
        Bind(work, workScorer);
        Bind(eat, hungerConsideration);
        Bind(useBathroom, bladderConsideration);
        Bind(entertain, entertainmentConsideration);
        
        
        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
        SetInertia(sleep, 0.5f); // very high inertia for sleeping 
        // no inertia for working. It's 0 or 0.9. 0.9 makes it hard to interrupt.
        SetInertia(eat, 1f); // max inertia. Nothing can interrupt eating (not even bathroom)
        SetInertia(useBathroom, 1f); // this makes it uninterruptible.
        SetInertia(entertain, 0.25f); // moderate inertia. 
        
    } // OnConstruction ends here
}