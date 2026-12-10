using UnityEngine;

// Характеристики війська. Створюється через ПКМ -> Create -> Arcane -> Unit Data
[CreateAssetMenu(menuName = "Arcane/Unit Data", fileName = "NewUnit")]
public class UnitData : ScriptableObject
{
    public string displayName = "Unit";
    public GameObject prefab;               // префаб з компонентами Unit, UnitMovement, UnitCombat

    [Header("Stats")]
    public float maxHp = 500f;
    public float damage = 60f;
    public float attackInterval = 1f;       // секунд між ударами
    public float moveSpeed = 1.5f;
    public float attackRange = 0.7f;        // дальність атаки
    public float detectionRange = 3.5f;     // радіус виявлення ворогів
    public bool isFlying = false;
    public int count = 1;                   // скільки юнітів з'являється за одну карту

    [Header("Targets")]
    // Що саме юніт МОЖЕ атакувати. Воїн: Ground+Building, Лучник: усе, Голем: лише Building.
    public TargetMask attackMask = TargetMask.Ground | TargetMask.Building;

    [Header("Visual / Audio (необов'язково)")]
    public GameObject projectilePrefab;     // порожньо = ближній бій (миттєва шкода)
    public float projectileSpeed = 9f;
    public AudioClip attackSound;
    public GameObject deathEffect;
}
