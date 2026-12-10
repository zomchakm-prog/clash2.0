using UnityEngine;

[RequireComponent(typeof(UnitMovement), typeof(UnitCombat))]
public class Unit : Damageable
{
    public UnitData Data { get; private set; }
    public LaneSide Lane { get; private set; }

    // Викликається одразу після Instantiate (див. TeamController)
    public void Init(UnitData data, Team t, LaneSide lane)
    {
        Data = data;
        team = t;
        Lane = lane;
        kind = data.isFlying ? TargetMask.Air : TargetMask.Ground;
        InitHp(data.maxHp);
        GetComponent<UnitMovement>().Init(this, lane);
        GetComponent<UnitCombat>().Init(this);
    }

    protected override void Die()
    {
        base.Die();
        if (Data != null && Data.deathEffect)
            Destroy(Instantiate(Data.deathEffect, transform.position, Quaternion.identity), 3f);
        Destroy(gameObject);
    }
}
