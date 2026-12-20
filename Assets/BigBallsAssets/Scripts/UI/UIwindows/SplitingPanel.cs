using BigBalls.Localization;
using BigBalls.Services;
using BigBalls.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class SplitingPanel : PauseWindow
{
    [SerializeField] private TMP_Text _mergeButtonText;
    [SerializeField] private TMP_Text _disableMergeText;
    [SerializeField] private TMP_Text _splitButtonText;
    [SerializeField] private Button _mergeButton;
    [SerializeField] private Button _splitButton;

    private IUIFactory _windowService;
    private IMergeService _mergeService;

    [field: SerializeField] public MergeWindow MergeWindow { get; private set; }
    [field: SerializeField] public RawImage BallImage { get; private set; }
    [field: SerializeField] public SplitingWindow SplitingWindow { get; private set; }
    [field: SerializeField] public RectTransform ButtonPanel { get; private set; }

    [Inject]
    public void Construct(IUIFactory windowService, IMergeService mergeService)
    {
        _windowService = windowService;
        _mergeService = mergeService;
    }

    public override void Open()
    {
        BallImage.Enable();
        ButtonPanel.SetActive(true);
        SplitingWindow.SetActive(false);
        MergeWindow.SetActive(false);
        _windowService.Get<HUD>().Close();

        base.Open();
        int mergeCount = _mergeService.GetAvailableMerges().Count;

        if (mergeCount > 0)
            _mergeButtonText.text = $"{TextLocalizator.Merge}: {mergeCount}";

        _mergeButton.interactable = mergeCount > 0;
        _mergeButtonText.SetActive(mergeCount > 0);
        _disableMergeText.SetActive(mergeCount > 0 == false);

        bool hasCard = SplitingWindow.CalculateCardsCount(out int minCount, out int maxCount, out List<ICardModel> cards);

        if (hasCard)
        {
            if (minCount == maxCount)
            {
                _splitButtonText.text = $"{TextLocalizator.Cards}: {minCount}";
            }

            _splitButtonText.text = $"{TextLocalizator.Cards}: {minCount} - {maxCount}";
        }
        else
        {
            _splitButtonText.text = $"{TextLocalizator.Gold}: {SplitingWindow.MinGoldReward} - {SplitingWindow.MaxGoldReward}";
        }
    }
}
