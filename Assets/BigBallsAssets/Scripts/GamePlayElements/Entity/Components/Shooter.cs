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
            if (_coroutineRunner != null && _coroutineRunner is UnityEngine.Object obj && obj != null && _shootRoutine != null)
            {
                try
                {
                    _coroutineRunner.StopCoroutine(_shootRoutine);
                }
                catch (MissingReferenceException)
                { }
            }

            _shootRoutine = null;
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
                if (_playerAttackService.IsAutoAttack)
                {
                    if (_ballContainer.TryGetNextBullet(out Ball ballForShoot))
                    {
                        if (isShooting == false)
                        {
                            isShooting = true;
                            StartShooted?.Invoke();
                        }

                        Shoot(ballForShoot);
                        yield return new WaitForSeconds(1f / _attackDelay.CurrentValue);
                    }
                    else
                    {
                        if (isShooting)
                        {
                            yield return new WaitForSeconds(1f / _attackDelay.CurrentValue);
                            isShooting = false;
                            StopShooted?.Invoke();
                        }
                        else
                        {
                            yield return new WaitForSeconds(1f / _attackDelay.CurrentValue);
                        }
                    }
                }

                yield return null;
            }

            if (isShooting)
                StopShooted?.Invoke();
        }

        private void HandleShoot ()
        {
            if (_canShoot == false)
                return;

            if (_playerAttackService == null || _playerAttackService.IsAutoAttack)
                return;

            if (_handleShootRoutine != null)
                return;

            _canShoot = false;
            _handleShootRoutine = _coroutineRunner.StartCoroutine(ShootAllBalls());
        }

        private IEnumerator ShootAllBalls ()
        {
            StartShooted?.Invoke();
            WaitForSeconds wait = new WaitForSeconds(1f / _attackDelay.CurrentValue);

            for (int i = 0; i < _ballBag.MaxValue; i++)
            {
                if (_ballContainer.TryGetNextBullet(out Ball ball))
                {
                    Shoot(ball);
                    yield return wait;
                }
                else
                {
                    yield return wait;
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
    }
}