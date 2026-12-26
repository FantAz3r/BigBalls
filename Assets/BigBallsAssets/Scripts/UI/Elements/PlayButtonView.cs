using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.Infrastructure;
using BigBalls.Saves;
using BigBalls.Services;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class PlayButtonView : MonoBehaviour
{
    [SerializeField] private List<Image> _stars;
    [SerializeField] private List<Image> _starsYellow;

    private ISaveService _saveService;
    private LevelData _levelData;
    private CreateLevelState _createLevelState;

    [Inject]
    public void Construct (ISaveService saveService, IResourceLoader resourceLoader, CreateLevelState createLevelState)
    {
        _saveService = saveService;
        _createLevelState = createLevelState;
        _levelData = resourceLoader.Load<LevelData>();
    }

    public void OnEnable ()
    {
        if (_saveService == null)
            return;

        var levels = _saveService.GameProgress.Levels;
        LevelConfig levelConfig = _levelData.Get(_createLevelState.CurrentLevel);
        int maxStars = levelConfig.GetBossCount();
        LevelSaveData currentLevel = levels.Find(l => l.LevelID == (int) _createLevelState.CurrentLevel);
        RenderStars(currentLevel?.Stars ?? 0, maxStars);
    }

    private void RenderStars (int count, int maxStars)
    {
        for (int i = 0; i < _stars.Count; i++)
        {
            _stars[i].SetActive(i < maxStars);
        }

        for (int i = 0; i < _starsYellow.Count; i++)
        {
            _starsYellow[i].SetActive(i < count);
        }
    }
}
