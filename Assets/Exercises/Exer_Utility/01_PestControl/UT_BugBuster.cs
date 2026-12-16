using UnityEngine;
using Utility;
using BTs;
using MotorBehaviours;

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
        Action recharge = new BT_Recharge();
        recharge.Name = "Recharge";
        Action idle = new BT_IdleMode();
        idle.Name = "Idle";
    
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
        
        // --- EXTERMINATE
        Consideration numberOfBugs = new Consideration("pestLevel", Curves.MILD_LOGARITHMIC, "Pest Level");
        
        // --- RECHARGE
        Consideration batteryLevel = new Consideration("battery", Curves.INVERTED_MEDIUM_SIGMOID, "Battery Level");
        
        
        // --- IDLE MODE
        Consideration iddleConsideration = new Consideration("idleUtility", Curves.Linear, "Idle constant");
           
        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        /* bind each action to its consideration or scorer with Bind(action, consideration/scorer)
           Bind(walk, walkConsideration)
           Bind(sleep, sleepScorer);
           ...
        */
    
        Bind(exterminate, numberOfBugs);
        Bind(recharge, batteryLevel);
        Bind(idle, iddleConsideration);
        
    
        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
        /* for each action set its appropiate inertia with SetInertia(action, inertiaLevel)
           SetInertia(walk, 0);
           SetInertia(sleep, 0.3);
           ...
        */
        SetInertia(recharge, 0.5f);
        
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

         new ACTION_EnableScript<MB_ConstantRotation>(),

         new ACTION_Arrive(
            "theBug",
            "arrivalTolerance",
            "slowdownRadius"
         ),

         new ACTION_WaitForSeconds("1.5f"), 
         new ACTION_Destroy("theBug") ,
         
         new ACTION_DisableScript<MB_ConstantRotation>()
        
            
      ); // sequence ends here 
   } // on construction ends here

   public override void OnAbort()
   {
      // Arrive being an ACTION has its own OnAbort method.
      GetComponent<MB_ConstantRotation>().enabled = false;
      GetComponent<LineRenderer>().enabled = false;
   }
}

class BT_Recharge : BehaviourTree
{
   public override void OnConstruction()
   {
      root = new Sequence(
         // go to the recharging station
         new ACTION_Arrive("rechargingStation", "0.5f", "5f"),
         // once there, pulsate
         new ACTION_EnableScript<Pulsate>(),
         // recharge
         new LambdaAction(() =>
         {
            if (blackboard.Get<float>("battery") > 99) 
               return Status.SUCCEEDED;
            else
            {
               ((BugBusterBLACKBOARD)blackboard).RechargeBattery();
               return Status.RUNNING;
            }
         }),
         
         // and stop pulsating
         new ACTION_DisableScript<Pulsate>()
      );
   }
   public override void OnAbort()
   {
      GetComponent<Pulsate>().enabled = false;
   }
}

class BT_IdleMode : BehaviourTree
{
   public override void OnConstruction()
   {
      root = new Sequence(
         new LambdaAction(() =>
         {
            blackboard.Put("isIdle", true);
            return Status.SUCCEEDED;
         }),
         new ACTION_RunForever()
      );
   }

   public override void OnAbort()
   {
      blackboard.Put("isIdle", false);
   }
   
}