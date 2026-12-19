using System;
using System.Collections;
using BigBalls.Configs;
using BigBalls.Services;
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
        private Coroutine _shootRoutine;
        private Coroutine _handleShootRoutine;
        private WaitForSeconds _wait;
        private ICoroutineRunner _coroutineRunner;
        private IInputService _inputService;
        private SoundSpawner _soundSpawner;
        private PlayerAttackService _playerAttackService;
        private bool _canShoot = true;

        public Shooter (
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
        public void Construct (
             ICoroutineRunner coroutineRunner,
             PlayerAttackService playerAttackService,
             InputServiceAdapter inputServiceAdapter,
             SoundSpawner soundSpawner)
        {
            _playerAttackService = playerAttackService;
            _coroutineRunner = coroutineRunner;
            _inputService = inputServiceAdapter.Get();
            _soundSpawner = soundSpawner;

            _playerAttackService.AutoAttackChanged += OnAutoAttackChanged;
        }

        public void SetCannon (Cannon cannon)
        {
            _cannon = cannon;
        }

        public void Subscribe ()
        {
            _canShoot = true;
            _inputService.Attack += HandleShoot;
        }

        public void StartShoot ()
        {
            _shootRoutine = _coroutineRunner?.StartCoroutine(ShootRoutine());
        }

        public void Unsubscribe ()
        {
            if (_playerAttackService != null)
                _playerAttackService.AutoAttackChanged -= OnAutoAttackChanged;

            StopCoroutineSafe(ref _shootRoutine);
            StopCoroutineSafe(ref _handleShootRoutine);

            _canShoot = false;
            _inputService.Attack -= HandleShoot;
        }

        public void Shoot (Ball ball)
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

        private IEnumerator ShootRoutine (Ball @ball = null)
        {
            bool isShooting = false;

            while (_canShoot)
            {
                Debug.Log(1);
                if (_playerAttackService.IsAutoAttack)
                {
                    Debug.Log(2);

                    float delay = _attackDelay.CurrentValue;

                    if (_ballContainer.TryGetNextBullet(out Ball ballForShoot) && delay > 0)
                    {
                        Debug.Log(3);

                        if (isShooting == false)
                        {
                            isShooting = true;
                            StartShooted?.Invoke();
                        }

                        Shoot(ballForShoot);
                        yield return new WaitForSeconds(1f / delay);
                    }
                    else
                    {
                        if (isShooting)
                        {
                            yield return null;
                            isShooting = false;
                            StopShooted?.Invoke();
                        }
                    }
                }

                yield return null;
            }

            if (isShooting)
                StopShooted?.Invoke();
        }

        private void OnAutoAttackChanged (bool isAuto)
        {
            if (isAuto == false)
                return;

            RestartShootRoutine();
        }

        private void RestartShootRoutine ()
        {
            if (_canShoot == false)
                return;

            StopCoroutineSafe(ref _shootRoutine);
            StartShoot();
        }

        private void HandleShoot ()
        {
            if (_canShoot == false)
                return;

            if (_playerAttackService == null || _playerAttackService.IsAutoAttack)
                return;

            if (_handleShootRoutine != null)
                return;

            if (_attackDelay.CurrentValue <= 0)
                return;

            _canShoot = false;
            _handleShootRoutine = _coroutineRunner.StartCoroutine(ShootAllBalls());
        }

        private IEnumerator ShootAllBalls ()
        {
            StartShooted?.Invoke();

            for (int i = 0; i < _ballBag.MaxValue; i++)
            {
                float delay = _attackDelay.CurrentValue;

                if (_ballContainer.TryGetNextBullet(out Ball ball) && delay > 0)
                {
                    Shoot(ball);
                    yield return new WaitForSeconds(1f / _attackDelay.CurrentValue);
                }
                else
                {
                    StopShooted?.Invoke();
                    _canShoot = true;
                    _handleShootRoutine = null;
                    yield break;
                }
            }

            StopShooted?.Invoke();
            _canShoot = true;
            _handleShootRoutine = null;
        }

        private void StopCoroutineSafe (ref Coroutine coroutine)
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