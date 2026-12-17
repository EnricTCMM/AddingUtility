using UnityEngine;
using BTs;

public class ACTION_FindInstanceWithinRadius : Action
{

    public string keyRadius;
    public string keyTag;
    public string keyoutInstanceFound;
    public string keyNewTag;

    public ACTION_FindInstanceWithinRadius() { }

    public ACTION_FindInstanceWithinRadius(string keyRadius, string keyTag, string keyoutInstanceFound)
    {
        this.keyRadius = keyRadius;
        this.keyTag = keyTag;
        this.keyoutInstanceFound = keyoutInstanceFound;
    }

    // this constructor is used to set (change) the tag of the found instance. It's useful for find & reserve
    // "atomic" searches
    public ACTION_FindInstanceWithinRadius(string keyRadius, string keyTag, string keyoutInstanceFound,
        string keyNewTag ) : this(keyRadius, keyTag, keyoutInstanceFound)
    {
        if (keyNewTag == null) 
            this.keyNewTag = "Untagged";
        else 
            this.keyNewTag = keyNewTag;
    }
    
    public override Status OnTick ()
    {
        
        GameObject instance = SensingUtils.FindInstanceWithinRadius(gameObject, 
                                                                    blackboard.Get<string>(keyTag), blackboard.Get<float>(keyRadius));
        if (instance != null)
        {
            blackboard.Put(keyoutInstanceFound, instance);
            if (keyNewTag != null) instance.tag = blackboard.Get<string>(keyNewTag);
            return Status.SUCCEEDED;
        }
        else
            return Status.FAILED;
    }
}
