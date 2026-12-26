using System;
using System.Linq;

public class BoosterService : IBoosterService
{
    private readonly GlobalWallet _wallet;
    private readonly ISaveService _save;

    public BoosterService (GlobalWallet wallet, ISaveService save)
    {
        _wallet = wallet;
        _save = save;
    }

    public event Action<int> BoosterActivated;
    public event Action<int> BoosterExpired;

    public bool IsPermanentUnlocked (int multiplier) => multiplier switch
    {
        2 => _save.GameProgress.X2Unlocked,
        3 => _save.GameProgress.X3Unlocked,
        _ => false
    };

    public bool TryBuyPermanent (int multiplier, int cost)
    {
        if (IsPermanentUnlocked(multiplier))
            return false;

        if (_wallet.TrySpendCoins(cost) == false)
            return false;

        switch (multiplier)
        {
            case 2:
                _save.GameProgress.X2Unlocked = true;
                break;
            case 3:
                _save.GameProgress.X3Unlocked = true;
                break;
            default: return false;
        }

        _save.Save();
        BoosterActivated?.Invoke(multiplier);
        return true;
    }

    public bool TryActivateTemporary (int multiplier, float durationSeconds)
        => TryActivateTemporaryGroup(new[] { multiplier }, durationSeconds);

    public bool TryActivateTemporaryGroup (int[] multipliers, float durationSeconds)
    {
        if (multipliers == null || multipliers.Length == 0)
            return false;

        CleanupExpired();

        long nowTicks = DateTime.UtcNow.Ticks;

        if (multipliers.All(IsPermanentUnlocked))
            return false;

        if (HasConflictingActiveBooster(multipliers, nowTicks))
            return false;

        long addTicks = TimeSpan.FromSeconds(durationSeconds).Ticks;

        foreach (var m in multipliers)
        {
            if (IsPermanentUnlocked(m))
                continue;

            ExtendOrAdd(m, nowTicks, addTicks);
            BoosterActivated?.Invoke(m);
        }

        _save.Save();
        return true;
    }

    public bool IsActive (int multiplier)
    {
        if (IsPermanentUnlocked(multiplier))
            return true;

        // Чистим протухшие, чтобы IsActive и события были согласованы.
        CleanupExpired();
        return GetTempRemaining(multiplier) > 0f;
    }

    public float RemainingSeconds (int multiplier)
    {
        if (IsPermanentUnlocked(multiplier))
            return float.PositiveInfinity;

        CleanupExpired();
        return GetTempRemaining(multiplier);
    }

    private float GetTempRemaining (int multiplier)
    {
        var entry = FindActive(multiplier);
        if (entry == null) return 0f;

        long diff = entry.ExpiresAtUtcTicks - DateTime.UtcNow.Ticks;
        return diff > 0 ? (float) TimeSpan.FromTicks(diff).TotalSeconds : 0f;
    }

    private BoosterSaveEntry FindActive (int multiplier)
        => _save.GameProgress.ActiveBoosters.FirstOrDefault(b => b.Multiplier == multiplier);

    private bool HasConflictingActiveBooster (int[] multipliers, long nowTicks)
    {
        return _save.GameProgress.ActiveBoosters.Any(b =>
            b.ExpiresAtUtcTicks > nowTicks && multipliers.Contains(b.Multiplier) == false);
    }

    private void ExtendOrAdd (int multiplier, long nowTicks, long addTicks)
    {
        var entry = FindActive(multiplier);

        if (entry == null)
        {
            _save.GameProgress.ActiveBoosters.Add(new BoosterSaveEntry
            {
                Multiplier = multiplier,
                ExpiresAtUtcTicks = nowTicks + addTicks
            });
        }
        else
        {
            long start = Math.Max(entry.ExpiresAtUtcTicks, nowTicks);
            entry.ExpiresAtUtcTicks = start + addTicks;
        }
    }

    private void CleanupExpired ()
    {
        long nowTicks = DateTime.UtcNow.Ticks;
        var expired = _save.GameProgress.ActiveBoosters
            .Where(booster => booster.ExpiresAtUtcTicks <= nowTicks)
            .ToList();

        if (expired.Count == 0)
            return;

        foreach (var item in expired)
            _save.GameProgress.ActiveBoosters.Remove(item);

        _save.Save();

        foreach (var item in expired)
            BoosterExpired?.Invoke(item.Multiplier);
    }
}