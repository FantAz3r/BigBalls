using System;
using BigBalls.Infrastructure;
using BigBalls.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

public class GameTutorial : PauseWindow, IPointerClickHandler
{
    [SerializeField] private RectTransform _panel;
    [SerializeField] private RectTransform _mainPanel;

    private CreateLevelState _createLevelState;
    private bool _isTutorialShowed;

    public event Action Clicked;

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

        if (_isTutorialShowed == false)
        {
            _mainPanel.Enable();
            _panel.Enable();
        }
    }

    public void OnPointerClick (PointerEventData eventData)
    {
        if (_isTutorialShowed == false)
        {
            _isTutorialShowed = true;
            Close();
        }
        else
            Clicked?.Invoke();
    }
}
