using BTs;
using UnityEngine;

public class HealerActions
{
    
    public class HealSoldier:BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                // go to the most injuried soldier
                new ACTION_Arrive("mostInjuredSoldier"),
                // heal the soldier and pay the mana price
                new LambdaAction(() =>
                {
                    float toAdd = blackboard.Get<float>("healthIncrementPerHeal");
                    GameObject soldier = blackboard.Get<GameObject>("mostInjuredSoldier");
                    soldier.SendMessage("OnHeal", toAdd);
                    gameObject.SendMessage("OnHeal");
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
                // just go to the nearest stone
                new ACTION_Arrive("nearestStone"),
                // destroy and accumulate
                new LambdaAction(() =>
                    {
                        GameObject stone = blackboard.Get<GameObject>("nearestStone");
                        GameObject.Destroy(stone);
                        gameObject.SendMessage("OnCollectStone");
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