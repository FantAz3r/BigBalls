using System.Collections;
using BigBalls.GameplayObjects;
using BigBalls.Services;
using DG.Tweening;
using UnityEngine;
using Utils;
using VContainer;

public class Catapult : Enemy
{
    [Header("References")]
    [SerializeField] private Transform _launcherPivot;
    [SerializeField] private Transform _leverTransform;
    [SerializeField] private CatapultProjectile _projectilePrefab;

    [Header("Attack Mark")]
    [SerializeField] private AttackMark _attackMarkPrefab;

    [Header("Settings")]
    [SerializeField] private float _damageRange = 2f;
    [SerializeField] private float _leverStartAngle = 0f;
    [SerializeField] private float _leverEndAngle = 70f;
    [SerializeField] private float _shotTime = 0.4f;
    [SerializeField] private float _arcHeight = 5f;
    [SerializeField] private float _projectileSpeed = 5;

    [Header("Appear Animation")]
    [SerializeField] private float _appearDuration = 0.5f;
    [SerializeField] private float _appearStartScale = 0.3f;

    private IPlayerProvider _playerProvider;
    private Stat _damageStat;
    private Stat _attackSpeedStat;
    private ICoroutineRunner _coroutineRunner;
    private IPoolService _poolService;
    private Coroutine _coroutine;
    private bool _canShoot = true;

    private AttackMark _currentMark;
    private Sequence _appearSequence;

    [Inject]
    public void Construct (IPlayerProvider playerProvider, IPoolService poolService, ICoroutineRunner coroutineRunner)
    {
        _coroutineRunner = coroutineRunner;
        _poolService = poolService;
        _playerProvider = playerProvider;
    }

    protected override void ChildInit ()
    {
        _damageStat = StatHolder[StatType.Damage];
        _attackSpeedStat = StatHolder[StatType.AttackSpeed];
        _canShoot = true;

        PlayAppearAnimation();

        _appearSequence.OnComplete(() =>
        {
            if (_canShoot)
                _coroutine = _coroutineRunner.StartCoroutine(AttackLoop());
        });
    }

    private void PlayAppearAnimation ()
    {
        _appearSequence?.Kill();

        Vector3 targetScale = transform.localScale;
        transform.localScale = targetScale * _appearStartScale;

        _appearSequence = DOTween.Sequence()
            .Append(transform.DOScale(targetScale, _appearDuration).SetEase(Ease.OutBack))
            .Join(transform.DORotate(Vector3.zero, _appearDuration).SetEase(Ease.OutQuad));
    }

    private void OnDisable ()
    {
        _canShoot = false;

        if (_coroutineRunner != null && _coroutine != null)
            _coroutineRunner.StopCoroutine(_coroutine);

        _appearSequence?.Kill();
        _appearSequence = null;

        HideMark();
    }

    private IEnumerator AttackLoop ()
    {
        while (_canShoot)
        {
            float reloadTime = 1f / _attackSpeedStat.CurrentValue;
            AnimateReload(reloadTime);
            float elapsed = 0;

            while (elapsed < reloadTime)
            {
                yield return null;
                elapsed += Time.deltaTime;
            }

            PerformShot();
            AnimateShot();

            yield return new WaitForSeconds(_shotTime);
        }
    }

    private Tween AnimateReload (float duration)
    {
        _leverTransform.localRotation = Quaternion.Euler(_leverStartAngle, 0, 0);
        return _leverTransform.DOLocalRotate(new Vector3(_leverEndAngle, 0, 0), duration)
            .SetEase(Ease.Linear);
    }

    private Tween AnimateShot ()
    {
        return _leverTransform.DOLocalRotate(new Vector3(_leverStartAngle, 0, 0), _shotTime)
            .SetEase(Ease.Linear);
    }

    private void PerformShot ()
    {
        if (_playerProvider == null)
            return;

        CatapultProjectile projectile = _poolService.Get(_projectilePrefab, _launcherPivot.position, Quaternion.identity);
        projectile.OnProjectileReturned += OnProjectileReturn;
        projectile.Initialize(_damageStat.CurrentValue, _damageRange);

        Vector3 startPos = _launcherPivot.position;
        Vector3 playerPosition = _playerProvider.Player.transform.position;
        Vector3 targetPos = new Vector3(playerPosition.x, -0.6f, playerPosition.z);
        Vector3[] path = Math.CalculateParabolaPath(startPos, targetPos, _arcHeight);

        float distance = Vector3.Distance(startPos, targetPos);
        float duration = distance / _projectileSpeed;

        ShowMarkAt(targetPos);

        DOVirtual.DelayedCall(duration * 0.5f, () =>
        {
            projectile.Collider.enabled = true;
        });

        projectile.transform.DOPath(path, duration, PathType.CatmullRom)
           .SetEase(Ease.Linear)
           .OnComplete(() => HideMark());
    }

    private void ShowMarkAt (Vector3 worldPosition)
    {
        if (_attackMarkPrefab == null)
            return;

        HideMark();

        _currentMark = _poolService.Get(_attackMarkPrefab, worldPosition, Quaternion.identity);
        _currentMark.Show(worldPosition, _damageRange);
    }

    private void HideMark ()
    {
        if (_currentMark == null)
            return;

        _currentMark.Hide();
        _poolService.Release(_currentMark);
        _currentMark = null;
    }

    private void OnProjectileReturn (CatapultProjectile projectile)
    {
        projectile.OnProjectileReturned -= OnProjectileReturn;
        _poolService.Release(projectile);
    }
}