using UnityEngine;

public class PositionSwapper : MonoBehaviour
{
    [SerializeField] private Transform objectA;
    [SerializeField] private Transform objectB;
    [SerializeField] private float interval = 2f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer -= interval;
            SwapPositions();
        }
    }

    private void SwapPositions()
    {
        Vector3 temp = objectA.position;
        objectA.position = objectB.position;
        objectB.position = temp;
    }
}