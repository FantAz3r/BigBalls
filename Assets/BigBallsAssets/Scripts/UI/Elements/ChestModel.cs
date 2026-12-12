public class ChestModel
{
    private const int NonGameLevelCount = 3;

    public ChestModel(int level, ChestConfig config)
    {
        Level = level - NonGameLevelCount;
        Config = config;
    }

    public int Level { get; private set; }
    public ChestConfig Config { get; private set; }

    public int GetCardCount() => Config.BaseCardCount + Config.CardPerLevel * Level;

    public float GetRarityChance (Rarity candidateRarity) => Config.RarityChance[candidateRarity];
}