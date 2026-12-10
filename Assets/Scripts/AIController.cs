using UnityEngine;

// ШІ противника. Грає за тими ж правилами (енергія, колода).
// Кожні 1-2 с оцінює всі можливі дії (карта x дорога / точка заклинання) і вибирає ту, що має найвищий score.
public class AIController : MonoBehaviour
{
    public TeamController me;
    public Vector2 thinkInterval = new Vector2(1.0f, 2.0f);
    public float minScoreToPlay = 1.0f;
    public float firstMoveDelay = 4f;

    float timer;

    void Start() { timer = firstMoveDelay; }

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = Random.Range(thinkInterval.x, thinkInterval.y);
        Think();
    }

    void Think()
    {
        float[] threat = { Threat(LaneSide.Left), Threat(LaneSide.Right) };
        bool underThreat = threat[0] > 0f || threat[1] > 0f;
        bool saving = ShouldSave(underThreat);

        float bestScore = minScoreToPlay;
        int bestCard = -1;
        Vector2 bestPos = Vector2.zero;

        for (int i = 0; i < CardSystem.HandSize; i++)
        {
            CardData c = me.cards.GetHand(i);
            if (c == null || !me.energy.CanSpend(c.cost)) continue;

            if (c.type == CardType.Spell)
            {
                if (EvaluateSpell(c, out Vector2 spos, out float ss) && ss > bestScore)
                { bestScore = ss; bestCard = i; bestPos = spos; }
            }
            else
            {
                for (int l = 0; l < 2; l++)
                {
                    LaneSide lane = (LaneSide)l;
                    float s = EvaluateUnit(c, lane, threat, underThreat, saving);
                    if (s > bestScore)
                    {
                        bestScore = s; bestCard = i;
                        bestPos = SpawnPoint(lane, threat[l] > 0f);
                    }
                }
            }
        }

        if (bestCard >= 0) me.TryPlayCard(bestCard, bestPos);
    }

    // Наскільки сильно гравець тисне на мою половину в цій дорозі
    float Threat(LaneSide lane)
    {
        float t = 0f;
        foreach (var d in Damageable.All)
        {
            if (d.team == me.team || !d.IsAlive || !(d is Unit u)) continue;
            Vector2 p = d.transform.position;
            if (Arena.I.SideOf(p) != lane) continue;
            if (!Arena.I.IsInTeamHalf(me.team, p)) continue;
            t += u.Hp / 500f + u.Data.damage / 80f;
        }
        return t;
    }

    // Є дорога карта, на яку ще не вистачає енергії -> не розмінюємось на дешеві
    bool ShouldSave(bool underThreat)
    {
        if (underThreat || me.energy.Energy >= 7f) return false;
        for (int i = 0; i < CardSystem.HandSize; i++)
        {
            var c = me.cards.GetHand(i);
            if (c != null && c.type == CardType.Unit && c.cost >= 5 && me.energy.Energy < c.cost) return true;
        }
        return false;
    }

    float EvaluateUnit(CardData c, LaneSide lane, float[] threat, bool underThreat, bool saving)
    {
        UnitData u = c.unit;
        if (u == null) return -99f;

        float s = Random.Range(0f, 0.5f);                 // трохи випадковості
        bool hitsGround = (u.attackMask & TargetMask.Ground) != 0;
        float t = threat[(int)lane];

        if (t > 0f)                                       // ЗАХИСТ
        {
            s += 2f + t;
            if (!hitsGround) s -= 3f;                     // голем у захисті марний
        }
        else                                              // АТАКА
        {
            Tower et = Arena.I.GetLaneTower(me.team.Opponent(), lane);
            float weakness = et.IsAlive ? 1f - et.Hp / et.maxHp : 1f;   // слабша башта = краща ціль
            s += 1f + weakness;
            if (underThreat) s -= 2f;                     // інша дорога під загрозою
            if (u.attackMask == TargetMask.Building) s += 0.3f;
        }

        if (me.energy.Energy >= 9f) s += 1f;              // енергія переповнюється
        if (saving && c.cost <= 3) s -= 2f;               // копимо на сильну карту
        return s;
    }

    bool EvaluateSpell(CardData c, out Vector2 pos, out float score)
    {
        pos = Vector2.zero;
        score = -99f;
        Team enemy = me.team.Opponent();
        bool found = false;

        foreach (var center in Damageable.All)
        {
            if (!center.IsAlive || !(center is Unit)) continue;
            bool wantEnemy = c.spellKind == SpellKind.Damage;
            if ((center.team == enemy) != wantEnemy) continue;

            float value = 0f;
            foreach (var d in Damageable.All)
            {
                if (!d.IsAlive || !(d is Unit u) || d.team != center.team) continue;
                if (Vector2.Distance(d.transform.position, center.transform.position) > c.radius) continue;

                if (wantEnemy) value += Mathf.Min(1.5f, u.Data.maxHp / 500f);   // цінність ворожих юнітів
                else value += (u.maxHp - u.Hp) / c.amount;                      // скільки HP можна вилікувати
            }

            float needed = wantEnemy ? 1.5f : 1.2f;
            if (value < needed) continue;

            float s = 1f + value * 1.2f + Random.Range(0f, 0.3f);
            if (s > score) { score = s; pos = center.transform.position; found = true; }
        }
        return found;
    }

    Vector2 SpawnPoint(LaneSide lane, bool defend)
    {
        Vector3 tower = Arena.I.GetLaneTower(me.team, lane).transform.position;
        Vector3 bridge = Arena.I.GetBridge(lane).position;
        Vector3 p = Vector3.Lerp(tower, bridge, defend ? 0.3f : 0.6f);
        p.x += Random.Range(-0.3f, 0.3f);
        return p;
    }
}
