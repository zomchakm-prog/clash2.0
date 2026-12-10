using System;
using System.Collections.Generic;
using UnityEngine;

// Базовий клас для всього, що має HP: війська та споруди.
public abstract class Damageable : MonoBehaviour
{
    // Реєстр усіх живих об'єктів — по ньому шукаємо цілі (без фізики).
    public static readonly List<Damageable> All = new List<Damageable>();

    [Header("Damageable")]
    public Team team;
    public TargetMask kind = TargetMask.Ground; // чим є ЦЕЙ об'єкт: Ground / Air / Building
    public float hitRadius = 0.4f;              // "розмір" для розрахунку відстані
    public float maxHp = 100f;

    public float Hp { get; protected set; }
    public bool IsAlive => Hp > 0f;

    public event Action<Damageable> OnDied;
    public event Action<Damageable> OnHpChanged;

    protected virtual void OnEnable() { All.Add(this); }
    protected virtual void OnDisable() { All.Remove(this); }

    protected void InitHp(float max)
    {
        maxHp = max;
        Hp = max;
        OnHpChanged?.Invoke(this);
    }

    public virtual void TakeDamage(float amount)
    {
        if (!IsAlive) return;
        Hp = Mathf.Max(0f, Hp - amount);
        OnHpChanged?.Invoke(this);
        if (Hp <= 0f) Die();
    }

    public void Heal(float amount)
    {
        if (!IsAlive) return;
        Hp = Mathf.Min(maxHp, Hp + amount);
        OnHpChanged?.Invoke(this);
    }

    protected virtual void Die() { OnDied?.Invoke(this); }

    public bool CanBeTargetedBy(TargetMask mask) => (mask & kind) != 0;
}
