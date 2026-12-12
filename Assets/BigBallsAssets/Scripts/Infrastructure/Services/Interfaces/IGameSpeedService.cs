using System;

public interface IGameSpeedService
{
    event Action<int> ConfirmationRequested;

    bool IsSpeedAvailable (int multiplier);
    void RequestSpeedChange (int multiplier);
    void TryActivateSpeed (int multiplier);
}