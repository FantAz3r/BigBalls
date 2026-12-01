using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;
using Math = Utils.Math;

[CreateAssetMenu(fileName = "RustySkatesConfig", menuName = "Configs/BahaviourConfig/RustySkatesConfig")]
[Serializable]
public class RustySkatesConfig : EffectConfig
{
    public float SpeedMultiplier = 0.25f;
    public float SlideDuration = 0.3f;

    public float SpeedMultiplierPerLevel = 0.05f;

    public override BehaviourType Type => BehaviourType.RustySkates;

    public float GetSpeedMyltypier(int level) => Math.Additive(SpeedMultiplier, SpeedMultiplierPerLevel, level);

    public override List<ItemStat> GetStats(int level)
    {
        return new List<ItemStat>()
        {
            new ItemStat(TextLocalizator.Speed, GetSpeedMyltypier(level) * 100f, GetSpeedMyltypier(level +1) * 100f, true),
            new ItemStat(TextLocalizator.SlideDuration, SlideDuration),
        };
    }
}