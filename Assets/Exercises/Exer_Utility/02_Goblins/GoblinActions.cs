using BTs;
using UnityEngine;

public class GoblinActions
{
    public class Eat : BehaviourTree
    {
        public override void OnConstruction()
        {
            Sequence mainSeq = new Sequence(
                // check if the kitchen contains something edible
                new LambdaCondition(() =>
                {
                    return blackboard.Get<GameObject>("Kitchen").GetComponent<SimpleCounter>().count > 0;
                }),
                // go to the kitchen
                new ACTION_Arrive("kitchen"), 
                // decrement counter in kitchen (if still possible)
                new LambdaAction(() =>
                {
                    if (blackboard.Get<GameObject>("Kitchen").GetComponent<SimpleCounter>().count > 0)
                    {
                        blackboard.Get<GameObject>("Kitchen").GetComponent<SimpleCounter>().count--;
                        return Status.SUCCEEDED;
                    }
                    return Status.FAILED;
                         
                }),
                // go to bowl
                new ACTION_Arrive("myBowl"),
                // eat the food
                new ACTION_SendMessage("onFoodEaten") // a lambda action could have had the same effect
            );
            root = mainSeq;
        }
    }

    public class Steal : BehaviourTree
    {
        public override void OnConstruction()
        {
            Sequence mainSeq = new Sequence(
               
                // check if the treasure chamber contains something to steal. Reserve it
                new LambdaCondition(() =>
                {
                    return blackboard.Get<GameObject>("treasureChamber").GetComponent<SimpleCounter>().count > 0;
                }),
                // go to there
                new ACTION_Arrive("treasureChamber"), 
                // decrement counter in treasure chamber (if still possible)
                new LambdaAction(() =>
                {
                    if (blackboard.Get<GameObject>("treasureChamber").GetComponent<SimpleCounter>().count > 0)
                    {
                        blackboard.Get<GameObject>("treasureChamber").GetComponent<SimpleCounter>().count--;
                        return Status.SUCCEEDED;
                    }
                    return Status.FAILED;
                }),
                // go to bowl
                new ACTION_Arrive("mySafe"),
                // eat the food
                new ACTION_SendMessage("onItemStolen") // a lambda action could have had the same effect
            );

            root = mainSeq;
        }
    }
    
    public class Sleep : BehaviourTree
    {
        public override void OnConstruction()
        {
            Sequence mainSeq = new Sequence(
                // go to your bed
                new ACTION_Arrive("myBed"),
                // go on sleeping until fully recovered
                new RepeatUntilSuccessDecorator(
                    new LambdaAction(() =>
                    {
                        GoblinBLACKBOARD bl = (GoblinBLACKBOARD)blackboard;
                        bl.SleepABit();
                        if (bl.fatigue == 0) return Status.SUCCEEDED;
                        else return Status.RUNNING;
                    })
                )
            );
            root = mainSeq;
        }
    }

    
}