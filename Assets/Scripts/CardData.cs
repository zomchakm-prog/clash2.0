using UnityEngine;

public enum CardType { Unit, Spell }
public enum SpellKind { Damage, Heal }

// Карта в колоді. ПКМ -> Create -> Arcane -> Card Data
[CreateAssetMenu(menuName = "Arcane/Card Data", fileName = "NewCard")]
public class CardData : ScriptableObject
{
    public string cardName = "Card";
    public Sprite icon;
    public int cost = 3;
    public CardType type = CardType.Unit;

    [Header("Unit card")]
    public UnitData unit;

    [Header("Spell card")]
    public SpellKind spellKind = SpellKind.Damage;
    public float radius = 2f;
    public float amount = 350f;                 // шкода або лікування
    public float buildingDamageFactor = 0.35f;  // множник шкоди по спорудах

    [Header("Effects")]
    public GameObject effectPrefab;             // ефект появи / заклинання
    public AudioClip sound;
}
