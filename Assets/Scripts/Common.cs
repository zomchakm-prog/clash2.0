using UnityEngine;

public enum Team { Player, Enemy }
public enum LaneSide { Left, Right }

// Прапорці цілей. "Ground" = наземні війська, "Air" = повітряні, "Building" = споруди.
[System.Flags]
public enum TargetMask { None = 0, Ground = 1, Air = 2, Building = 4 }

public static class TeamExt
{
    public static Team Opponent(this Team t) => t == Team.Player ? Team.Enemy : Team.Player;
}
