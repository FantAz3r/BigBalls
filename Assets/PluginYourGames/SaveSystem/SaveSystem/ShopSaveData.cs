using System;
using System.Collections.Generic;

[Serializable]
public class ShopSaveData
{
    public int ExtraBallSlots;
    public int ExtraArtefactSlots;
    public int DailyAdRefreshUsed;

    public List<ShopOffer> DailyEquipmentOffers = new();
    public List<int> DailyPurchasedSlots = new();
}