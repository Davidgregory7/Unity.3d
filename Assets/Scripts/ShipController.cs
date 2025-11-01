using UnityEngine;

[RequireComponent(typeof(ShipPawn))]
public class ShipController : MonoBehaviour
{
    private ShipPawn pawn;

    [Header("Input")]
    [Tooltip("Thrust: W forward, S backward")]
    public KeyCode forwardKey = KeyCode.W;
    public KeyCode backwardKey = KeyCode.S;
    [Tooltip("Yaw: A and D")]
    public KeyCode yawLeft = KeyCode.A;
    public KeyCode yawRight = KeyCode.D;
    [Tooltip("Roll: Q (left) and E (right)")]
    public KeyCode rollLeft = KeyCode.Q;
    public KeyCode rollRight = KeyCode.E;
    [Tooltip("Pitch: Z (up) and X (down)")]
    public KeyCode pitchUp = KeyCode.Z;
    public KeyCode pitchDown = KeyCode.X;

    [Header("Shooting")]
    public KeyCode shootKey = KeyCode.Space;
    public float shootCooldown = 0.2f;
    private float lastShotTime = -10f;

    private void Awake()
    {
        pawn = GetComponent<ShipPawn>();
    }

    private void Update()
    {
        HandleShooting();
    }

    private void FixedUpdate()
    {
        HandleMovementInput();
    }

    private void HandleMovementInput()
    {
        float thrust = 0f;
        if (Input.GetKey(forwardKey)) thrust += 1f;
        if (Input.GetKey(backwardKey)) thrust -= 1f;
        pawn.AddThrust(thrust);

        float yaw = 0f;
        if (Input.GetKey(yawLeft)) yaw -= 1f;
        if (Input.GetKey(yawRight)) yaw += 1f;
        pawn.AddYaw(yaw);

        float roll = 0f;
        if (Input.GetKey(rollLeft)) roll -= 1f;
        if (Input.GetKey(rollRight)) roll += 1f;
        pawn.AddRoll(roll);

        float pitch = 0f;
        if (Input.GetKey(pitchUp)) pitch += 1f;
        if (Input.GetKey(pitchDown)) pitch -= 1f;
        pawn.AddPitch(pitch);
    }

    private void HandleShooting()
    {
        if (Input.GetKey(shootKey))
        {
            if (Time.time - lastShotTime >= shootCooldown)
            {
                pawn.Shoot();
                lastShotTime = Time.time;
            }
        }
    }
}
