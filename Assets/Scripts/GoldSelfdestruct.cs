using UnityEngine;

public class GoldSelfdestruct : MonoBehaviour
{
    [SerializeField] private float lifetime = 10f;

    public int Value { get; internal set; }

    private void Start() => Destroy(gameObject, lifetime);
}