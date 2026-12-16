using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;
using Math = Utils.Math;

[CreateAssetMenu(fileName = "GlassCannonConfig", menuName = "Configs/BahaviourConfig/GlassCannonConfig")]
[Serializable]
public class GlassCannonConfig : EffectConfig
{
    public float DamageBonusPercent = 0.4f;
    public float DamageBonusPercentPerLevel = 0.05f;

    public float BreakChancePercent = 0.1f;
    public float BreakChancePercentPerLevel = 0.01f;

    public float RespawnDelay = 4f;

    public ParticleObject BreakParticle;
    public SoundStruct BreakSound;

    public override BehaviourType Type => BehaviourType.GlassCannon;

    public float GetDamageBonusPercent (int level) =>
        Math.Additive(DamageBonusPercent, DamageBonusPercentPerLevel, level);

    public float GetBreakChancePercent (int level) =>
        Math.Additive(BreakChancePercent, BreakChancePercentPerLevel, level);

    public override List<ItemStat> GetStats (int level)
    {
        int nextLevel = level + 1;

        return new List<ItemStat>()
        {
            new ItemStat(
                TextLocalizator.DamageMultiply,
                GetDamageBonusPercent(level),
                GetDamageBonusPercent(nextLevel),
                true),

            new ItemStat(
                TextLocalizator.BreakChance,
                GetBreakChancePercent(level),
                GetBreakChancePercent(nextLevel),
                true),

            new ItemStat(
                TextLocalizator.BallReload,
                RespawnDelay)
        };
    }
}