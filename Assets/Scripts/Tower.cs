using UnityEngine;

public class Tower : Damageable {
    [Header("Tower")]
    public bool isFortress;
    public float damage = 60f;
    public float attackInterval = 0.8f;
    public float attackRange = 4.5f;
    public TargetMask attackMask = TargetMask.Ground | TargetMask.Air;

    [Header("Visual / Audio")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;
    public Transform firePoint;
    public GameObject aliveVisual;
    public GameObject ruinsVisual;
    public GameObject destroyEffect;
    public float hideDelay = 0.1f;
    public AudioClip attackSound;
    [Range(0f, 1f)] public float attackVolume = 0.7f;
    public AudioClip destroySound;
    [Range(0f, 1f)] public float destroyVolume = 0.35f;

    float cooldown;
    Damageable target;
    bool initialized;

    void Awake() {
        kind = TargetMask.Building;
        EnsureInitialized();
    }

    void Start() {
        EnsureInitialized();
    }

    void EnsureInitialized() {
        if (initialized) return;
        initialized = true;
        float startHp = maxHp > 0f ? maxHp : (isFortress ? 3000f : 1500f);
        InitHp(startHp);
    }

    void Update() {
        if (!IsAlive) return;
        cooldown -= Time.deltaTime;

        if (target == null || !target.IsAlive || Dist(target) > attackRange)
            target = FindTarget();

        if (target != null && cooldown <= 0f) {
            Shoot();
            cooldown = attackInterval;
        }
    }

    float Dist(Damageable d) => Vector2.Distance(transform.position, d.transform.position) - d.hitRadius;

    Damageable FindTarget() {
        Damageable best = null;
        float bestDist = attackRange;
        foreach (var d in All) {
            if (d.team == team || !d.IsAlive || !d.CanBeTargetedBy(attackMask)) continue;
            float dist = Dist(d);
            if (dist < bestDist) { bestDist = dist; best = d; }
        }
        return best;
    }

    void Shoot() {
        AudioManager.Play(attackSound, attackVolume);
        if (projectilePrefab != null) {
            Vector3 from = firePoint ? firePoint.position : transform.position;
            var go = Instantiate(projectilePrefab, from, Quaternion.identity);
            if (!go.TryGetComponent(out Projectile p)) p = go.AddComponent<Projectile>();
            p.Launch(target, damage, projectileSpeed);
        } else if (target != null) {
            target.TakeDamage(damage);
        }
    }

    protected override void Die() {
        base.Die();

        if (destroyEffect != null && !destroyEffect.scene.IsValid())
            Destroy(Instantiate(destroyEffect, transform.position, Quaternion.identity), 5f);

        AudioManager.Play(destroySound, destroyVolume);

        if (hideDelay > 0f) Invoke(nameof(HideAlive), hideDelay);
        else HideAlive();

        if (ruinsVisual) ruinsVisual.SetActive(true);
        enabled = false;
    }

    void HideAlive() {
        if (aliveVisual != null && aliveVisual != gameObject) {
            aliveVisual.SetActive(false);
            return;
        }
        var r = GetComponent<SpriteRenderer>();
        if (r) r.enabled = false;
    }
}