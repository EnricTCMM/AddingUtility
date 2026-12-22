using UnityEngine;

public class SoldierBlackboard : DynamicBlackboard
{
    [Range(0f, 100f)] public float health = 100f;
    public float damageQuantum = 10f;
    
    public void OnHeal (float amount) {
        health += amount;
    }
    
    public void OnDamage ()
    {
        health = Mathf.Max(0f, health - damageQuantum);
    }
}
