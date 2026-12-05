using System;
using System.Collections.Generic;

[Serializable]
public class ShopSaveData
{
    public long NextRefreshUtcTicks;

    public int ExtraBallSlots;
    public int ExtraArtefactSlots;
    public int DailyAdRefreshUsed;

    public List<ShopOffer> DailyEquipmentOffers = new();
    public List<int> DailyPurchasedSlots = new();

    public List<BoosterSaveEntry> ActiveBoosters = new();
}