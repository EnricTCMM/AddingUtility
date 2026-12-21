using UnityEngine;
using MotorBehaviours;
using BTs;

public class GoatActions
{
    public class ACTION_Evade : Action
    {
        public string keyTarget;

        public ACTION_Evade(string keyTarget)
        {
            this.keyTarget = keyTarget;
        }

        private MB_Evade evade;
        private MotorManager motorManager;

        public override void OnInitialize()
        {
            evade = GetComponent<MB_Evade>();
            if (evade == null) evade = AddComponent<MB_Evade>();

            motorManager = GetComponent<MotorManager>();
            motorManager.maxSpeed *= 3;
            motorManager.maxForce *= 9;

            evade.target = blackboard.Get<GameObject>(keyTarget);
            evade.enabled = true;
        }

        public override Status OnTick()
        {
            return Status.RUNNING;
        }

        public override void OnAbort()
        {
            evade.enabled = false;
            motorManager.maxSpeed /= 3;
            motorManager.maxForce /= 9;
        }
    }

    public class ACTION_Sleep : Action
    {
        private GameObject parSystemContainer;
        private ParticleSystem parSys;

        public override void OnInitialize()
        {
            parSystemContainer = blackboard.Get<GameObject>("SleepParticleSystem");
            parSys = parSystemContainer.GetComponent<ParticleSystem>();
            parSys.Play();
            var em = parSys.emission;
            em.enabled = true;
            parSystemContainer.SetActive(true);
        }

        public override Status OnTick()
        {
            ((Goat_BLACKBOARD)blackboard).Sleep();
            if (((Goat_BLACKBOARD)blackboard).energy > 99)
            {
                parSys.GetComponent<ParticleSystem>().Stop();
                parSystemContainer.SetActive(false);
                return Status.SUCCEEDED;
            }
            else
                return Status.RUNNING;
        }

        public override void OnAbort()
        {
            parSys.GetComponent<ParticleSystem>().Stop();
            parSystemContainer.SetActive(false);
        }
    }

    public class BT_Eat : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence();
            root.AddChild(new ACTION_Arrive("cabbage"));
            root.AddChild(new ACTION_Deactivate("cabbage"));
            root.AddChild(new LambdaAction(() =>
            {
                ((Goat_BLACKBOARD)blackboard).EatCabbage();
                return Status.SUCCEEDED;
            }));
        }
    }


    public class BT_GoatConstrainedWander : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new DynamicSelector();

            root.AddChild(
                new LambdaCondition(() => { return ((Goat_BLACKBOARD)blackboard).CentreAnxious(); }),
                new Sequence(
                    new LambdaAction(() =>
                    {
                        GetComponent<MB_Wander>().attractionWeight = 0.5f;
                        return Status.SUCCEEDED;
                    }),
                    new ACTION_Wander()
                )
            ); // first child ends here

            root.AddChild(new CONDITION_AlwaysTrue(),
                new Sequence(
                    new LambdaAction(() =>
                    {
                        GetComponent<MB_Wander>().attractionWeight = 0.05f;
                        return Status.SUCCEEDED;
                    }),
                    new ACTION_Wander()
                )
            ); // second child ends here
        }
    }
    
}