using System;
using System.Collections.Generic;
using Assets.BigBallsAssets.Scripts.Data.Settings;
using BigBalls.Services;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.BigBallsAssets.Scripts.Services
{
    [Preserve]
    public class CardViewAnimator
    {
        private readonly CardViewAnimatorSettings _settings;
        private readonly Dictionary<Transform, Tween> _tweens = new();

        public CardViewAnimator(IResourceLoader resourceLoader)
        {
            _settings = resourceLoader.Load<GameConfig>().CardViewAnimatorSettings;
        }

        public void PlayAppear(Transform card, float delay = 0f, Action callback = null)
        {
            KillTween(card);

            card.localScale = Vector3.one * _settings.AppearStartScale;

            Sequence sequence = DOTween.Sequence()
                .AppendInterval(delay)
                .Append(card.DOScale(1f, _settings.AppearDuration).SetEase(Ease.OutBack))
                .AppendCallback(() => callback?.Invoke())
                .SetUpdate(true);

            _tweens[card] = sequence;
        }

        public void PlayDisappear (Transform card, Action onComplete = null)
        {
            KillTween(card);

            bool invoked = false;

            void Fire ()
            {
                if (invoked)
                    return;

                invoked = true;
                onComplete?.Invoke();
            }

            Sequence sequence = DOTween.Sequence().SetUpdate(true)
                .Join(card.DOScale(0f, _settings.DisappearDuration).SetEase(Ease.InBack))
                .OnComplete(Fire)
                .OnKill(Fire);

            _tweens[card] = sequence;
        }

        public void PlayClickPop(Transform card)
        {
            KillTween(card);

            card.localScale = Vector3.one;
            float duration = _settings.ClickPopDuration;

            Tween tween = DOTween.Sequence()
                .Append(card.DOScale(_settings.ClickPopScale, duration).SetEase(Ease.OutQuad))
                .Append(card.DOScale(1f, duration).SetEase(Ease.InQuad))
                .SetUpdate(true);

            _tweens[card] = tween;
        }

        public void PlayHoverEnter(Transform card)
        {
            PlayScaleTween(card, _settings.HoverScale);
        }

        public void PlayHoverExit(Transform card)
        {
            PlayScaleTween(card, 1f);
        }

        public void Clear(Transform card)
        {
            KillTween(card);
            _tweens.Remove(card);
        }

        private void PlayScaleTween(Transform card, float targetScale)
        {
            KillTween(card);

            Tween tween = card.DOScale(targetScale, _settings.HoverDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);

            _tweens[card] = tween;
        }

        private void KillTween(Transform card)
        {
            if (_tweens.TryGetValue(card, out Tween tween))
            {
                tween?.Kill();
            }
        }
    }
}
