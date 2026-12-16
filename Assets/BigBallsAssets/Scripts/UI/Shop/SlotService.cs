using System;
using BigBalls.Services;

public class SlotService : ISlotService, IResetble
{
    private const int BaseBallSlots = 3;
    private const int BaseArtefactSlots = 3;
    private const int MaxBallSlots = 5;
    private const int MaxArtefactSlots = 5;

    private readonly ISaveService _save;
    private readonly GlobalWallet _wallet;
    private readonly GameConfig _gameConfig;

    public SlotService (ISaveService save, GlobalWallet wallet, IResourceLoader loader)
    {
        _save = save;
        _wallet = wallet;
        _gameConfig = loader.Load<GameConfig>();
        _save.RegisterResetable(this);
    }

    public event Action<SlotCategory> SlotUnlocked;


    public int GetUnlockedCount (SlotCategory c) => BaseCount(c) + ExtraCount(c);

    public int GetMaxCount (SlotCategory c) => c == SlotCategory.Ball ? MaxBallSlots : MaxArtefactSlots;

    public bool CanBuySlot (SlotCategory c) => GetUnlockedCount(c) < GetMaxCount(c);

    public int GetSlotPrice (SlotCategory category)
    {
        int unlocked = GetUnlockedCount(category);

        return category == SlotCategory.Ball
            ? _gameConfig.BallSlotPrices[unlocked - BaseCount(category)]
            : _gameConfig.ArtefactSlotPrices[unlocked - BaseCount(category)];
    }

    public bool TryBuySlot (SlotCategory c)
    {
        if (CanBuySlot(c) == false)
            return false;

        if (_wallet.TrySpendCoins(GetSlotPrice(c)) == false)
            return false;

        if (c == SlotCategory.Ball)
            _save.GameProgress.Shop.ExtraBallSlots++;
        else 
            _save.GameProgress.Shop.ExtraArtefactSlots++;

        _save.Save();
        SlotUnlocked?.Invoke(c);
        return true;
    }

    private int BaseCount (SlotCategory c) => c == SlotCategory.Ball ? BaseBallSlots : BaseArtefactSlots;

    private int ExtraCount (SlotCategory c) => c == SlotCategory.Ball
        ? _save.GameProgress.Shop.ExtraBallSlots
        : _save.GameProgress.Shop.ExtraArtefactSlots;

    public void Reset () => SlotUnlocked = null;
}