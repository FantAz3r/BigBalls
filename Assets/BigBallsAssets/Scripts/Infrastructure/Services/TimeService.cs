using System;
using System.Collections;
using UnityEngine;

namespace BigBalls.Services
{
    public class TimeService : IService, ITimeService
    {
        private readonly ICoroutineRunner _coroutineRunner;
        private Coroutine _slowMotionCoroutine;
        private Coroutine _delayedCoroutine;
        private float _currentTimescale = 1;

        public event Action<bool> IsPausedChanged;

        public bool IsPaused { get; private set; }

        public TimeService (ICoroutineRunner coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
        }

        public void StopGame ()
        {
            if (_slowMotionCoroutine != null)
                _coroutineRunner.StopCoroutine(_slowMotionCoroutine);

            Time.timeScale = 0;
            IsPaused = true;
            IsPausedChanged?.Invoke(IsPaused);
        }

        public void ResumeGame ()
        {
            Time.timeScale = _currentTimescale;
            IsPaused = false;
            IsPausedChanged?.Invoke(IsPaused);
        }

        public void SetTimescale (float value)
        {
            _currentTimescale = Mathf.Max(value, 0.1f);
            Time.timeScale = _currentTimescale;
            IsPaused = false;
            IsPausedChanged?.Invoke(IsPaused);
        }

        public void SmoothRecoverTimescale (float duration)
        {
            if (_slowMotionCoroutine != null)
                _coroutineRunner.StopCoroutine(_slowMotionCoroutine);

            _slowMotionCoroutine = _coroutineRunner.StartCoroutine(EditRoutine(_currentTimescale, duration));
        }

        public void SmoothEditTimescale (float targetTimescale, float duration)
        {
            if (_slowMotionCoroutine != null)
                _coroutineRunner.StopCoroutine(_slowMotionCoroutine);

            _slowMotionCoroutine = _coroutineRunner.StartCoroutine(EditRoutine(targetTimescale, duration));
        }

        public void DelayedEditTime(float targetTimescale, float delay)
        {
            if (_delayedCoroutine != null)
                _coroutineRunner.StopCoroutine(_delayedCoroutine);

            _delayedCoroutine = _coroutineRunner.StartCoroutine(DelayedEditRoutine(targetTimescale, delay));
        }

        private IEnumerator DelayedEditRoutine (float targetTimescale, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            _currentTimescale = Mathf.Max(targetTimescale, 0.1f);
            Time.timeScale = _currentTimescale;
            IsPaused = false;
            IsPausedChanged?.Invoke(IsPaused);

            _delayedCoroutine = null;
        }

        private IEnumerator EditRoutine (float targetTimeScale, float duration)
        {
            float startTimeScale = Time.timeScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                Time.timeScale = Mathf.MoveTowards(startTimeScale, targetTimeScale, elapsed / duration);
                yield return null;
            }

            if (targetTimeScale > 0)
            {
                _currentTimescale = targetTimeScale;
                IsPaused = false;
                IsPausedChanged?.Invoke(IsPaused);
            }

            Time.timeScale = targetTimeScale;
            _slowMotionCoroutine = null;
        }
    }
}