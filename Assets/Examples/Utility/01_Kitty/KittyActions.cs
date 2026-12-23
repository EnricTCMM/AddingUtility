using BTs;

public class KittyActions
{
    public class FeedAction : BehaviourTree
    {
        public override void OnConstruction()
        {
            KittyBlackboard kbb = (KittyBlackboard)blackboard;

            root = new Sequence(
                new ACTION_Arrive("Food"), // go where food is
                // let's say it takes some 3 seconds for Kitty to get completely satiated
                new ACTION_WaitForSeconds("3"),
                new LambdaAction(() =>
                {
                    kbb.hunger = 0;
                    return Status.SUCCEEDED;
                })
            );
        }
    }

    public class SleepAction : BehaviourTree
    {
        public override void OnConstruction()
        {
            KittyBlackboard kbb = (KittyBlackboard)blackboard;

            root = new Sequence(
                new ACTION_Arrive("Mat"),
                new LambdaAction(() =>
                {
                    kbb.RestABit();
                    if (kbb.fatigue == 0) return Status.SUCCEEDED;
                    else return Status.RUNNING;
                })
            );
        }
    }

    public class PlayAction : BehaviourTree
    {
        public override void OnConstruction()
        {
            KittyBlackboard kbb = (KittyBlackboard)blackboard;

            root = new Sequence(
                new ACTION_Arrive("Wool"),
                new LambdaAction(() =>
                {
                    kbb.PlayABit();
                    if (kbb.boredom == 0) return Status.SUCCEEDED;
                    else return Status.RUNNING;
                })
            );
        }
    }
}