using BTs;
using UnityEngine;

public class HealerActions
{
    
    public class HealSoldier:BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                // retrieve the current most injured soldier
                new LambdaAction(() =>
                {
                    blackboard.Put("_currentSold", blackboard.Get<GameObject>("mostInjuredSoldier"));
                    return Status.SUCCEEDED;
                }),
                // go to the retrieved most injuried soldier
                new ACTION_Arrive("_currentSold"),
                // heal the soldier after the required time and pay the mana price
                new ACTION_WaitForSeconds("healTime"),
                new LambdaAction(() =>
                {
                    float toAdd = blackboard.Get<float>("healthIncrementPerHeal");
                    GameObject soldier = blackboard.Get<GameObject>("_currentSold");
                    soldier.SendMessage("OnHeal", toAdd);
                    gameObject.SendMessage("OnHeal");
                    // important: (re)sensoring is necessary to update the contents of mostInjuredSoldier
                    // or else mostInjuredSoldier will not be updated until the next sensory cycle
                    gameObject.SendMessage("Sensor");
                    return Status.SUCCEEDED;
                })
            );
        }   
    }

    public class HealYourSelf : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence
            (
                // self healing takes a while ...
                new ACTION_WaitForSeconds("selfHealTime"),
                // and then it justs happens
                new ACTION_SendMessage("OnSelfHeal")
            );
        }  
    }

    public class AbsorbMana : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                // go to the crystal
                new ACTION_Arrive("manaCrystal"),
                // and absorb the mana from it
                new RepeatUntilSuccessDecorator(
                    new LambdaAction(() =>
                        {
                            HealerBLACKBOARD bl = (HealerBLACKBOARD)blackboard;
                            bl.AbsorbMana();
                            if (bl.mana < 100) return Status.RUNNING;
                            else return Status.SUCCEEDED;
                        })
                ) // decorator ends here
            ); 
        }
    }
    

    public class CollectStone : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                // retrieve the nearest stone
                new LambdaAction(() =>
                {
                    blackboard.Put("_currentStone", blackboard.Get<GameObject>("nearestStone"));
                    return Status.SUCCEEDED;
                }),
                // just go to the nearest stone
                new ACTION_Arrive("_currentStone"),
                // destroy and accumulate
                new LambdaAction(() =>
                    {
                        GameObject stone = blackboard.Get<GameObject>("_currentStone");
                        stone.tag = "Untagged";
                        GameObject.Destroy(stone);
                        gameObject.SendMessage("OnCollectStone");
                        // important: (re)sensoring is necessary to update the contents of nearestStone
                        // or else nearestStone will not be updated until the next sensory cycle
                        gameObject.SendMessage("Sensor");
                        return Status.SUCCEEDED;
                    }
                )
            );
        } 
    }
    
    public class Pray : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new ACTION_Arrive("altar"),
                new ACTION_RunForever()
            );
        }  
    }   
    
    
}