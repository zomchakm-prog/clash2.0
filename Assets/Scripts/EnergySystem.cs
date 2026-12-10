using UnityEngine;

// Енергія однієї сторони (гравця або ШІ).
public class EnergySystem : MonoBehaviour
{
    public float maxEnergy = 10f;
    public float startEnergy = 5f;
    public float secondsPerUnit = 2f;           // 1 одиниця за 2 с
    public float lastMinuteSecondsPerUnit = 1f; // в останню хвилину — удвічі швидше

    public float Energy { get; private set; }

    void Awake() { Energy = startEnergy; }

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;
        float s = GameManager.I.IsLastMinute ? lastMinuteSecondsPerUnit : secondsPerUnit;
        Energy = Mathf.Min(maxEnergy, Energy + Time.deltaTime / s);
    }

    public bool CanSpend(int cost) => Energy >= cost;

    public bool TrySpend(int cost)
    {
        if (!CanSpend(cost)) return false;
        Energy -= cost;
        return true;
    }
}
