using UnityEngine;

public class TimeCounter : MonoBehaviour
{
    [SerializeField] private float duration = 60f;

    private Mover targetMover;
    private float timer;

    private void Start()
    {
        timer = duration;
        targetMover = GetComponent<Mover>();

        if (targetMover == null)
        {
            Debug.LogWarning($"[Timer] На объекте '{name}' нет компонента Mover. Таймер отключён.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            targetMover.enabled = false;
            enabled = false;
        }
    }
}