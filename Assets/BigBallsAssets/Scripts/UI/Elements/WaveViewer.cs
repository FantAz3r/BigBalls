using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace BigBalls.UI
{
    public class WaveViewer : WindowBase
    {
        private readonly List<float> _waveDurationsAccumulated = new();
        private readonly List<WaveFlag> _flags = new();

        [SerializeField] private RectTransform _flagsContainer;
        [SerializeField] private WaveFlag _flagPrefab;
        [SerializeField] private Sprite _bossImage;

        [SerializeField] private Slider _waveSlider;
        [SerializeField] private Image _sliderHandle;
        [SerializeField] private Image _sliderFill;

        [SerializeField] private Color _waveColor;
        [SerializeField] private Color _healthColor;

        [Header("Boss Settings")]
        [SerializeField] private float _bossHealthAnimationDuration = 0.3f;

        private List<Wave> _waves;
        private float _totalDuration;
        private LevelTimeline _levelTimeline;
        private LevelConfig _levelConfig;
        private Stat _bossHealth;

        private Tween _sliderTween;
        private bool _isBossMode = false;

        private void OnEnable()
        {
            if (_levelTimeline != null)
            {
                _levelTimeline.TimeElapsed += View;
                _levelTimeline.NewWaveStarted += OnNewWaveStarted;
            }

            if (_bossHealth != null)
            {
                _bossHealth.ValueChanged += OnBossHealthChanged;
            }
        }

        private void OnDisable()
        {
            if (_levelTimeline != null)
            {
                _levelTimeline.TimeElapsed -= View;
                _levelTimeline.NewWaveStarted -= OnNewWaveStarted;
            }

            if (_bossHealth != null)
            {
                _bossHealth.ValueChanged -= OnBossHealthChanged;
            }

            _sliderTween?.Kill();
        }

        [Inject]
        public void Construct(LevelTimeline levelTimeline)
        {
            _levelTimeline = levelTimeline;
        }

        public void StartView(LevelConfig levelConfig)
        {
            _levelConfig = levelConfig;
            _waves = levelConfig.Waves;

            _isBossMode = false;

            if (_sliderFill != null)
            {
                _sliderFill.color = _waveColor;
            }

            if (_waves == null || _waves.Count == 0)
                throw new ArgumentNullException();

            _totalDuration = levelConfig.GetLevelTime();

            _waveDurationsAccumulated.Clear();
            for (int i = 0; i < _waves.Count - 1; i++)
            {
                _waveDurationsAccumulated.Add(levelConfig.GetWaveTime(i));
            }

            _waveSlider.minValue = 0;
            _waveSlider.value = 0;
            _waveSlider.maxValue = _totalDuration;

            _flagsContainer.Enable();

            DrawFlags();
        }

        public void SetBossHealth(Stat health)
        {
            _bossHealth = health;
            _bossHealth.ValueChanged += OnBossHealthChanged;
            SwitchToBossMode();
        }

        private void OnBossHealthChanged(IReadonlyStat stat)
        {
            if (_isBossMode == false)
                return;

            _sliderTween?.Kill();
            _sliderTween = _waveSlider
                .DOValue(stat.CurrentValue, _bossHealthAnimationDuration)
                .SetEase(Ease.OutQuad);
        }

        private void SwitchToBossMode()
        {
            _sliderFill.color = _healthColor;
            _isBossMode = true;
            _sliderHandle.sprite = _bossImage;
            _flagsContainer.SetActive(false);

            _waveSlider.minValue = 0;
            _waveSlider.maxValue = _bossHealth.MaxValue;
            _waveSlider.value = _bossHealth.CurrentValue;
        }

        private void DrawFlags()
        {
            foreach (Transform child in _flagsContainer)
            {
                Destroy(child.gameObject);
            }

            _flags.Clear();
            int flagCount = _levelConfig.GetBossCount();

            for (int i = 0; i < flagCount; i++)
            {
                WaveFlag flag = Instantiate(_flagPrefab, _flagsContainer);

                if (flag.TryGetComponent<LayoutElement>(out var layoutElement))
                    layoutElement.flexibleHeight = _levelConfig.GetWaveTime(i);

                if (i == flagCount - 1 && _levelConfig.LevelBoss != null)
                {
                    flag.EnableBossImage();
                }

                _flags.Add(flag);
            }
        }

        private void OnNewWaveStarted(int waveNumber)
        {
            if (_isBossMode)
                return;

            if (waveNumber <= 0 || waveNumber > _flags.Count)
                return;

            _flags[waveNumber - 1].ActivateEffect();
        }

        private void View(float time)
        {
            if (_isBossMode)
                return;

            if (_totalDuration == 0)
                return;

            if (time == _totalDuration)
                _flags[^1].ActivateEffect();

            if (time < _totalDuration)
            {
                _waveSlider.value = time;
            }
            else
            {
                _waveSlider.value = _totalDuration;
            }
        }
    }
}