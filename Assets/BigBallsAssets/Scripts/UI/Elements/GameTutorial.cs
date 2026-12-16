using System;
using BigBalls.Infrastructure;
using BigBalls.Services;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

public class GameTutorial : PauseWindow, IPointerClickHandler
{
    [SerializeField] private RectTransform _panel;
    [SerializeField] private RectTransform _mainPanel;

    private CreateLevelState _createLevelState;

    public event Action Clicked;
    public bool IsTutorialShowed { get; private set; }

    [Inject]
    public void Construct (CreateLevelState createLevelState)
    {
        _createLevelState = createLevelState;
    }

    public override void Open ()
    {
        if (_createLevelState.LevelConfig.Level != LevelID.Level0)
            return;

        base.Open();
        _mainPanel.Disable();

        if (IsTutorialShowed == false)
        {
            _mainPanel.Enable();
            _panel.Enable();
        }
    }

    public void OnPointerClick (PointerEventData eventData)
    {
        if (IsTutorialShowed == false)
        {
            IsTutorialShowed = true;
            Close();
            Clicked?.Invoke();
        }
    }
}
