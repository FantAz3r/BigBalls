using System;
using BigBalls.UI;
using UnityEngine;

public class ItemUpgradeButton : ButtonClickHandler
{
    [field: SerializeField] public HighliterUI HighliterUI { get; private set; }
    private ICardModel _cardModel;

    public event Action Clicked;
    public void Init (ICardModel card) => _cardModel = card;

    protected override void OnClick ()
    {
        Clicked?.Invoke();
    }
}
