using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private float interval = 2f;
    [SerializeField] private float startDelay = 0f;
    [SerializeField] private Vector3 zoneSize = new Vector3(10f, 3f, 10f);
    [SerializeField] private Vector3 zoneOffset = Vector3.zero;
    [SerializeField] private int maxCopies = 0;
    [SerializeField] private Transform parent;

    private float timer;
    private int currentCopies;

    private void Start() => timer = startDelay;

    private void Update()
    {
        if (prefabs == null || prefabs.Length == 0) return;
        if ((timer -= Time.deltaTime) > 0f) return;

        timer = interval;
        Spawn();
    }

    public void Spawn()
    {
        if (prefabs == null || prefabs.Length == 0) return;

        if (maxCopies > 0 && parent != null && parent.childCount >= maxCopies)
        {
            Destroy(parent.GetChild(0).gameObject);
            currentCopies = Mathf.Max(0, currentCopies - 1);
        }

        GameObject prefab = GetRandomPrefab();
        if (prefab == null) return;

        Vector3 half = zoneSize * 0.5f;
        Vector3 local = zoneOffset + new Vector3(
            Random.Range(-half.x, half.x),
            Random.Range(-half.y, half.y),
            Random.Range(-half.z, half.z)
        );

        Instantiate(prefab, transform.TransformPoint(local), transform.rotation, parent);
        currentCopies++;
    }

    private GameObject GetRandomPrefab()
    {
        int validCount = 0;
        for (int i = 0; i < prefabs.Length; i++)
            if (prefabs[i] != null) validCount++;

        if (validCount == 0) return null;

        int pick = Random.Range(0, validCount);
        for (int i = 0; i < prefabs.Length; i++)
        {
            if (prefabs[i] == null) continue;
            if (pick == 0) return prefabs[i];
            pick--;
        }
        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(zoneOffset), transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, zoneSize);
        Gizmos.matrix = Matrix4x4.identity;
    }
}