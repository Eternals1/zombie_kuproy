using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    public int expValue = 5;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats == null)
            stats = other.GetComponentInParent<PlayerStats>();

        if (stats != null)
        {
            stats.AddExp(expValue);
        }

        Destroy(gameObject);
    }
}
