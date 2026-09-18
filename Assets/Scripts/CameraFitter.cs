using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraArenaFitter : MonoBehaviour
{
    [Header("Arena Bounds")]
    [SerializeField] private SpriteRenderer arenaFloor; // Drag your green floor sprite here
    [SerializeField] private float padding = 1f; // Extra space around the edges for walls/UI

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        FitCameraToArena();
    }

    public void FitCameraToArena()
    {
        if (arenaFloor == null) return;

        Bounds bounds = arenaFloor.bounds;

        // Calculate half-dimensions of the arena with padding
        float verticalSize = (bounds.size.y / 2f) + padding;
        float horizontalSize = ((bounds.size.x / 2f) + padding) / cam.aspect;

        // Set orthographic size to the larger of the two requirements
        cam.orthographicSize = Mathf.Max(verticalSize, horizontalSize);

        // Center camera precisely over the floor
        Vector3 centerPos = bounds.center;
        centerPos.z = -10f; // Keep standard camera Z depth
        transform.position = centerPos;
    }
}