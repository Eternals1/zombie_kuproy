using System;
using System.Collections.Generic;
using UnityEngine;

public enum PowerUpType
{
    ProjectileSpeed,
    ProjectileSize,
    ProjectileCount,
    ProjectileDamage,
    ProjectileLifetime,
    FireRate,
    Knockback,
    CritChance,
    CritDamage,
    SlowOnHit,
    ExplodeOnHit,
    Pierce,
    Bounce,
    ProjectileRange,
    ProjectileSpread
}

[System.Serializable]
public class PowerUpState
{
    public PowerUpType type;
    public int level; // 0..3
}

public class PowerUpSystem : MonoBehaviour
{
    public int maxPowerUpLevel = 3;
    public List<PowerUpState> powerUps = new List<PowerUpState>();

    private PlayerController playerController;
    private PlayerStats playerStats;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerStats = GetComponent<PlayerStats>();

        // inisialisasi semua power up dengan level 0
        foreach (PowerUpType t in Enum.GetValues(typeof(PowerUpType)))
        {
            powerUps.Add(new PowerUpState { type = t, level = 0 });
        }
    }

    void Start()
    {
        if (playerStats != null)
        {
            playerStats.OnLevelUp += HandleLevelUp;
            Debug.Log("[PowerUpSystem] Subscribed ke PlayerStats.OnLevelUp");
        }
        else
        {
            Debug.LogError("[PowerUpSystem] PlayerStats TIDAK ditemukan di Player!");
        }
    }

    void HandleLevelUp(int newLevel)
    {
        Debug.Log("[PowerUpSystem] HandleLevelUp dipanggil. Level = " + newLevel);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowPowerUpChoices();
        }
        else
        {
            Debug.LogError("[PowerUpSystem] GameManager.Instance NULL, tidak bisa show power up panel.");
        }
    }

    // --------------------- LOGIC POWER UP ---------------------- //

    public List<PowerUpState> GetAvailablePowerUps()
    {
        List<PowerUpState> list = new List<PowerUpState>();
        foreach (var pu in powerUps)
        {
            if (pu.level < maxPowerUpLevel)
                list.Add(pu);
        }
        return list;
    }

    public void ApplyPowerUp(PowerUpType type)
    {
        var pu = powerUps.Find(p => p.type == type);
        if (pu == null || pu.level >= maxPowerUpLevel) return;

        pu.level++;
        Debug.Log("[PowerUpSystem] ApplyPowerUp: " + type + " → level " + pu.level);

        ApplyToPlayer(pu);
    }

    void ApplyToPlayer(PowerUpState pu)
    {
        if (playerController == null) return;

        switch (pu.type)
        {
            case PowerUpType.ProjectileSpeed:
                playerController.projectileSpeed = playerController.baseProjectileSpeed * (1f + 0.2f * pu.level);
                break;

            case PowerUpType.ProjectileSize:
                playerController.projectileSizeMultiplier = 1f + 0.25f * pu.level;
                break;

            case PowerUpType.ProjectileCount:
                playerController.additionalProjectiles = pu.level; // +1 per level
                break;

            case PowerUpType.ProjectileDamage:
                playerController.projectileDamageMultiplier = 1f + 0.3f * pu.level;
                break;

            case PowerUpType.ProjectileLifetime:
            case PowerUpType.ProjectileRange:
                playerController.projectileLifetime = playerController.baseProjectileLifetime * (1f + 0.3f * pu.level);
                break;

            case PowerUpType.FireRate:
                playerController.fireCooldown = playerController.baseFireCooldown * (1f - 0.15f * pu.level);
                break;

            case PowerUpType.Knockback:
                playerController.knockbackForce = playerController.baseKnockbackForce * (1f + 0.4f * pu.level);
                break;

            case PowerUpType.CritChance:
                playerController.critChance = 0.05f * pu.level; // 5% per level
                break;

            case PowerUpType.CritDamage:
                playerController.critMultiplier = 1.5f + 0.5f * pu.level;
                break;

            case PowerUpType.SlowOnHit:
                playerController.slowLevel = pu.level;
                break;

            case PowerUpType.ExplodeOnHit:
                playerController.explodeLevel = pu.level;
                break;

            case PowerUpType.Pierce:
                playerController.pierceCount = pu.level;
                break;

            case PowerUpType.Bounce:
                playerController.bounceLevel = pu.level;
                break;

            case PowerUpType.ProjectileSpread:
                playerController.spreadAngle = 10f * pu.level;
                break;
        }
    }
}
