using System;
using UnityEngine;

public class Detector : MonoBehaviour
{
    [Header("Настройки конуса")]
    [Tooltip("Дальность конуса (длина)")]
    [SerializeField] private float detectionRange = 10f;
    [Tooltip("Угол раствора конуса в градусах (полный угол, не половина)")]
    [Range(1f, 179f)]
    [SerializeField] private float coneAngle = 60f;
    [Tooltip("Слой, на котором искать объекты")]
    [SerializeField] private LayerMask detectionMask = ~0;
    [Tooltip("Как часто проверять область (секунд)")]
    [SerializeField] private float checkInterval = 0.1f;

    [Header("Отладка")]
    [SerializeField] private bool drawGizmos = true;

    public event Action<Mover> OnMoverDetected;

    private float checkTimer;

    private void Update()
    {
        checkTimer -= Time.deltaTime;
        if (checkTimer > 0f) return;
        checkTimer = checkInterval;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRange, detectionMask, QueryTriggerInteraction.Ignore);
        float halfAngleCos = Mathf.Cos(coneAngle * 0.5f * Mathf.Deg2Rad);

        foreach (Collider hit in hits)
        {
            Vector3 toTarget = hit.bounds.center - transform.position;
            if (Vector3.Dot(transform.forward, toTarget.normalized) < halfAngleCos) continue;
            if (toTarget.magnitude > detectionRange) continue;

            Mover mover = hit.GetComponentInParent<Mover>();
            if (mover != null) OnMoverDetected?.Invoke(mover);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Gizmos.color = new Color(1f, 0.8f, 0f, 1f);

        Vector3 origin = transform.position;
        Vector3 forward = transform.forward;
        Vector3 up = transform.up;
        Vector3 right = transform.right;

        float radiusAtEnd = Mathf.Tan(coneAngle * 0.5f * Mathf.Deg2Rad) * detectionRange;
        Vector3 endCenter = origin + forward * detectionRange;

        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f * Mathf.Deg2Rad;
            Vector3 offset = (right * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * radiusAtEnd;
            Gizmos.DrawLine(origin, endCenter + offset);
        }

        int segments = 12;
        Vector3 prev = Vector3.zero;
        for (int i = 0; i <= segments; i++)
        {
            float angle = (i % segments) * (360f / segments) * Mathf.Deg2Rad;
            Vector3 point = endCenter + (right * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * radiusAtEnd;
            if (i > 0) Gizmos.DrawLine(prev, point);
            prev = point;
        }
    }
}