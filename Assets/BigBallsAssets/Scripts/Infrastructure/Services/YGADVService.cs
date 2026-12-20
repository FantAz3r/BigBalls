using System;
using System.Collections.Generic;
using BigBalls.Infrastructure;
using UnityEngine;
using YG;

namespace BigBalls.Services
{
    public class YGADVService : IADVServise
    {
        private const float CooldownSeconds = 60f;
        private readonly Dictionary<string, float> _lastRunTimes = new();
        private readonly ISoundService _soundService;

        public YGADVService(ISoundService soundService)
        {
            _soundService = soundService;
        }

        public bool CanShowRewardADV(string rewardID)
        {
            if (!_lastRunTimes.TryGetValue(rewardID, out float lastRunTime))
                return true;

            return Time.time - lastRunTime >= CooldownSeconds;
        }
        public void TryShowRewardADV(string rewardID, Action callback)
        {
            if (!CanShowRewardADV(rewardID))
                return;
            _lastRunTimes[rewardID] = Time.time;

            BeginAd();
            YG2.RewardedAdvShow(rewardID, callback);
        }

        public void TryShowInterstitialADV(string nextLevel)
        {
            if (!CanShowInterstitialADV(nextLevel)) return;
            BeginAd();
            YG2.InterstitialAdvShow();
        }

        private static bool CanShowInterstitialADV(string nextLevel)
        {
            return nextLevel != LevelID.MainMenu.ToString()
                && nextLevel != LevelID.None.ToString()
                && nextLevel != LevelID.LoadScene.ToString();
        }

        private void BeginAd()
        {
            _soundService.PauseAll();
            _soundService.Mute();
            YG2.onCloseAnyAdv -= OnCloseADV;
            YG2.onCloseAnyAdv += OnCloseADV;
        }

        private void OnCloseADV()
        {
            _soundService.ContinueAll();
            _soundService.Unmute();

            YG2.onCloseAnyAdv -= OnCloseADV;
        }
    }
}