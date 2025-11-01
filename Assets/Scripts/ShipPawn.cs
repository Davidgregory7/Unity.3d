using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShipPawn : MonoBehaviour
{
    [Header("Physics")]
    public float thrustForce = 20f;
    public float reverseForce = 10f;
    public float yawTorque = 3f;
    public float pitchTorque = 3f;
    public float rollTorque = 5f;
    public Vector3 gravity = Vector3.down * 9.81f;
    public bool applyCustomGravity = true;

    [Header("Rigidbody Settings")]
    public float linearDrag = 0.5f;
    public float angularDrag = 1f;

    [Header("Camera Settings (designer exposed)")]
    [Tooltip("Unit direction from ship origin the camera will sit along (local space)")]
    public Vector3 cameraDirection = new Vector3(0, 2, -6); // default behind and above
    [Tooltip("How far forward should camera look ahead from ship origin")]
    public float cameraLookAheadDistance = 8f;

    [Header("Shooting")]
    public Transform projectileSpawn;
    public GameObject projectilePrefab;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // we handle gravity manually to control direction and strength
        rb.linearDamping = linearDrag;
        rb.angularDamping = angularDrag;
    }

    void FixedUpdate()
    {
        if (applyCustomGravity)
            rb.AddForce(gravity * rb.mass, ForceMode.Force);
    }

    // Movement API called by Controller
    public void AddThrust(float amount)
    {
        // amount: positive forward, negative backward
        if (amount > 0)
            rb.AddForce(transform.forward * amount * thrustForce, ForceMode.Force);
        else if (amount < 0)
            rb.AddForce(transform.forward * amount * reverseForce, ForceMode.Force);
    }

    public void AddYaw(float amount) => rb.AddRelativeTorque(Vector3.up * amount * yawTorque, ForceMode.Force);

    public void AddPitch(float amount) => rb.AddRelativeTorque(Vector3.right * amount * pitchTorque, ForceMode.Force);

    public void AddRoll(float amount) => rb.AddRelativeTorque(Vector3.forward * -amount * rollTorque, ForceMode.Force);

    public void Shoot()
    {
        if (projectilePrefab == null || projectileSpawn == null) return;
        var go = Instantiate(projectilePrefab, projectileSpawn.position, projectileSpawn.rotation);
        // Projectile handles its own movement
    }

    // helper for camera: world position of look-ahead
    public Vector3 CameraLookTargetWorldPosition()
    {
        return transform.position + transform.forward * cameraLookAheadDistance;
    }

    // helper for camera: direction vector in world space
    public Vector3 CameraOffsetDirectionWorld()
    {
        // cameraDirection is local direction; convert to world offset direction (normalized)
        return transform.TransformDirection(cameraDirection.normalized);
    }
}
