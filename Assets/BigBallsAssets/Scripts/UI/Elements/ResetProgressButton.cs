using BigBalls.UI;
using UnityEngine;
using VContainer;

public class ResetProgressButton : ButtonClickHandler
{
    [SerializeField] bool _isFullReset;
    private ISaveService _saveService;

    [Inject]
    public void Construct (ISaveService saveService)
    {
        _saveService = saveService;
    }

    protected override void OnClick ()
    {
        if(_isFullReset)
            _saveService.FullResetSave();
        else
            _saveService.ResetSave();
    }


}
