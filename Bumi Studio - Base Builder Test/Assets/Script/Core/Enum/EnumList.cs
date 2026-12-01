using UnityEngine;

namespace SenHayato.Core
{
    public class EnumList { }

    public enum SceneName
    {
        Menu, Game
    }

    public enum MusicType
    {
        Menu, Game
    }

    public enum SoundType
    {
        Button, Death, Build, Shoot, Walk, Destroy, Wave, Attack
    }

    public enum BaseWeaponType
    {
        Core, Gun, Cannon, Laser, Wall
    }

    public enum EnemyType
    {
        Fast, Normal, Tank
    }

    public enum UnitState
    {
        idle, Move, Attack, Dead
    }

    public enum BaseWeaponState
    {
        Idle, Attack, Destroy
    }

    public enum GameState
    {
        Building, Preparing, Wave, CheckWave, End
    }

    public enum GameResult
    {
        Victory, Lose, OnProgress
    }

    public enum VisualEffectType
    {
        Smoke, Explosion, Spark, Burst
    }
}
