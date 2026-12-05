using System;

public interface IBoosterService
{
    event Action<int> BoosterActivated;
    event Action<int> BoosterExpired;

    bool IsActive (int multiplier);
    float RemainingSeconds (int multiplier);
    bool IsPermanentUnlocked (int multiplier);
    bool TryBuyPermanent (int multiplier, int cost);
    bool TryActivateTemporary (int multiplier, float durationSeconds);
    bool TryActivateTemporaryGroup (int[] multipliers, float durationSeconds);
}