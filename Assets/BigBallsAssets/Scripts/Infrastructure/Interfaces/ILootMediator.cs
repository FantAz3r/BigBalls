using System;

public interface ILootMediator
{
    event Action Collected;

    void RegisterLoot(Loot loot);
}
