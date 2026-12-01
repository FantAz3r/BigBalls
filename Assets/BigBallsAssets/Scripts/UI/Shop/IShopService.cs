using System;
using System.Collections.Generic;

public interface IShopService
{
    IReadOnlyList<ShopOffer> EquipmentOffers { get; }
    IReadOnlyList<ShopOffer> ArtefactOffers { get; }
    int PriceForSlot (int slotIndex);
    int MaxSlots { get; }
    int UnlockedSlots { get; }

    event Action<ShopOffer> OfferPurchased;
    event Action<int> SlotPurchased;

    void Init ();
    bool TryBuyEquipment (ShopOffer offer);
    bool TryBuyArtefact (ShopOffer offer);
    bool TryBuySlot (int slotIndex);
    void RefreshDaily ();
}