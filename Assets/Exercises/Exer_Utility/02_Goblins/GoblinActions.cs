using BTs;
using UnityEngine;

public class GoblinActions
{
    public class Eat : BehaviourTree
    {
        public override void OnConstruction()
        {
            Sequence mainSeq = new Sequence(
                // find an instance of something edible
                new ACTION_FindInstanceWithinRadius("1000", "edibleTag", "theFood",
                    "TAKEN"), // sync version, changes tag
                // go there
                new ACTION_Arrive("theFood"),
                new ACTION_Destroy("theFood"),
                // the food disappears
                // new ACTION_Destroy("theFood"),
                // it takes some time to eat
                // new ACTION_WaitForSeconds("eatingTime"),
                // and now the food has its effect
                new ACTION_Arrive("myBowl"),
                new ACTION_SendMessage("onFoodEaten") // a lambda action could have had the same effect
            );
            root = mainSeq;
        }
        // TODO OnAbort should rollback the changes made to the food instance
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

    public class Steal : BehaviourTree
    {
        public override void OnConstruction()
        {
            Sequence mainSeq = new Sequence(
                new ACTION_FindInstanceWithinRadius("1000", "stealableTag", "theStolenThing", "TAKEN"),
                new ACTION_Arrive("theStolenThing"),
                //new ACTION_Take("theStolenThing"),
                //new ACTION_Deactivate("theStolenThing"),
                new ACTION_Arrive("mySafe"),
                //new ACTION_Drop("theStolenThing"),
                //new ACTION_Activate("theStolenThing"),
                new ACTION_Destroy("theStolenThing"),
                new ACTION_SendMessage("onItemStolen")
            );

            root = mainSeq;
        }
    }
}