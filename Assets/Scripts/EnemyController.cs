using UnityEngine;
using System.Collections;

public enum ZombieTier
{
    Normal,
    Strong,
    Elite
}

public class EnemyController : MonoBehaviour
{
    [Header("Tier")]
    public ZombieTier tier = ZombieTier.Normal;

    [Header("Stats")]
    public float moveSpeed = 3f;
    public int maxHealth = 50;
    public int currentHealth;
    public int damageToPlayer = 10;
    public float damageInterval = 0.5f;

    [Header("Hit Effect")]
    public Material hitMaterial;
    public float hitDuration = 0.1f;
    public GameObject expOrbPrefab;

    [Header("Combat")]
    public float attackRange = 1.6f;

    [Header("Knockback")]
    public float knockbackDamp = 12f;      // makin besar makin cepat berhenti
    public float maxKnockbackSpeed = 10f;  // biar tidak “meluncur” kelewat kenceng

    private Renderer[] rends;
    private Material[][] originalMats;
    private Transform player;
    private PlayerStats playerStats;
    private Animator anim;

    private Vector3 moveDir;
    private float lastDamageTime = -999f;
    private bool isDead = false;

    // knockback state
    private Vector3 knockbackVel = Vector3.zero;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerStats = playerObj.GetComponent<PlayerStats>();
        }

        anim = GetComponentInChildren<Animator>();

        SetupMaterials();
        ApplyTierLevelScaling();

        currentHealth = maxHealth;

        if (anim != null)
        {
            anim.SetTrigger("Spawn");
            StartCoroutine(DelayEnableChase());
        }
    }

    IEnumerator DelayEnableChase()
    {
        yield return new WaitForSeconds(1.2f);
        if (anim != null && !isDead)
            anim.SetBool("isChasing", true);
    }

    void SetupMaterials()
    {
        rends = GetComponentsInChildren<Renderer>();
        originalMats = new Material[rends.Length][];
        for (int i = 0; i < rends.Length; i++)
            originalMats[i] = rends[i].materials;
    }

    void ApplyTierLevelScaling()
    {
        float tierMult =
            (tier == ZombieTier.Normal) ? 1f :
            (tier == ZombieTier.Strong) ? 1.5f : 2f;

        float levelMult = 1f;
        if (playerStats != null)
            levelMult = 1f + (playerStats.level - 1) * 0.05f;

        float final = tierMult * levelMult;

        maxHealth = Mathf.RoundToInt(maxHealth * final);
        damageToPlayer = Mathf.RoundToInt(damageToPlayer * final);
        moveSpeed = moveSpeed * Mathf.Lerp(1f, 1.4f, tierMult - 1f);
    }

    void Update()
    {
        if (isDead) return;

        if (GameManager.Instance == null ||
            GameManager.Instance.currentState != GameState.Playing ||
            player == null)
            return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (anim != null)
            anim.SetBool("isChasing", dist > attackRange);

        // arah ke player
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        dir.Normalize();
        moveDir = dir;

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);

        // ====== GERAK: gabungkan chase + knockback ======
        Vector3 chaseMove = Vector3.zero;
        if (dist > attackRange)
            chaseMove = moveDir * moveSpeed;

        // redam knockback agar tidak slide tanpa henti
        knockbackVel = Vector3.Lerp(knockbackVel, Vector3.zero, knockbackDamp * Time.deltaTime);

        Vector3 finalMove = chaseMove + knockbackVel;
        transform.position += finalMove * Time.deltaTime;
    }

    // Dipanggil projectile saat hit
    public void ApplyKnockback(Vector3 fromPosition, float force)
    {
        if (isDead) return;

        Vector3 dir = (transform.position - fromPosition);
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        dir.Normalize();
        knockbackVel += dir * force;

        // clamp biar ga “meluncur” kebangetan
        if (knockbackVel.magnitude > maxKnockbackSpeed)
            knockbackVel = knockbackVel.normalized * maxKnockbackSpeed;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (anim != null)
            anim.SetTrigger("Hit");

        StartCoroutine(FlashHit());

        if (currentHealth <= 0)
            Die();
    }

    IEnumerator FlashHit()
    {
        if (hitMaterial == null || rends == null || rends.Length == 0) yield break;

        for (int i = 0; i < rends.Length; i++)
        {
            Material[] temp = new Material[rends[i].materials.Length];
            for (int j = 0; j < temp.Length; j++)
                temp[j] = hitMaterial;
            rends[i].materials = temp;
        }

        yield return new WaitForSeconds(hitDuration);

        for (int i = 0; i < rends.Length; i++)
            rends[i].materials = originalMats[i];
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        knockbackVel = Vector3.zero;

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(1);

        if (anim != null)
            anim.SetBool("isDead", true);

        if (expOrbPrefab != null)
            Instantiate(expOrbPrefab, transform.position + Vector3.up, Quaternion.identity);

        Destroy(gameObject, 2f);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (isDead) return;

        if (GameManager.Instance == null ||
            GameManager.Instance.currentState != GameState.Playing)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastDamageTime >= damageInterval)
            {
                var pc = collision.gameObject.GetComponent<PlayerController>();
                if (pc != null)
                    pc.TakeDamage(damageToPlayer, transform.position);

                lastDamageTime = Time.time;

                if (anim != null)
                    anim.SetTrigger("Attack");
            }
        }
    }
}
