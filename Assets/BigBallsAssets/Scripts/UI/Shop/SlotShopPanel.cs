using BigBalls.Services;
using UnityEngine;
using VContainer;

public class SlotShopPanel : MonoBehaviour
{
    [SerializeField] private SlotBuyButton _ballSlotButton;
    [SerializeField] private SlotBuyButton _artefactSlotButton;

    [Inject]
    public void Construct (ISlotService slots, GlobalWallet wallet, IResourceLoader resourceLoader)
    {
        _ballSlotButton.Bind(SlotCategory.Ball, slots, wallet);
        _artefactSlotButton.Bind(SlotCategory.Artefact, slots, wallet);
    }

    public void Refresh ()
    {
        _ballSlotButton.Refresh();
        _artefactSlotButton.Refresh();
    }
}