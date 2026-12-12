using BigBalls.UI;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class SpeedConfirmWindow : PauseWindow
{
    [SerializeField] private Button _confirmButton;
    [SerializeField] private Button _cancelButton;

    private IGameSpeedService _gameSpeedService;
    private int _pendingMultiplier;

    [Inject]
    public void Construct (IGameSpeedService gameSpeedService)
    {
        _gameSpeedService = gameSpeedService;
        _gameSpeedService.ConfirmationRequested += OnConfirmationRequested;

        if (_confirmButton)
            _confirmButton.onClick.AddListener(OnConfirmClicked);

        if (_cancelButton)
            _cancelButton.onClick.AddListener(OnCancelClicked);
    }

    private void OnDestroy ()
    {
        if (_gameSpeedService != null)
            _gameSpeedService.ConfirmationRequested -= OnConfirmationRequested;

        if (_confirmButton)
            _confirmButton.onClick.RemoveListener(OnConfirmClicked);

        if (_cancelButton)
            _cancelButton.onClick.RemoveListener(OnCancelClicked);
    }

    private void OnConfirmationRequested (int multiplier)
    {
        _pendingMultiplier = multiplier;
        Open();
    }

    private void OnConfirmClicked ()
    {
        _gameSpeedService.TryActivateSpeed(_pendingMultiplier);
        Close();
    }

    private void OnCancelClicked ()
    {
        Close();
    }
}