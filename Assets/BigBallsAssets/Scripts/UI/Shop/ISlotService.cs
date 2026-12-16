using System;

public interface ISlotService
{
    event Action<SlotCategory> SlotUnlocked;
    int GetUnlockedCount (SlotCategory category);
    int GetMaxCount (SlotCategory category);
    bool CanBuySlot (SlotCategory category);
    int GetSlotPrice (SlotCategory category);
    bool TryBuySlot (SlotCategory category);
}