using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Switch : MonoBehaviour
{
    [Header("Цели для переключения")]
    [Tooltip("Компоненты Turner, которые нужно включать/выключать")]
    [SerializeField] private Turner[] turners;
    [Tooltip("Компоненты Detector, которые нужно включать/выключать")]
    [SerializeField] private Detector[] detectors;

    [Header("Отладка")]
    [Tooltip("Показывать текущее состояние в консоли")]
    [SerializeField] private bool logState = false;

    public event Action<bool> OnSwitched;

    private bool isOn = true;

    private void Start() => ApplyState(isOn);

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            Toggle();
    }

    public void Toggle()
    {
        isOn = !isOn;
        ApplyState(isOn);
        if (logState) Debug.Log($"[Switch] Состояние переключено: {(isOn ? "ВКЛ" : "ВЫКЛ")}", this);
        OnSwitched?.Invoke(isOn);
    }

    public void SetState(bool on)
    {
        if (isOn == on) return;
        isOn = on;
        ApplyState(isOn);
        if (logState) Debug.Log($"[Switch] Состояние установлено: {(isOn ? "ВКЛ" : "ВЫКЛ")}", this);
        OnSwitched?.Invoke(isOn);
    }

    private void ApplyState(bool on)
    {
        if (turners != null)
            for (int i = 0; i < turners.Length; i++)
                if (turners[i] != null) turners[i].enabled = on;

        if (detectors != null)
            for (int i = 0; i < detectors.Length; i++)
                if (detectors[i] != null) detectors[i].enabled = on;
    }
}