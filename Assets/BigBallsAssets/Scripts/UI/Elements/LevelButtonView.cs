using System.Collections.Generic;
using BigBalls.Infrastructure;
using BigBalls.Saves;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

[RequireComponent(typeof(Button))]
public class LevelButtonView : MonoBehaviour
{
    [SerializeField] private Image _lockImage;
    [SerializeField] private List<Image> _stars;
    [SerializeField] private LevelButton _levelButton;
    [SerializeField] private Image _currentLevelImage;

    private Button _button;
    private ISaveService _saveService;
    private CreateLevelState _createLevelState;

    [Inject]
    public void Construct (ISaveService saveService, CreateLevelState createLevelState)
    {
        _button = _levelButton.GetComponent<Button>();
        _saveService = saveService;
        _createLevelState = createLevelState;
    }

    private void OnEnable ()
    {
        if (_saveService == null)
            return;

        var levels = _saveService.GameProgress.Levels;
        LevelID myId = _levelButton.LevelID;

        LevelSaveData currentLevel = levels.Find(l => l.LevelID == (int) myId);
        _currentLevelImage.SetActive(_createLevelState.CurrentLevel == myId);

        if (myId == LevelID.Level1 || myId == LevelID.Level0)
        {
            SetUnlocked(true);
            RenderStars(currentLevel?.Stars ?? 0);
            return;
        }

        LevelSaveData previousLevel = levels.Find(l => l.LevelID == (int) myId - 1);
        bool unlocked = previousLevel != null && previousLevel.IsComplite;
        SetUnlocked(unlocked);

        RenderStars(currentLevel?.Stars ?? 0);
    }

    private void SetUnlocked (bool unlocked)
    {
        _button.interactable = unlocked;
        _lockImage.SetActive(!unlocked);
    }

    private void RenderStars (int count)
    {
        for (int i = 0; i < count; i++)
        {
            _stars[i].Enable();
        }
    }
}
