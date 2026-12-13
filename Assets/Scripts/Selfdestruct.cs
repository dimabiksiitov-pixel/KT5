using UnityEngine;

public class Selfdestruct : MonoBehaviour
{
    [SerializeField] private float lifetime = 10f;

    public int Value { get; internal set; }

    private void Start() => Destroy(gameObject, lifetime);
}
