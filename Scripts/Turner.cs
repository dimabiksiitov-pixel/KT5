using UnityEngine;

public class Turner : MonoBehaviour
{
    [Header("Настройки поворота")]
    [Tooltip("Угол поворота в одну сторону (в градусах)")]
    [SerializeField] private float sweepAngle = 90f;
    [Tooltip("Скорость поворота в градусах в секунду")]
    [SerializeField] private float turnSpeed = 45f;
    [Tooltip("Пауза на крайних точках в секундах")]
    [SerializeField] private float pauseAtEnds = 1f;

    [Header("Отладка")]
    [SerializeField] private bool drawGizmos = true;

    private Quaternion centerRotation, negativeRotation, positiveRotation, targetRotation;
    private float pauseTimer;

    private void Start()
    {
        centerRotation = transform.rotation;
        negativeRotation = centerRotation * Quaternion.Euler(0f, 0f, -sweepAngle);
        positiveRotation = centerRotation * Quaternion.Euler(0f, 0f, sweepAngle);
        targetRotation = positiveRotation;
    }

    private void Update()
    {
        if (pauseTimer > 0f) { pauseTimer -= Time.deltaTime; return; }

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            targetRotation = targetRotation == positiveRotation ? negativeRotation : positiveRotation;
            pauseTimer = pauseAtEnds;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Quaternion center = Application.isPlaying ? centerRotation : transform.rotation;
        Quaternion negative = center * Quaternion.Euler(0f, 0f, -sweepAngle);
        Quaternion positive = center * Quaternion.Euler(0f, 0f, sweepAngle);

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, center * Vector3.forward * 3f);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, negative * Vector3.forward * 3f);
        Gizmos.DrawRay(transform.position, positive * Vector3.forward * 3f);
    }
}