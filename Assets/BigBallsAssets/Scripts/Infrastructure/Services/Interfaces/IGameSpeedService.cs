using System;

public interface IGameSpeedService
{
    event Action<int> ConfirmationRequested;
    event Action<int> SpeedChanged;

    int CurrentSpeed { get; }

    bool IsSpeedAvailable (int multiplier);
    void RequestSpeedChange (int multiplier);
    void TryActivateSpeed (int multiplier);
}