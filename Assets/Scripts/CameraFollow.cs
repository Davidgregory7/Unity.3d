using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public ShipPawn targetPawn;

    [Header("Offset magnitude controls")]
    public float offsetMagnitude = 6f;
    public float offsetMin = 2f;
    public float offsetMax = 15f;
    public float offsetChangeAmount = 0.5f;
    public KeyCode decreaseOffsetKey = KeyCode.O;
    public KeyCode increaseOffsetKey = KeyCode.L;

    [Header("Smoothing")]
    public float followSmoothTime = 0.15f;
    private Vector3 velocity = Vector3.zero;

    private void Update()
    {
        if (targetPawn == null) return;

        // allow player to change magnitude
        if (Input.GetKeyDown(decreaseOffsetKey)) offsetMagnitude = Mathf.Max(offsetMin, offsetMagnitude - offsetChangeAmount);
        if (Input.GetKeyDown(increaseOffsetKey)) offsetMagnitude = Mathf.Min(offsetMax, offsetMagnitude + offsetChangeAmount);
    }

    private void LateUpdate()
    {
        if (targetPawn == null) return;

        // designer-exposed direction is in Pawn local space; we convert to world dir
        Vector3 dirWorld = targetPawn.CameraOffsetDirectionWorld().normalized;
        Vector3 desiredPos = targetPawn.transform.position + dirWorld * offsetMagnitude;
        // smooth follow
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, followSmoothTime);

        // look at point in front of the ship
        Vector3 lookTarget = targetPawn.CameraLookTargetWorldPosition();
        transform.LookAt(lookTarget);
    }
}
