using UnityEngine;
using BTs;

[CreateAssetMenu(fileName = "BT_exerProva", menuName = "Behaviour Trees/BT_exerProva", order = 1)]
public class BT_exerProva : BehaviourTree
{
    /* If necessary declare BT parameters here. 
       All public parameters must be of type string. All public parameters must be
       regarded as keys in/for the blackboard context.
       Use prefix "key" for input parameters (information stored in the blackboard that must be retrieved)
       use prefix "keyout" for output parameters (information that must be stored in the blackboard)

       e.g.
       public string keyDistance;
       public string keyoutObject 

       NOTICE: BT's with parameters cannot be constructed using ScriptableObject.CreateInstance<>
       An explicit constructor with new must be used. Unity will complain...
       Whenever possible, use parameter-less BT's. Use blackboard to pass information.
       TOP-level BTs (those attached to the executor) cannot have parameters
       
       In future versions, BT parameters may cease to exit

     */

     // construtor
    public BT_exerProva()  { 
        /* Receive BT parameters and set them. Remember all are of type string */
    }
    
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

            new LambdaAction(() =>
            {
                GameObject bug = blackboard.Get<GameObject>("theBug");

                if (bug == null)
                    return Status.FAILED;

                Object.Destroy(bug);

                return Status.SUCCEEDED;
            })
            
        ); // sequence ends here 
        
    } // on construction ends here
}
