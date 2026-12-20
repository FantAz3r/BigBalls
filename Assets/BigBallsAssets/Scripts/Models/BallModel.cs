using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Saves;
using BigBalls.StaticData;
using System.Collections.Generic;
using UnityEngine;

public class BallModel : ItemModel
{
    public List<EffectBehaviour> _effects = new List<EffectBehaviour>();

    public BallModel(int id, BallConfig config, int level = 1, float exp = 0)
        : base(id, config, level, exp)
    {
        BallConfig = config;
    }

    public BallConfig BallConfig { get; private set; }
    public float InGameDamage { get; private set; }

    public override ItemModel Clone(int newId)
    {
        var clone = (BallModel)base.Clone(newId);
        clone._effects = new List<EffectBehaviour>(_effects);
        clone.BallConfig = BallConfig;
        clone.InGameDamage = InGameDamage;
        return clone;
    }

    public BallModel CloneBall(int newId) => (BallModel)Clone(newId);

    public override CardSaveData CreateSaveData() => new BallSaveData((int)BallConfig.BallType, ItemEXP, IsOpen, NoneGameLevel);

    protected override List<ItemStat> GetStats() => BallConfig.GetEffectStats(Level);

    protected override float GetUpgradePrice (int level)
    {
        if (level <= 0)
            return 0f;

        float baseExp = 0f;

        if (GameConfig != null &&
            GameConfig.BallExpByRarity.TryGetValue(Config.Rarity, out int cfgExp))
            baseExp = cfgExp;

        if (baseExp <= 0f)
            return 0f;

        if (level == 1)
            return baseExp;

        float multiplier = GameConfig != null ? GameConfig.UpgradePriceMultiplier : 2f;
        return baseExp * Mathf.Pow(multiplier, level - 1);
    }
}
