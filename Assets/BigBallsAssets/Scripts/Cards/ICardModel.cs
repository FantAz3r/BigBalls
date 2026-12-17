using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Saves;

public interface ICardModel
{
    event Action<ICardModel> Changed;
    event Action<ICardModel> Upgraded;

    int ID { get; }
    float Price { get; }
    int Level { get; }
    int MaxLevel { get; }
    int InGameLevel { get; }
    int NoneGameLevel { get; }
    int MaxInGameLevel { get; }
    int MaxNoneGameLevel { get; }

    float ItemEXP { get; }
    float EXPForNextLevel { get; }

    string Name { get; }
    string Description { get; }

    bool IsOpen { get; }
    bool HasPlayer { get; }

    CardType Type { get; }
    ItemConfig Config { get; }

    void Upgrade();
    void OpenItem();
    void AddToPlayer();
    void RemoveFromPlayer();
    bool TryUpgradeNoneGameLevel();

    void AddItemEXP(float value);
    void RemoveItemEXP(float value);
    void InitFromData(CardSaveData data);

    CardSaveData CreateSaveData();
    List<ItemStat> GetStatsText(bool isViewNextLevel);
}
