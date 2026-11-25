using UnityEngine;

// TEST NAVIGATION ONLY: not the original game's player controls/animation/UI.
// Desktop: WASD + mouse. Phone: left-half drag moves, right-half drag looks.
[RequireComponent(typeof(CharacterController))]
public sealed class ParkSimpleWalkController : MonoBehaviour
{
    public Camera viewCamera;
    public float walkSpeed = 2.25f;
    public float mouseSensitivity = 1.6f;
    public float touchSensitivity = 0.18f;
    private CharacterController motor;
    private float pitch;
    private float verticalVelocity;
    private int movementTouch = -1;
    private Vector2 movementTouchStart;

    void Awake() { motor = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        float yawDelta = 0f, pitchDelta = 0f;
        if (Input.GetMouseButton(1))
        {
            yawDelta += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitchDelta -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        }
        foreach (Touch t in Input.touches)
        {
            if (t.phase == TouchPhase.Began && t.position.x < Screen.width * 0.48f && movementTouch < 0)
            {
                movementTouch = t.fingerId;
                movementTouchStart = t.position;
            }
            if (t.fingerId == movementTouch)
            {
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    movementTouch = -1;
                else
                {
                    Vector2 delta = (t.position - movementTouchStart) / Mathf.Max(100f, Screen.height * 0.17f);
                    movement = Vector2.ClampMagnitude(delta, 1f);
                }
            }
            else if (t.position.x >= Screen.width * 0.48f && t.phase == TouchPhase.Moved)
            {
                yawDelta += t.deltaPosition.x * touchSensitivity;
                pitchDelta -= t.deltaPosition.y * touchSensitivity;
            }
        }
        transform.Rotate(Vector3.up, yawDelta, Space.Self);
        pitch = Mathf.Clamp(pitch + pitchDelta, -80f, 80f);
        if (viewCamera != null) viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        Vector3 velocity = transform.TransformDirection(new Vector3(movement.x, 0, movement.y).normalized) * walkSpeed;
        verticalVelocity = motor.isGrounded ? -1.0f : Mathf.Max(-25f, verticalVelocity - 9.81f * Time.deltaTime);
        velocity.y = verticalVelocity;
        motor.Move(velocity * Time.deltaTime);
    }
}
