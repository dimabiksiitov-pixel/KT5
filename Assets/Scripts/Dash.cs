using UnityEngine;
using UnityEngine.InputSystem;

public class Dash : MonoBehaviour
{
    [SerializeField] private float dashDistance = 5f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float cooldown = 2f;
    [SerializeField] private Key dashKey = Key.LeftShift;

    private bool isDashing;
    private float dashTimer;
    private float cooldownTimer;
    private Vector3 dashDirection;
    private Vector3 startPosition;
    private Vector3 targetPosition;

    public bool IsReady => !isDashing && cooldownTimer <= 0f;

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (Keyboard.current[dashKey].wasPressedThisFrame && IsReady)
            StartDash();

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            float progress = 1f - Mathf.Clamp01(dashTimer / dashDuration);
            transform.position = Vector3.Lerp(startPosition, targetPosition, progress);

            if (dashTimer <= 0f)
            {
                isDashing = false;
                transform.position = targetPosition;
                cooldownTimer = cooldown;
            }
        }
    }

    private void StartDash()
    {
        dashDirection = transform.forward;
        dashDirection.y = 0f;
        dashDirection.Normalize();

        startPosition = transform.position;
        targetPosition = startPosition + dashDirection * dashDistance;

        isDashing = true;
        dashTimer = dashDuration;
    }
}