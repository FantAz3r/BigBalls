using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.StaticData;
using UnityEngine;

[CreateAssetMenu(menuName = "Bosses/InfernalBossConfig", fileName = "InfernalBossConfig")]
public class InfernalBossConfig : EnemyConfig
{
    [Header("Idle")]
    public float IdleMinDuration = 1.0f;
    public float IdleMaxDuration = 1.8f;

    [Header("1. Columns")]
    public float ColumnsCastDuration = 3.0f;
    public int ColumnsCount = 5;
    public float ColumnsRadius = 6f;
    public float ColumnsStartHeight = 20f;
    public float ColumnsFallDelay = 0.6f;
    public float ColumnsFallTime = 0.5f;
    public float ColumnsFallDamage = 25f;
    public float ColumnsFallRadius = 1.5f;
    public LayerMask ColumnsFallDamageMask;
    public InfernalColumn ColumnPrefab;
    public float ColumnHealth = 120f;
    public float ColumnHealPerSec = 4f;      // на колонну
    public float ColumnLifetime = 15f;       // страховка, если игрок не сломал
    public AttackMark CollumFallMark;

    [Header("2. Floor Collapse")]
    public float FloorCastDuration = 2.5f;
    public int FloorTilesCount = 10;
    public float FloorShakeTime = 0.6f;
    public float FloorFallTime = 0.35f;
    public float FloorFallDepth = 8f;
    public float FloorKillRadius = 0.45f;    // половина стороны плитки
    public LayerMask FloorPlayerMask;

    [Header("3. Spirit Split")]
    public float SpiritCastDuration = 1.2f;
    public Ball SpiritPrefab;
    public int MaxSpirits = 20;
    public float SpiritBaseHealth = 50f;
    public float SpiritRunDuration = 6f;
    public float SpiritSpeed = 4f;
    public float SpiritAttackRange = 1.2f;
    public float SpiritDamage = 6f;
    public float SpiritAttackCooldown = 1.0f;
    public float SpiritGatherDuration = 2.5f;
    public int SpiritPhaseMaxUses = 2;
    public float SpiritPhaseHpThreshold1 = 0.66f;
    public float SpiritPhaseHpThreshold2 = 0.33f;
    public float SpiritSpawnRadius = 4f;

    [Header("4. Fireball")]
    public float FireballDuration = 1.5f;
    public BallType FireballType = BallType.Fire; // ASSUMPTION: имя типа
}