using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Saves;
using BigBalls.StaticData;
using System.Collections.Generic;
using UnityEngine;

public class ArtefactModel : ItemModel
{
    public ArtefactModel(int id, ArtefactConfig config, int level = 1, float exp = 0) : base(id, config, level, exp)
    {
        ArtefactConfig = config;
    }

    public ArtefactConfig ArtefactConfig { get; private set; }

    private List<EffectBehaviour> _effects = new List<EffectBehaviour>();

    public IEnumerable<EffectBehaviour> Effects => _effects;
    public void SetEffects (List<EffectBehaviour> effects)
    {
        _effects = effects;
    }

    public override CardSaveData CreateSaveData() => new ArtefactSaveData((int)ArtefactConfig.ArtefactType, IsOpen, ItemEXP, NoneGameLevel);

    protected override List<ItemStat> GetStats() => ArtefactConfig.GetEffectStats(Level);

    protected override float GetUpgradePrice (int level)
    {
        if (level <= 0)
            return 0f;

        float baseExp = 0f;

        if (GameConfig != null &&
            GameConfig.UpgradePriceByRarity.TryGetValue(Config.Rarity, out int cfgExp))
            baseExp = cfgExp;

        if (baseExp <= 0f)
            return 0f;

        if (level == 1)
            return baseExp;

        float multiplier = GameConfig != null ? GameConfig.UpgradePriceMultiplier : 2f;
        return baseExp * Mathf.Pow(multiplier, level - 1);
    }

}
