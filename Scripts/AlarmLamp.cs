using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class AlarmLamp : MonoBehaviour
{
    [Header("Настройки света")]
    [Tooltip("Сколько секунд свет горит после срабатывания")]
    [SerializeField] private float lightDuration = 5f;

    [Header("Ссылки")]
    [Tooltip("Детектор, на чьё событие подписываемся. Если пусто — попробуем найти на этом же объекте.")]
    [SerializeField] private Detector detector;

    private Light targetLight;
    private Coroutine activeRoutine;
    private bool isSubscribed;

    private void Awake()
    {
        targetLight = GetComponent<Light>();
        targetLight.enabled = false;

        if (detector == null) detector = GetComponent<Detector>();
        if (detector == null)
        {
            Debug.LogError($"[AlarmLamp] На объекте '{name}' нет Detector, и он не назначен в инспекторе.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (detector == null || isSubscribed) return;
        detector.OnMoverDetected += HandleMoverDetected;
        isSubscribed = true;
    }

    private void OnDisable()
    {
        if (detector != null && isSubscribed)
        {
            detector.OnMoverDetected -= HandleMoverDetected;
            isSubscribed = false;
        }
        if (activeRoutine != null) { StopCoroutine(activeRoutine); activeRoutine = null; }
        if (targetLight != null) targetLight.enabled = false;
    }

    private void HandleMoverDetected(Mover mover)
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(LightRoutine());
    }

    private IEnumerator LightRoutine()
    {
        targetLight.enabled = true;
        yield return new WaitForSeconds(lightDuration);
        targetLight.enabled = false;
        activeRoutine = null;
    }
}