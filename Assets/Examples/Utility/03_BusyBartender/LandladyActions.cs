using BTs;

public class LandladyActions
{
    public class BT_Contemplate : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Quiet(),
                new ACTION_Speak(
                    "I'm contemplating the <color=blue> universe </color> and asking myself about the meaning of life..."),
                // this is a never-ending behaviour.
                new ACTION_RunForever()
            );
        }
    }

    public class BT_StopQuarrel : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Quiet(),
                new ACTION_Speak("No quarreling in my place. I'm stopping this right now..."),
                new ACTION_WaitForSeconds("2"),
                new ACTION_Speak("Ready!"),
                new ACTION_WaitForSeconds("1"),
                new LambdaAction(() =>
                {
                    ((LANDLADY_Blackboard)blackboard).decClientsQuarreling();
                    return Status.SUCCEEDED;
                })
            );
        }
    }

    public class BT_KickOutDrunkards : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Quiet(),
                new ACTION_Speak("Hey! this is not a sleeping place for drunkards!"),
                new ACTION_WaitForSeconds("2"),
                new RepeatUntilFailureDecorator(
                    new Sequence(
                        new LambdaCondition(() =>
                        {
                            // fails (false) if all drunkards are gone. Then sequence fails and decorator succeeds
                            return ((LANDLADY_Blackboard)blackboard).sleepingDrunkards != 0;
                        }),
                        // new ACTION_Quiet(),
                        new ACTION_Speak("Out!"),
                        new ACTION_WaitForSeconds("0.5"),
                        new ACTION_Quiet(),
                        new LambdaAction(() =>
                        {
                            ((LANDLADY_Blackboard)blackboard).decSleepingDrunkards();
                            return Status.SUCCEEDED;
                        })
                    ) // sequence in decorator ends here 
                ), // repeat until failure decorator ends here
                new ACTION_Speak("Ready! Got rid of all the drunkards!")
            ); // sequence ends here
        }
    }

    public class BT_ServeBeer : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Quiet(),
                new ACTION_Speak("Coming with a beer to you..."),
                new ACTION_WaitForSeconds("1.5"),
                new ACTION_Speak("ready!"),
                new LambdaAction(() =>
                {
                    ((LANDLADY_Blackboard)blackboard).decClientsWaitingBeer();
                    ((LANDLADY_Blackboard)blackboard).decTankardsInBarrel();
                    return Status.SUCCEEDED;
                })
            );
        }
    }

    public class BT_CleanTable : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Quiet(),
                new ACTION_Speak("Let me clean a table..."),
                new ACTION_WaitForSeconds("2"),
                new ACTION_Speak("ready!"),
                new LambdaAction(() =>
                {
                    ((LANDLADY_Blackboard)blackboard).decDirtyTables();
                    return Status.SUCCEEDED;
                })
            );
        }
    }

    public class BT_Refill : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Quiet(),
                new ACTION_Speak("Refilling the barrel..."),
                new RepeatUntilFailureDecorator(
                    new Sequence(
                        new LambdaCondition(() =>
                        {
                            // fails (false) if the barrel is full. Then sequence fails and decorator succeeds
                            return ((LANDLADY_Blackboard)blackboard).tankardsInBarrel < 100;
                        }),
                        new LambdaAction(() =>
                        {
                            ((LANDLADY_Blackboard)blackboard).incTankardsInBarrel();
                            return Status.SUCCEEDED;
                        }),
                        new ACTION_WaitForSeconds("0.4") // refilling takes a while...
                    ) // sequence in decorator ends here
                ) // repeat until failure decorator ends here
            ); // sequence ends here
        }
    }
    
}