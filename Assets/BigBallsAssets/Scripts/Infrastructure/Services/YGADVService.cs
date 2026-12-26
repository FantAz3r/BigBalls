using System;
using System.Collections.Generic;
using BigBalls.Infrastructure;
using UnityEngine;
using YG;

namespace BigBalls.Services
{
    public class YGADVService : IADVServise
    {
        private readonly Dictionary<AdvId, float> _lastRunTimes = new();
        private readonly ISoundService _soundService;
        private readonly GameConfig _gameConfig;

        public YGADVService (ISoundService soundService, IResourceLoader resourceLoader)
        {
            _soundService = soundService;
            _gameConfig = resourceLoader.Load<GameConfig>();
        }

        public bool CanShowRewardADV (AdvId rewardID)
        {
            if (rewardID == AdvId.None)
                return false;

            if (!_lastRunTimes.TryGetValue(rewardID, out float lastRunTime))
                return true;

            float cooldown = GetCooldown(rewardID);
            return Time.time - lastRunTime >= cooldown;
        }

        public void TryShowRewardADV (AdvId rewardID, Action callback)
        {
            if (!CanShowRewardADV(rewardID))
                return;

            _lastRunTimes[rewardID] = Time.time;

            BeginAd();
            YG2.RewardedAdvShow(rewardID.ToString(), callback);
        }

        public void TryShowInterstitialADV (string nextLevel)
        {
            if (!CanShowInterstitialADV(nextLevel))
                return;

            BeginAd();
            YG2.InterstitialAdvShow();
        }

        private float GetCooldown (AdvId id)
        {
            if (_gameConfig.ADVCooldowns != null && _gameConfig.ADVCooldowns.TryGetValue(id, out int seconds))
                return seconds;

            return 0f;
        }

        private static bool CanShowInterstitialADV (string nextLevel)
        {
            return nextLevel != LevelID.MainMenu.ToString()
                && nextLevel != LevelID.None.ToString()
                && nextLevel != LevelID.LoadScene.ToString();
        }

        private void BeginAd ()
        {
            _soundService.PauseAll();
            YG2.onCloseAnyAdv -= OnCloseADV;
            YG2.onCloseAnyAdv += OnCloseADV;
        }

        private void OnCloseADV ()
        {
            _soundService.ContinueAll();
            YG2.onCloseAnyAdv -= OnCloseADV;
        }
    }
}