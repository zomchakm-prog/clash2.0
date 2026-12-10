using System.Collections.Generic;
using UnityEngine;

// Об'єднує енергію + колоду однієї сторони й вміє "розіграти карту".
// Цим користуються і PlayerInput, і AIController — правила для всіх однакові.
public class TeamController : MonoBehaviour
{
    public Team team;
    public EnergySystem energy;
    public CardSystem cards;
    public AudioClip defaultSpawnSound;

    public bool TryPlayCard(int handIndex, Vector2 pos)
    {
        if (!GameManager.I.IsPlaying) return false;

        CardData card = cards.GetHand(handIndex);
        if (card == null || !energy.CanSpend(card.cost)) return false;

        if (card.type == CardType.Unit)
        {
            if (card.unit == null || card.unit.prefab == null)
            {
                Debug.LogError("У карті " + card.name + " не задано UnitData/prefab");
                return false;
            }
            if (!Arena.I.IsValidSpawn(team, pos)) return false;
            SpawnUnits(card, pos);
        }
        else
        {
            if (!Arena.I.InBounds(pos)) return false;
            CastSpell(card, pos);
        }

        energy.TrySpend(card.cost);
        cards.Play(handIndex);
        AudioManager.Play(card.sound != null ? card.sound : defaultSpawnSound);
        return true;
    }

    void SpawnUnits(CardData card, Vector2 pos)
    {
        UnitData data = card.unit;
        LaneSide lane = Arena.I.SideOf(pos);

        for (int i = 0; i < data.count; i++)
        {
            Vector2 off = data.count > 1 ? Random.insideUnitCircle * 0.4f : Vector2.zero;
            Vector3 p = new Vector3(pos.x + off.x, pos.y + off.y, 0f);
            GameObject go = Instantiate(data.prefab, p, Quaternion.identity);
            go.GetComponent<Unit>().Init(data, team, lane);
        }
        if (card.effectPrefab)
            Destroy(Instantiate(card.effectPrefab, new Vector3(pos.x, pos.y, 0), Quaternion.identity), 3f);
    }

    void CastSpell(CardData card, Vector2 pos)
    {
        var targets = new List<Damageable>(Damageable.All);   // копія, бо список змінюється
        foreach (var d in targets)
        {
            if (!d.IsAlive) continue;
            float dist = Vector2.Distance(d.transform.position, pos) - d.hitRadius;
            if (dist > card.radius) continue;

            if (card.spellKind == SpellKind.Damage && d.team != team)
            {
                float dmg = d.kind == TargetMask.Building ? card.amount * card.buildingDamageFactor : card.amount;
                d.TakeDamage(dmg);
            }
            else if (card.spellKind == SpellKind.Heal && d.team == team && d.kind != TargetMask.Building)
            {
                d.Heal(card.amount);
            }
        }
        if (card.effectPrefab)
            Destroy(Instantiate(card.effectPrefab, new Vector3(pos.x, pos.y, 0), Quaternion.identity), 3f);
    }
}
