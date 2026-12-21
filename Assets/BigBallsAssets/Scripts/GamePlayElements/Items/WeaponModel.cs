using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.Saves;
using BigBalls.StaticData;

public class WeaponModel : ItemModel
{
    private readonly BallRepository _ballRepository;

    public WeaponModel (
        BallRepository ballRepository,
        int id,
        WeaponConfig config,
        int level = 0,
        float exp = 0)
        : base(id, config, level, exp)
    {
        _ballRepository = ballRepository;
        WeaponConfig = config;
    }

    public WeaponConfig WeaponConfig { get; private set; }
    public List<BallConfig> UniqueBallConfigs => WeaponConfig.GetBalls(Level);

    public override CardSaveData CreateSaveData ()
    {
        return new WeaponSaveData((int) WeaponConfig.ItemType, IsOpen, ItemEXP, NoneGameLevel, HasPlayer);
    }

    public List<BallModel> UniqueBallModels ()
    {
        var balls = new List<BallModel>();
        foreach (var config in WeaponConfig.GetBalls(Level))
        {
            if (_ballRepository.AllModels.TryGetValue(config.BallType, out var ballModel))
                balls.Add(ballModel);
        }
        return balls;
    }

    public List<(BallModel model, int unlockLevel)> NextBallModels ()
    {
        var result = new List<(BallModel, int)>();
        var shown = new HashSet<BallType>();

        foreach (var config in WeaponConfig.GetBalls(Level))
            shown.Add(config.BallType);

        foreach (var (nextLevel, configs) in WeaponConfig.GetNextBallSets(Level))
        {
            foreach (var config in configs)
            {
                if (shown.Contains(config.BallType))
                    continue;

                if (_ballRepository.AllModels.TryGetValue(config.BallType, out var ballModel) == false)
                    continue;

                shown.Add(config.BallType);
                result.Add((ballModel, nextLevel));
            }
        }

        return result;
    }

    public void AddEquipmentLevel ()
    {
        foreach (var config in WeaponConfig.GetBalls(Level))
        {
            BallModel ballModel = _ballRepository.AllModels[config.BallType];
            ballModel.SetEquipmentLevel(Level);
        }
    }

    public void RemoveEquipmentLevel ()
    {
        foreach (var config in WeaponConfig.GetBalls(Level))
        {
            BallModel ballModel = _ballRepository.AllModels[config.BallType];
            ballModel.SetEquipmentLevel(0);
        }
    }
}