using BigBalls.Configs;
using BigBalls.Services;
using System;
using System.Collections;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

namespace BigBalls.GameplayObjects
{
    public class Shooter : ISubscribable
    {
        private const float MaxDeviationDegrees = 30f;
        private readonly IBallContainer _ballContainer;

        private Stat _accuracy;
        private Stat _ballBag;
        private Stat _attackDelay;
        private Cannon _cannon;

        private Coroutine _autoRoutine;
        private Coroutine _manualRoutine;

        private ICoroutineRunner _coroutineRunner;
        private IInputService _inputService;
        private SoundSpawner _soundSpawner;
        private PlayerAttackService _playerAttackService;

        private bool _canShoot;

        public Shooter(
            Stat ballBag,
            Stat attackSpeed,
            Stat accuracy,
            Cannon cannon,
            IBallContainer ballContainer)
        {
            _ballBag = ballBag;
            _attackDelay = attackSpeed;
            _cannon = cannon;
            _ballContainer = ballContainer;
            _accuracy = accuracy;
        }

        public event Action<Ball> Shooted;
        public event Action StartShooted;
        public event Action StopShooted;

        [Inject]
        public void Construct(
            ICoroutineRunner coroutineRunner,
            PlayerAttackService playerAttackService,
            InputServiceAdapter inputServiceAdapter,
            SoundSpawner soundSpawner)
        {
            _playerAttackService = playerAttackService;
            _coroutineRunner = coroutineRunner;
            _inputService = inputServiceAdapter.Get();
            _soundSpawner = soundSpawner;
        }

        public void SetCannon(Cannon cannon) => _cannon = cannon;

        public void Subscribe()
        {
            if (_inputService != null)
                _inputService.Attack += HandleShoot;

            if (_playerAttackService != null)
            {
                _playerAttackService.AutoAttackChanged += OnAutoAttackChanged;
            }
        }

        public void Unsubscribe()
        {
            _canShoot = false;
            if (_playerAttackService != null)
                _playerAttackService.AutoAttackChanged -= OnAutoAttackChanged;

            StopAllShooting();

            if (_inputService != null)
                _inputService.Attack -= HandleShoot;
        }

        public void StartShoot()
        {
            _canShoot = true;
            _autoRoutine = _coroutineRunner?.StartCoroutine(ShootRoutine());
        }

        public void Shoot(Ball ball)
        {
            Vector3 forward = _cannon.FirePoint.forward;

            float maxDeviation = Mathf.Lerp(MaxDeviationDegrees, 0f, _accuracy.CurrentValue / _accuracy.MaxValue);
            float spread = Random.Range(-maxDeviation, maxDeviation);

            Quaternion deviation = Quaternion.Euler(0f, spread, 0f);
            Vector3 direction = deviation * forward;

            ball.Mover.SetDirection(new Vector2(direction.x, direction.z));
            ball.transform.position = _cannon.FirePoint.position;
            ball.transform.rotation = _cannon.FirePoint.rotation * deviation;

            Shooted?.Invoke(ball);
            _soundSpawner.Spawn(SoundType.ShootBall);

            if (_cannon.Particle != null)
                _cannon.Particle.Play();
        }

        private IEnumerator ShootRoutine()
        {
            while (_canShoot)
            {
                if (_playerAttackService != null && _playerAttackService.IsAutoAttack)
                    yield return ShootCycle();
                else
                    yield return null;
            }

            StopShooted?.Invoke();
        }

        private IEnumerator ShootCycle()
        {
            float delay = _attackDelay.CurrentValue;

            if (_ballContainer.TryGetNextBullet(out Ball ball) && delay > 0)
            {
                StartShooted?.Invoke();
                Shoot(ball);
                yield return new WaitForSeconds(1f / delay);
                StopShooted?.Invoke();
            }
            else
            {
                yield return null;
            }
        }

        private void OnAutoAttackChanged(bool isAuto)
        {
            StopAllShooting();

            if (isAuto && _canShoot)
                StartAutoRoutine();
        }

        private void StartAutoRoutine()
        {
            _autoRoutine = _coroutineRunner?.StartCoroutine(ShootRoutine());
        }

        private void HandleShoot()
        {
            if (_canShoot == false)
                return;

            if (_playerAttackService == null || _playerAttackService.IsAutoAttack)
                return;

            if (_manualRoutine != null)
                return;

            if (_attackDelay.CurrentValue <= 0)
                return;

            _manualRoutine = _coroutineRunner.StartCoroutine(ShootAllBalls());
        }

        private IEnumerator ShootAllBalls()
        {
            StartShooted?.Invoke();

            for (int i = 0; i < _ballBag.MaxValue; i++)
            {
                if (!TryShootOnce(out float delay))
                    break;

                yield return new WaitForSeconds(delay);
            }

            StopShooted?.Invoke();
            _manualRoutine = null;
        }

        private bool TryShootOnce(out float delaySeconds)
        {
            delaySeconds = 0f;

            if (!_ballContainer.TryGetNextBullet(out Ball ball))
                return false;

            float delay = _attackDelay.CurrentValue;
            if (delay <= 0)
                return false;

            Shoot(ball);
            delaySeconds = 1f / delay;
            return true;
        }

        private void StopAllShooting()
        {
            StopCoroutineSafe(ref _autoRoutine);
            StopCoroutineSafe(ref _manualRoutine);
        }

        private void StopCoroutineSafe(ref Coroutine coroutine)
        {
            if (coroutine == null)
                return;

            if (_coroutineRunner is UnityEngine.Object obj && obj != null)
            {
                try
                {
                    _coroutineRunner.StopCoroutine(coroutine);
                }
                catch (MissingReferenceException)
                { }
            }

            coroutine = null;
        }
    }
}