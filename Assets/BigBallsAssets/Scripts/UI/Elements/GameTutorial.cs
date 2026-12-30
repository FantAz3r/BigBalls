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
    [SerializeField] private RectTransform _pcControl;
    [SerializeField] private RectTransform _mobileControl;

    private CreateLevelState _createLevelState;
    private IDeviceService _deviceService;
    private ISaveService _saveService;

    public event Action Clicked;
    public bool IsTutorialShowed { get; private set; }

    [Inject]
    public void Construct (CreateLevelState createLevelState, IDeviceService deviceService, ISaveService saveService)
    {
        _createLevelState = createLevelState;
        _deviceService = deviceService;
        _saveService = saveService;
    }

    public override void Open ()
    {
        if (_createLevelState.LevelConfig.Level != LevelID.Level0)
            return;

        if (_saveService.GameProgress.TrainingLevelComplite)
            return;

        base.Open();
        _mainPanel.Disable();

        if (IsTutorialShowed == false)
        {
            _mainPanel.Enable();
            _panel.Enable();

            _pcControl.SetActive(_deviceService.IsDecktop);
            _mobileControl.SetActive(_deviceService.IsDecktop == false);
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
