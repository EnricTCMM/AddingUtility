using UnityEngine;

public class ClickSpawner : MonoBehaviour
{
    public enum MouseButton
    {
        Left = 0,
        Right = 1,
        Center = 2
    }

    [Header("Spawn Settings")]

    [Tooltip("Prefab to instantiate when the user clicks.")]
    [SerializeField] private GameObject prefab;

    [Tooltip("Camera used to convert mouse screen coordinates to world coordinates. If not assigned, Camera.main will be used.")]
    [SerializeField] private Camera targetCamera;

    [Tooltip("Z coordinate in world space where new objects will be spawned.")]
    [SerializeField] private float spawnZ = 0f;

    [Tooltip("Mouse button used to spawn objects: Left or Right.")]
    [SerializeField] private MouseButton mouseButton = MouseButton.Left;

    [Tooltip("If enabled, spawned objects will have a random rotation around the Z axis.")]
    [SerializeField] private bool randomZRotation = false;

    [Tooltip("Optional parent GameObject for all spawned objects. If null, objects will have no parent.")]
    [SerializeField] private GameObject commonParent;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown((int)mouseButton))
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        if (prefab == null || targetCamera == null)
            return;

        // Get the mouse position in screen coordinates.
        Vector3 mousePosition = Input.mousePosition;

        // ScreenToWorldPoint requires a Z value representing the distance
        // from the camera to the plane where the object will be spawned.
        // For example, if the camera is at Z = -10 and spawnZ = 0,
        // the required distance is 10 units.
        //
        // For orthographic cameras, this calculation can be omitted because
        // the distance does not affect the resulting X and Y coordinates.
        // In that case, we can simply set the desired Z coordinate afterward.
        // For perspective cameras, however, the distance is essential.
        //
        // This calculation assumes the camera is aligned with the Z axis.
        float distance = spawnZ - targetCamera.transform.position.z;
        mousePosition.z = distance;

        // Convert screen coordinates to world coordinates.
        Vector3 worldPosition =
            targetCamera.ScreenToWorldPoint(mousePosition);

        // Ensure the object is placed at the specified Z coordinate.
        worldPosition.z = spawnZ;

        // Calculate the spawn rotation.
        // If random rotation is disabled, use the prefab's original rotation.
        Quaternion rotation = prefab.transform.rotation;

        if (randomZRotation)
        {
            float randomAngle = Random.Range(0f, 360f);
            rotation *= Quaternion.Euler(0f, 0f, randomAngle);
        }

        // Instantiate the prefab at the specified world position.
        // If a common parent is assigned, all instances become its children.
        Transform parent = commonParent != null
            ? commonParent.transform
            : null;

        Instantiate(prefab, worldPosition, rotation, parent);
    }
}