using System;
using Newtonsoft.Json;

[Serializable]
public class ShopOffer
{
    public int SlotIndex;
    public int Price;
    public int CardId;
    public Rarity Rarity;
    public int Amount;
    public int XpReward;
    public bool IsPurchased;

    [JsonIgnore]
    public ICardModel Card;
}