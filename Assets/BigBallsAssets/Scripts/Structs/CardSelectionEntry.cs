public readonly struct CardSelectionEntry
{
    public readonly ICardModel Model;
    public readonly int Amount;
    public readonly int GoldAmount;
    public readonly bool IsGold;
    public readonly bool IsEquipment;

    private CardSelectionEntry (ICardModel model, int amount, int goldAmount, bool isGold, bool isEquipment)
    {
        Model = model;
        Amount = amount;
        GoldAmount = goldAmount;
        IsGold = isGold;
        IsEquipment = isEquipment;
    }

    public static CardSelectionEntry Regular (ICardModel model)
        => new(model, 0, 0, isGold: false, isEquipment: false);

    public static CardSelectionEntry Equipment (ICardModel model, int amount)
        => new(model, amount, 0, isGold: false, isEquipment: true);

    public static CardSelectionEntry Gold (int amount)
        => new(null, 0, amount, isGold: true, isEquipment: false);
}