using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [Header("Crosshair")]
    public GameObject crosshairPrefab;
    private Transform crosshair;


    [Header("Aim Tuning")]
    public float projectileYawOffset = 0f;   // derajat + ke kanan, - ke kiri


    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform shootPoint;

    [Header("Base Projectile Stats (untuk PowerUp)")]
    public float baseProjectileSpeed = 15f;
    public float baseProjectileLifetime = 3f;
    public float baseFireCooldown = 0.25f;
    public float baseKnockbackForce = 5f;

    [Header("Projectile Current Stats (dipakai di gameplay)")]
    public float projectileSpeed = 15f;
    public float projectileLifetime = 3f;
    public float fireCooldown = 0.25f;
    public float knockbackForce = 5f;
    public float projectileSizeMultiplier = 1f;
    public int additionalProjectiles = 0;
    public float projectileDamageMultiplier = 1f;
    public float critChance = 0f;
    public float critMultiplier = 1.5f;
    public int slowLevel = 0;
    public int explodeLevel = 0;
    public int pierceCount = 0;
    public int bounceLevel = 0;
    public float spreadAngle = 0f;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Knockback Settings")]
    public float knockbackDuration = 0.2f;   // berapa lama efek knockback aktif
    public float knockbackDamp = 8f;         // seberapa cepat knockback menghilang

    private Animator anim;
    private Camera mainCam;
    private Rigidbody rb;
    private Vector3 moveInput;
    private Vector3 moveVelocity;

    // data knockback
    private Vector3 knockbackVelocity;
    private float knockbackTime;

    private float nextShootTime = 0f;   // untuk cooldown tembak

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        mainCam = Camera.main;

        // pastikan mulai full HP
        currentHealth = maxHealth;

        // sinkronkan base dengan nilai awal
        baseProjectileSpeed = projectileSpeed;
        baseProjectileLifetime = projectileLifetime;
        baseFireCooldown = fireCooldown;
        baseKnockbackForce = knockbackForce;

        // current stats mulai dari base
        projectileSpeed = baseProjectileSpeed;
        projectileLifetime = baseProjectileLifetime;
        fireCooldown = baseFireCooldown;
        knockbackForce = baseKnockbackForce;

        // === INSTANSIASI CROSSHAIR ===
        if (crosshairPrefab != null)
        {
            GameObject ch = Instantiate(crosshairPrefab, transform.position, Quaternion.identity);
            crosshair = ch.transform;
        }
    }

    void Update()
    {
        // STOP kalau game belum mulai / sudah game over
        if (GameManager.Instance == null || GameManager.Instance.currentState != GameState.Playing)
            return;

        HandleMovementInput();
        HandleAiming();
        HandleShooting();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 finalVelocity;

        if (knockbackTime > 0f)
        {
            // Selama knockback, abaikan input gerak
            finalVelocity = knockbackVelocity;

            knockbackTime -= Time.fixedDeltaTime;

            // perlahan kurangi knockback supaya tidak ngesot terus
            knockbackVelocity = Vector3.Lerp(
                knockbackVelocity,
                Vector3.zero,
                knockbackDamp * Time.fixedDeltaTime
            );

            if (knockbackTime <= 0f)
            {
                knockbackTime = 0f;
                knockbackVelocity = Vector3.zero;
            }
        }
        else
        {
            // gerak normal pakai input
            finalVelocity = moveVelocity;
        }

        rb.MovePosition(rb.position + finalVelocity * Time.fixedDeltaTime);
    }

    void HandleMovementInput()
    {
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D atau Left/Right
        float moveZ = Input.GetAxisRaw("Vertical");   // W/S atau Up/Down

        moveInput = new Vector3(moveX, 0f, moveZ).normalized;
        moveVelocity = moveInput * moveSpeed;

        if (anim != null)
        {
            anim.SetFloat("MoveX", moveX);
            anim.SetFloat("MoveZ", moveZ);
        }
    }

    void HandleAiming()
    {
        if (mainCam == null) return;

        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float hitDist))
        {
            Vector3 point = ray.GetPoint(hitDist);
            // ----- UPDATE CROSSHAIR -----
            if (crosshair != null)
            {
                // sedikit diangkat supaya tidak nembus ground
                Vector3 chPos = point;
                chPos.y += 0.05f;
                crosshair.position = chPos;

                // selalu menghadap kamera
                crosshair.forward = mainCam.transform.forward;
            }

            Vector3 lookDir = point - transform.position;
            lookDir.y = 0f;

            if (lookDir.sqrMagnitude > 0.001f)
            {
                lookDir.Normalize();
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 0.2f);
            }
        }
    }

    void HandleShooting()
    {
        // tahan klik kiri untuk tembak dengan cooldown
        if (Input.GetMouseButton(0))
        {
            if (Time.time >= nextShootTime)
            {
                ShootProjectiles();
                nextShootTime = Time.time + fireCooldown;
            }
        }
    }

    void ShootProjectiles()
    {
        if (projectilePrefab == null || shootPoint == null) return;

        // peluru utama
        SpawnProjectile(shootPoint.rotation);

        // peluru tambahan (spread kiri-kanan)
        for (int i = 0; i < additionalProjectiles; i++)
        {
            float angle = spreadAngle * (i + 1);
            SpawnProjectile(Quaternion.Euler(0f, -angle, 0f) * shootPoint.rotation);
            SpawnProjectile(Quaternion.Euler(0f, angle, 0f) * shootPoint.rotation);
        }
    }

void SpawnProjectile(Quaternion rotation)
{
    GameObject proj = Instantiate(projectilePrefab, shootPoint.position, rotation);

    proj.transform.localScale *= projectileSizeMultiplier;

    Rigidbody prb = proj.GetComponent<Rigidbody>();
    if (prb != null)
        prb.velocity = shootPoint.forward * projectileSpeed;

    // ✅ INI YANG SERING KELEWAT: inject stats ke Projectile
    Projectile p = proj.GetComponent<Projectile>();
    if (p != null)
    {
        // damage + crit
        p.damage = Mathf.RoundToInt(p.baseDamage * projectileDamageMultiplier);
        p.critChance = critChance;
        p.critMultiplier = critMultiplier;

        // life / pierce
        p.lifeTime = projectileLifetime;
        p.pierceCount = pierceCount;

        // knockback + bounce
        p.knockbackForce = knockbackForce;   // ini yg bikin enemy terdorong
        p.bounceCount = bounceLevel;         // ini yg bikin mantul
    }
}



    // versi lama: tanpa arah knockback
    public void TakeDamage(int amount)
    {
        ApplyDamage(amount, null);
    }

    // versi baru: dengan posisi sumber damage (untuk knockback dari enemy)
    public void TakeDamage(int amount, Vector3 fromPosition)
    {
        ApplyDamage(amount, fromPosition);
    }

    // fungsi pusat untuk handle damage + knockback
    void ApplyDamage(int amount, Vector3? fromPositionNullable)
    {
        currentHealth -= amount;
        GameManager.Instance.UpdateHealthUI();

        // kalau ada info posisi musuh, kasih knockback
        if (fromPositionNullable.HasValue)
        {
            Vector3 fromPosition = fromPositionNullable.Value;

            Vector3 dir = (transform.position - fromPosition);
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.001f)
            {
                dir.Normalize();
                knockbackVelocity = dir * knockbackForce;
                knockbackTime = knockbackDuration;
            }
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        GameManager.Instance.GameOver();
    }
}
