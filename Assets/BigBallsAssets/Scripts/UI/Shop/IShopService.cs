using System;
using System.Collections.Generic;

public interface IShopService
{
    event Action DailyRefreshed;
    event Action<ICardModel> OfferPurchased;
    IReadOnlyList<ICardModel> ArtefactOffers { get; }
    DateTime NextRefreshUtc { get; }
    IReadOnlyList<ShopOffer> EquipmentCards { get; }

    bool TryBuyArtefact (ICardModel offer);
    void RefreshDaily (bool force = false);
    bool TryBuyEquipment (ShopOffer offer);
    bool TryUpgradeArtefact (ICardModel offer);
    bool IsSlotPurchased (int slotIndex);
    bool TryRefreshForAd ();
    int GetRemainingAdRefreshes ();
    bool CanRefreshForAd ();
}