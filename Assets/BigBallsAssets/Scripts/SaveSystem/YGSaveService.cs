using System.Collections.Generic;
using BigBalls.Infrastructure;
using BigBalls.Saves;
using BigBalls.Services;
using YG;

public class YGSaveService : ISaveService
{
    private readonly HashSet<IResetble> _resetbles = new();
    private readonly ILevelLoadingService _sceneLoader;

    public GameProgress GameProgress { get; private set; } = new();

    public YGSaveService(ILevelLoadingService sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    public void RegisterResetable (IResetble resetble)
    {
        _resetbles.Add(resetble);
    }

    public void Save ()
    {
        YG2.saves.GameProgress = GameProgress;
        YG2.SaveProgress();
    }

    public void Load ()
    {
        if (YG2.saves.GameProgress != null)
            GameProgress = YG2.saves.GameProgress;
    }

    public void ResetSave ()
    {
        GameProgress.ClearProgress();
        Save();

        foreach (var resetble in _resetbles)
        {
            resetble.Reset();
        }

        _sceneLoader.Load(LevelID.Level0);
    }

    public void FullResetSave ()
    {
        GameProgress.ResetAll();
        Save();

        foreach (var resetble in _resetbles)
        {
            resetble.Reset();
        }

        _sceneLoader.Load(LevelID.Level0);
    }
}
