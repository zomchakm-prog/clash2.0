using System.Collections.Generic;
using UnityEngine;

// Зберігає посилання на споруди, мости та межі арени.
public class Arena : MonoBehaviour
{
    public static Arena I { get; private set; }

    [Header("Мости (по одному на дорогу)")]
    public Transform bridgeLeft;
    public Transform bridgeRight;

    [Header("Споруди")]
    public Tower playerFortress;
    public Tower playerTowerLeft;
    public Tower playerTowerRight;
    public Tower enemyFortress;
    public Tower enemyTowerLeft;
    public Tower enemyTowerRight;

    [Header("Межі арени")]
    public Vector2 boundsMin = new Vector2(-5.5f, -9.5f);
    public Vector2 boundsMax = new Vector2(5.5f, 9.5f);
    public float riverY = 0f;
    public float riverHalfWidth = 0.5f;

    void Awake() { I = this; }

    public IEnumerable<Tower> AllStructures
    {
        get
        {
            yield return playerFortress; yield return playerTowerLeft; yield return playerTowerRight;
            yield return enemyFortress;  yield return enemyTowerLeft;  yield return enemyTowerRight;
        }
    }

    public Tower GetFortress(Team t) => t == Team.Player ? playerFortress : enemyFortress;

    public Tower GetLaneTower(Team t, LaneSide lane)
    {
        if (t == Team.Player) return lane == LaneSide.Left ? playerTowerLeft : playerTowerRight;
        return lane == LaneSide.Left ? enemyTowerLeft : enemyTowerRight;
    }

    public Transform GetBridge(LaneSide lane) => lane == LaneSide.Left ? bridgeLeft : bridgeRight;

    public LaneSide SideOf(Vector2 p) => p.x < 0f ? LaneSide.Left : LaneSide.Right;

    public bool InBounds(Vector2 p) =>
        p.x >= boundsMin.x && p.x <= boundsMax.x && p.y >= boundsMin.y && p.y <= boundsMax.y;

    // Чи на своїй половині (не заходячи в річку)
    public bool IsInTeamHalf(Team t, Vector2 p) =>
        t == Team.Player ? p.y < riverY - riverHalfWidth : p.y > riverY + riverHalfWidth;

    public bool IsValidSpawn(Team t, Vector2 p) => InBounds(p) && IsInTeamHalf(t, p);

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 c = (boundsMin + boundsMax) / 2f;
        Gizmos.DrawWireCube(c, boundsMax - boundsMin);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(boundsMin.x, riverY), new Vector3(boundsMax.x, riverY));
    }
}
