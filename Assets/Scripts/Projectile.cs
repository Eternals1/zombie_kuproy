using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Damage Settings")]
    public int baseDamage = 25;
    public int damage = 25;
    public float critChance = 0f;
    public float critMultiplier = 1.5f;

    [Header("Projectile Settings")]
    public float lifeTime = 3f;
    public int pierceCount = 0;
    public float knockbackForce = 0f;

    [Header("Bounce Settings")]
    public int bounceCount = 0;
    public float bounceEnergyKeep = 1f;

    private int pierceUsed = 0;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation; // ✅ stop spin
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // ✅ kalau enemy collider itu Trigger, OnCollision tidak kepanggil.
    // Jadi kita support Trigger juga.
    private void OnTriggerEnter(Collider other)
    {
        HandleHit(other, null);
    }

    private void OnCollisionEnter(Collision col)
    {
        HandleHit(col.collider, col);
    }

    void HandleHit(Collider hitCol, Collision col)
    {
        // =================== HIT ENEMY ===================
        EnemyController enemy = hitCol.GetComponentInParent<EnemyController>();
        if (enemy != null)
        {
            int finalDamage = damage;
            if (Random.value < critChance)
                finalDamage = Mathf.RoundToInt(finalDamage * critMultiplier);

            enemy.TakeDamage(finalDamage);

            if (knockbackForce > 0f)
                enemy.ApplyKnockback(transform.position, knockbackForce);

            // piercing
            if (pierceCount > 0)
            {
                pierceUsed++;
                if (pierceUsed <= pierceCount) return;
            }

            Destroy(gameObject);
            return;
        }

        // =================== BOUNCE ===================
        if (bounceCount > 0 && rb != null)
        {
            // Trigger tidak punya normal, jadi bounce hanya dari collision
            if (col != null && col.contactCount > 0)
            {
                Vector3 n = col.contacts[0].normal;
                Vector3 v = rb.velocity;

                Vector3 reflected = Vector3.Reflect(v, n) * bounceEnergyKeep;
                reflected.y = 0f; // top-down

                rb.velocity = reflected;

                if (reflected.sqrMagnitude > 0.0001f)
                    transform.forward = reflected.normalized;

                bounceCount--;
                return;
            }
        }

        // selain enemy (dan tidak bounce) → mati
        Destroy(gameObject);
    }
}
