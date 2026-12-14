using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_BugBuster", menuName = "Utility/UT_BugBuster", order = 1)]
public class UT_BugBuster : UtilityActionSet
{
    public override void OnConstruction()
    {
    
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================
        /* Instantiate actions and (optionally) set a proper name
           Action sleep = ...
           sleep.Name = "";
        */
        
        Action exterminate = new BT_Exterminate();
        exterminate.Name = "Exterminate";
    
        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================
        
        /* --For each action create its considerations.
        
           // --- SLEEP (mention properties it depends on)
           considerationOne = new Consideration("BlackboardKey", Curves.Linear, "ConsiderationName")
           considerationTwo = new Consideration("AnotherKey", Curves.InvertedExponential(3f), "AnotherConsiderationName")
           ...
           --if an action has more than a consideration, create a scorer and add the considerations to the scorer
           Scorer myActionScorer = new Scorer("MyActionScorer", AggregationPolicy.ADJUSTED_MULTIPLY);
           myActionScorer.AddConsiderations(considerationOne, considerationTwo, ...)
            
        */
        
        Consideration numberOfBugs = new Consideration("pestLevel", Curves.Linear, "Pest Level");
        
        
           
        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        /* bind each action to its consideration or scorer with Bind(action, consideration/scorer)
           Bind(walk, walkConsideration)
           Bind(sleep, sleepScorer);
           ...
        */
    
        Bind(exterminate, numberOfBugs);
        
    
        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
        /* for each action set its appropiate inertia with SetInertia(action, inertiaLevel)
           SetInertia(walk, 0);
           SetInertia(sleep, 0.3);
           ...
        */
        
    } // OnConstruction ends here
    
    // ACTION DEFINITION HERE
    // Actions defined here do not name-collide with actions defined elsewhere
    
} // UtilityActionSet ends here

// ACTION DEFINITION HERE 
// Actions defined here may name-collide with actions defined elsewhere 

class BT_Exterminate : BehaviourTree
{
   public override void OnConstruction()
   {
      root = new Sequence(

         new ACTION_FindInstanceWithinRadius(
            "detectionRadius",
            "bugTag",
            "theBug"
         ),

         new ACTION_FireLaser("theBug", "laserDuration"),
         new ACTION_StopMovement("theBug"),

         new ACTION_Arrive(
            "theBug",
            "arrivalTolerance",
            "slowdownRadius"
         ),

         new ACTION_WaitForSeconds("1.5f"), 
         new ACTION_Destroy("theBug") 
        
            
      ); // sequence ends here 
   } // on construction ends here
}