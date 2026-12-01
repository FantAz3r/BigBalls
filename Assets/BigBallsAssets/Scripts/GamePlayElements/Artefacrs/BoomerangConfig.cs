using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;

[CreateAssetMenu(fileName = "BoomerangConfig", menuName = "Configs/BahaviourConfig/BoomerangConfig")]
[Serializable]
public class BoomerangConfig : EffectConfig
{
    public float BaseDamagePercent = 1.5f;
    public float AddDamagePercentPerLevel = 0.1f;

    public override BehaviourType Type => BehaviourType.Boomerang;

    public float GetDamagePercent (int level) => BaseDamagePercent + AddDamagePercentPerLevel * level;

    public override List<ItemStat> GetStats (int level)
    {
        int nextLevel = level + 1;

        return new List<ItemStat>()
        {
            new ItemStat(TextLocalizator.Damage, GetDamagePercent(level), GetDamagePercent(nextLevel), true)
        };
    }
}