using UnityEngine;
using UnityEngine.InputSystem;

public class Mover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 120f;

    private Rigidbody rigidbodyComponent;
    private Vector2 moveInput;

    private void Awake()
    {
        rigidbodyComponent = GetComponent<Rigidbody>();
        rigidbodyComponent.freezeRotation = true;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        moveInput = new Vector2(
            (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
            (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0)
        );
    }

    private void FixedUpdate()
    {
        rigidbodyComponent.MoveRotation(
            rigidbodyComponent.rotation * Quaternion.Euler(0f, moveInput.x * turnSpeed * Time.fixedDeltaTime, 0f)
        );

        Vector3 forwardDirection = transform.forward;
        forwardDirection.y = 0f;
        forwardDirection.Normalize();

        Vector3 currentVelocity = rigidbodyComponent.linearVelocity;
        rigidbodyComponent.linearVelocity = new Vector3(
            forwardDirection.x * moveInput.y * moveSpeed,
            currentVelocity.y,
            forwardDirection.z * moveInput.y * moveSpeed
        );
    }
}