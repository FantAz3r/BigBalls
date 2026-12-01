using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;
using Math = Utils.Math;

[CreateAssetMenu(fileName = "LeadBootsConfig", menuName = "Configs/BahaviourConfig/LeadBootsConfig")]
[Serializable]
public class LeadBootsConfig : EffectConfig
{
    public float DamageBonusPercent = 0.3f;
    public float DamageBonusPercentPerLevel = 0.07f;

    public override BehaviourType Type => BehaviourType.LeadBoots;

    public float GetDamageBonusPercent (int level) =>
        Math.Additive(DamageBonusPercent, DamageBonusPercentPerLevel, level);

    public override List<ItemStat> GetStats (int level)
    {
        int nextLevel = level + 1;

        return new List<ItemStat>()
        {
            new ItemStat(
                TextLocalizator.DamageMultiply,
                GetDamageBonusPercent(level),
                GetDamageBonusPercent(nextLevel),
                true)
        };
    }
}
