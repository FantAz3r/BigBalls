using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;
using Math = Utils.Math;


[CreateAssetMenu(fileName = "MetronomeConfig", menuName = "Configs/BahaviourConfig/MetronomeConfig")]
[Serializable]
public class MetronomeConfig : EffectConfig
{
    public float AttackSpeedBonusPercent = 0.1f;
    public float AttackSpeedBonusPercentPerLevel = 0.01f;

    public float StackInterval = 5f;
    public float StackIntervalPerLevel = -0.2f;

    public int MaxStacks = 5;

    public override BehaviourType Type => BehaviourType.Metronome;

    public float GetAttackSpeedBonusPercent (int level) =>
        Math.Additive(AttackSpeedBonusPercent, AttackSpeedBonusPercentPerLevel, level);

    public float GetStackInterval (int level) =>
        Math.Additive(StackInterval, StackIntervalPerLevel, level);

    public override List<ItemStat> GetStats (int level)
    {
        int nextLevel = level + 1;

        return new List<ItemStat>()
        {
            new ItemStat(
                TextLocalizator.AttackSpeed,
                GetAttackSpeedBonusPercent(level),
                GetAttackSpeedBonusPercent(nextLevel),
                true),

            new ItemStat(
                TextLocalizator.StackDelay,
                GetStackInterval(level),
                GetStackInterval(nextLevel)),

            new ItemStat(
                TextLocalizator.MaxStacks,
                MaxStacks)
        };
    }
}