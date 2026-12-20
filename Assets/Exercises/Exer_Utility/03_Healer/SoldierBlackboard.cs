using UnityEngine;

public class SoldierBlackboard : DynamicBlackboard
{
    [Range(0f, 100f)] public float health = 100f;
    
    public void OnHeal (float amount) {
        health += amount;
    }
}
