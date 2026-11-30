using UnityEngine;

public class CrystalPickup : MonoBehaviour
{
    [SerializeField] private float pickupRadius = 3f;
    [SerializeField] private LayerMask crystalMask = ~0;
    [SerializeField] private int normalCrystalValue = 1;
    [SerializeField] private int goldCrystalValue = 2;
    [SerializeField] private bool drawGizmos = true;

    private int totalCrystals;

    private void Update()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position, pickupRadius, crystalMask, QueryTriggerInteraction.Collide);

        foreach (Collider hit in hits)
        {
            if (hit == null) continue;

            GoldSelfdestruct gold = hit.GetComponentInParent<GoldSelfdestruct>();
            if (gold != null)
            {
                Collect(gold.gameObject, goldCrystalValue, "золотой");
                continue;
            }

            Selfdestruct normal = hit.GetComponentInParent<Selfdestruct>();
            if (normal != null)
                Collect(normal.gameObject, normalCrystalValue, "обычный");
        }
    }

    private void Collect(GameObject crystalObject, int value, string typeName)
    {
        if (crystalObject == null) return;

        Destroy(crystalObject);
        totalCrystals += value;
        Debug.Log($"Получен {typeName} кристалл! +{value} (всего: {totalCrystals})");
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Gizmos.color = new Color(0f, 1f, 1f, 0.25f);
        Gizmos.DrawSphere(transform.position, pickupRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
}