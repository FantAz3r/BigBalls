using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;
using Math = Utils.Math;


[CreateAssetMenu(fileName = "GreedyChestConfig", menuName = "Configs/BahaviourConfig/GreedyChestConfig")]
[Serializable]
public class GreedyChestConfig : EffectConfig
{
    public float LootBonusPercent = 0.5f;
    public float LootBonusPercentPerLevel = 0.1f;

    public float HealthCostPerPickup = 1f;

    public override BehaviourType Type => BehaviourType.GreedyChest;

    public float GetLootBonusPercent (int level) =>
        Math.Additive(LootBonusPercent, LootBonusPercentPerLevel, level);

    public override List<ItemStat> GetStats (int level)
    {
        int nextLevel = level + 1;

        return new List<ItemStat>()
        {
            new ItemStat(
                TextLocalizator.LootBonus,
                GetLootBonusPercent(level),
                GetLootBonusPercent(nextLevel),
                true),

            new ItemStat(
                TextLocalizator.DamagePerLoot,
                HealthCostPerPickup)
        };
    }
}
