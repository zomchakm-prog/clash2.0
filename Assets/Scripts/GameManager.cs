using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Стан матчу: таймер, умови перемоги, рестарт.
public class GameManager : MonoBehaviour
{
    public enum MatchResult { None, Victory, Defeat, Draw }

    public static GameManager I { get; private set; }

    public float matchDuration = 240f;      // 4 хвилини
    public float lastMinuteThreshold = 60f; // остання хвилина
    public float resultDelay = 1.5f;        // пауза, щоб було видно вибух фортеці

    public AudioClip victoryClip, defeatClip, drawClip;

    public float TimeLeft { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool IsLastMinute => TimeLeft <= lastMinuteThreshold;
    public MatchResult Result { get; private set; }

    public event Action<MatchResult> OnMatchEnded;

    void Awake()
    {
        I = this;
        Time.timeScale = 1f;
        TimeLeft = matchDuration;
        IsPlaying = true;
    }

    void Start()
    {
        foreach (var s in Arena.I.AllStructures) s.OnDied += OnStructureDied;
    }

    void Update()
    {
        if (!IsPlaying) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndByTime();
        }
    }

    void OnStructureDied(Damageable d)
    {
        if (!IsPlaying) return;
        var t = (Tower)d;
        if (t.isFortress)
            End(t.team == Team.Enemy ? MatchResult.Victory : MatchResult.Defeat);
    }

    // Час вийшов: 1) більше знищених башт, 2) більший сумарний HP споруд, 3) нічия
    void EndByTime()
    {
        int enemyLost = DestroyedTowers(Team.Enemy);
        int playerLost = DestroyedTowers(Team.Player);

        if (enemyLost != playerLost)
        {
            End(enemyLost > playerLost ? MatchResult.Victory : MatchResult.Defeat);
            return;
        }

        float playerHp = StructuresHp(Team.Player);
        float enemyHp = StructuresHp(Team.Enemy);
        if (Mathf.Approximately(playerHp, enemyHp)) End(MatchResult.Draw);
        else End(playerHp > enemyHp ? MatchResult.Victory : MatchResult.Defeat);
    }

    int DestroyedTowers(Team t)
    {
        int n = 0;
        foreach (var s in Arena.I.AllStructures)
            if (s.team == t && !s.isFortress && !s.IsAlive) n++;
        return n;
    }

    float StructuresHp(Team t)
    {
        float sum = 0;
        foreach (var s in Arena.I.AllStructures)
            if (s.team == t) sum += s.Hp;
        return sum;
    }

    void End(MatchResult r)
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        Result = r;
        StartCoroutine(ShowResult(r));
    }

    IEnumerator ShowResult(MatchResult r)
    {
        yield return new WaitForSecondsRealtime(resultDelay);
        Time.timeScale = 0f;
        AudioManager.Play(r == MatchResult.Victory ? victoryClip : r == MatchResult.Defeat ? defeatClip : drawClip);
        OnMatchEnded?.Invoke(r);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
