using UnityEngine;

// Рух: міст -> вихід за міст -> ворожа башта своєї дороги -> (коли її знищено) головна фортеця.
// stage 0 = іду до мосту, 1 = проходжу міст, 2 = вже за річкою
public class UnitMovement : MonoBehaviour {
    Unit unit;
    Tower laneTower;
    Tower fortress;
    Vector3 bridge;
    int stage;

    public float separationRadius = 0.35f;
    public float separationStrength = 0.35f;
    public float bridgeReachDist = 0.3f;
    public float bridgeLaneHalfWidth = 0.5f;    // більше не використовується, залишено щоб не губити значення
    public float crossMarginY = 0.25f;          // наскільки далі за міст треба зайти, щоб вважатись "за річкою"

    // Маршрут закінчено, коли юніт за річкою І башта його дороги знищена -> далі прямо на фортецю
    public bool PathFinished => stage >= 2 && (laneTower == null || !laneTower.IsAlive);
    public bool HasPassedBridge => stage >= 1;

    public void Init(Unit u, LaneSide lane) {
        unit = u;
        laneTower = Arena.I.GetLaneTower(u.team.Opponent(), lane);
        fortress = Arena.I.GetFortress(u.team.Opponent());
        bridge = Arena.I.GetBridge(lane).position;
        stage = u.Data.isFlying ? 2 : 0;        // літаючі міст не потребують
    }

    public bool HasCrossedRiverY() {
        if (unit.team == Team.Player)
            return transform.position.y > bridge.y + crossMarginY;
        return transform.position.y < bridge.y - crossMarginY;
    }

    // Точка ЗА мостом з боку ворога. Раніше юніт у stage 1 йшов у центр мосту
    // і ніколи не діставався порогу "перетнув річку" — через це й стояв на мосту.
    Vector3 BridgeExit() {
        float dir = unit.team == Team.Player ? 1f : -1f;
        return bridge + new Vector3(0f, dir * (crossMarginY + 0.6f), 0f);
    }

    public void FollowPath() {
        if (unit == null || !unit.IsAlive) return;

        // Уже за річкою (або летить) — міст не потрібен
        if (stage < 2 && (unit.Data.isFlying || HasCrossedRiverY())) stage = 2;

        if (stage == 0) {
            MoveToward(bridge, applySeparation: true);
            if (Vector2.Distance(transform.position, bridge) <= bridgeReachDist) stage = 1;
        } else if (stage == 1) {
            MoveToward(BridgeExit(), applySeparation: true);   // stage стане 2, щойно перетнемо поріг
        } else {
            Damageable goal = (laneTower != null && laneTower.IsAlive) ? laneTower : fortress;
            if (goal == null || !goal.IsAlive)
                goal = Arena.I != null ? Arena.I.GetFortress(unit.team.Opponent()) : null;

            if (goal != null && goal.IsAlive)
                MoveToward(goal.transform.position, applySeparation: true);
        }
    }

    public void MoveToward(Vector3 dest, bool applySeparation = true) {
        if (unit == null || !unit.IsAlive) return;
        Vector3 p = transform.position;
        dest.z = p.z;
        Vector3 nextPos = Vector3.MoveTowards(p, dest, unit.Data.moveSpeed * Time.deltaTime);
        if (applySeparation)
            nextPos += Separation() * Time.deltaTime;
        transform.position = nextPos;
    }

    Vector3 Separation() {
        Vector3 push = Vector3.zero;
        foreach (var o in Damageable.All) {
            if (o == unit || !(o is Unit other) || !other.IsAlive) continue;
            if (other.team != unit.team || other.kind != unit.kind) continue;
            Vector3 diff = transform.position - other.transform.position;
            diff.z = 0;
            float d = diff.magnitude;
            if (d > 0.001f && d < separationRadius)
                push += diff / d * (separationRadius - d);
        }
        return push * separationStrength;
    }
}
