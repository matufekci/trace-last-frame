using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace TraceLastFrame
{
    /// <summary>Minimal cross-platform walking prototype: keyboard/mouse on desktop, touch drag and virtual movement on mobile.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class TracePlayerController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0.1f)] private float walkSpeed = 2.2f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 4.2f;
        [SerializeField, Min(0.01f)] private float lookSensitivity = 0.12f;
        private CharacterController body;
        private float pitch;
        private float verticalSpeed;
        private Vector2 movement;
        private Vector2 look;
        private bool sprint;
        private bool touchMoved;
        private int moveFinger = -1;
        private Vector2 moveOrigin;

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            if (!cameraPivot && Camera.main) cameraPivot = Camera.main.transform;
        }

        private void Update()
        {
            ReadInput();
            var dt = Time.deltaTime;
            transform.Rotate(0, look.x * lookSensitivity, 0, Space.Self);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -78f, 78f);
            if (body.isGrounded && verticalSpeed < 0) verticalSpeed = -1.2f;
            verticalSpeed += Physics.gravity.y * dt;
            var planar = Vector3.ClampMagnitude(new Vector3(movement.x, 0, movement.y), 1f);
            var velocity = transform.TransformDirection(planar) * (sprint ? sprintSpeed : walkSpeed);
            velocity.y = verticalSpeed;
            body.Move(velocity * dt);
            if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(pitch, 0, -movement.x * 1.2f);
        }

        private void ReadInput()
        {
            movement = Vector2.zero; look = Vector2.zero; sprint = false;
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                movement = new Vector2((keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0), (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
                sprint = keyboard.leftShiftKey.isPressed;
            }
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) look = mouse.delta.ReadValue();
            var touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                foreach (var touch in touchscreen.touches)
                {
                    var id = touch.touchId.ReadValue();
                    if (touch.press.wasPressedThisFrame)
                    {
                        if (touch.position.ReadValue().x < Screen.width * 0.46f && moveFinger < 0)
                        { moveFinger = id; moveOrigin = touch.position.ReadValue(); }
                    }
                    if (id == moveFinger && touch.press.isPressed)
                    {
                        movement = Vector2.ClampMagnitude((touch.position.ReadValue() - moveOrigin) / Mathf.Max(1f, Screen.height * 0.12f), 1f);
                        touchMoved = true;
                    }
                    else if (touch.press.isPressed && touch.position.ReadValue().x >= Screen.width * 0.46f)
                        look += touch.delta.ReadValue();
                    if (id == moveFinger && touch.press.wasReleasedThisFrame) { moveFinger = -1; movement = Vector2.zero; touchMoved = false; }
                }
            }
#endif
        }
    }
}
