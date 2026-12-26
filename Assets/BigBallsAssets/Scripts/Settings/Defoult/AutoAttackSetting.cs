using VContainer;

public class AutoAttackSetting : SwitchHandler
{
    private PlayerAttackService _playerAttackService;
    private ISaveService _saveService;

    [Inject]
    public void Construct (PlayerAttackService playerAttackService, ISaveService saveService)
    {
        _playerAttackService = playerAttackService;
        _saveService = saveService;
    }

    private void Start ()
    {
        if (_saveService == null || Switch == null)
            return;

        bool saved = _saveService.GameProgress.AutoAttack;
        Switch.IsOn = saved;
        _playerAttackService?.AutoAttack(saved);
    }

    protected override void OnClick (bool isOn)
    {
        _playerAttackService.AutoAttack(isOn);

        if (_saveService != null)
        {
            _saveService.GameProgress.AutoAttack = isOn;
            _saveService.Save();
        }
    }
}