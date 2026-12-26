using System;

namespace BigBalls.Services
{
    public interface IADVServise
    {
        bool CanShowRewardADV (AdvId rewardID);
        void TryShowRewardADV (AdvId rewardID, Action callback);
        void TryShowInterstitialADV (string nextLevel);
    }
}
