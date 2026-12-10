using System;
using UnityEngine;

public class UnitCombat : MonoBehaviour {
    Unit unit;
    UnitData data;
    UnitMovement move;
    Damageable target;
    float cooldown;
    float retargetTimer;

    public Damageable Target => target;
    public event Action<Damageable> OnAttack;

    public void Init(Unit u) {
        unit = u;
        data = u.Data;
        move = GetComponent<UnitMovement>();
        cooldown = 0.2f;
    }

    void Update() {
        if (unit == null || data == null || !unit.IsAlive) return;

        cooldown -= Time.deltaTime;
        retargetTimer -= Time.deltaTime;

        if (target == null || !target.IsAlive || retargetTimer <= 0f) {
            target = FindTarget();
            retargetTimer = 0.25f;
        }

        if (target != null) {
            if (DistanceTo(target) <= data.attackRange) {
                if (cooldown <= 0f) {
                    Attack();
                    cooldown = data.attackInterval;
                }
            } else if (ShouldCrossBridgeFirst(target)) {
                move.FollowPath();
            } else {
                move.MoveToward(target.transform.position);
            }
        } else {
            move.FollowPath();
        }
    }

    bool ShouldCrossBridgeFirst(Damageable goal) {
        if (data.isFlying || Arena.I == null || goal == null || move == null) return false;
        if (move.HasCrossedRiverY()) return false;

        float riverY = Arena.I.riverY;
        float myY = transform.position.y;
        float goalY = goal.transform.position.y;

        bool myAbove = myY > riverY;
        bool goalAbove = goalY > riverY;

        return myAbove != goalAbove;
    }

    float DistanceTo(Damageable d) =>
        Vector2.Distance(transform.position, d.transform.position) - d.hitRadius;

    Damageable FindTarget() {
        Damageable best = null;
        float bestDist = data.detectionRange;

        foreach (var d in Damageable.All) {
            if (d.team == unit.team || !d.IsAlive || !d.CanBeTargetedBy(data.attackMask)) continue;
            float dist = DistanceTo(d);
            if (dist < bestDist) { bestDist = dist; best = d; }
        }

        if (best == null && move.PathFinished) {
            var f = Arena.I.GetFortress(unit.team.Opponent());
            if (f != null && f.IsAlive && f.CanBeTargetedBy(data.attackMask)) best = f;
        }
        return best;
    }

    void Attack() {
        OnAttack?.Invoke(target);
        AudioManager.Play(data.attackSound);

        if (data.projectilePrefab != null) {
            var go = Instantiate(data.projectilePrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
            if (!go.TryGetComponent(out Projectile p)) p = go.AddComponent<Projectile>();
            p.Launch(target, data.damage, data.projectileSpeed);
        } else {
            target.TakeDamage(data.damage);
        }
    }
}