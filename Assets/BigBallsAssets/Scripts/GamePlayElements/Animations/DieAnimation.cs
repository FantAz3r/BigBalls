using System;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using DG.Tweening;
using UnityEngine;
using VContainer;

public class DieAnimation : MonoBehaviour
{
    [SerializeField] private ParticleObject _deathParticle;

    private float _jumpForce = 1.75f;
    private float _rotationAngle = 60f;
    private float _animationDuration = 0.45f;
    private float _startLocalY;

    private SoundSpawner _soundSpawner;
    private IParticleFactory _particleFactory;
    private Sequence _deathSequence;

    private Quaternion _startLocalRotation;
    private Vector3 _startLocalScale;

    [Inject]
    public void Construct (IParticleFactory particleFactory, SoundSpawner soundSpawner)
    {
        _particleFactory = particleFactory;
        _soundSpawner = soundSpawner;
    }

    private void Awake ()
    {
        _startLocalY = transform.localPosition.y;
    }

    private void OnEnable ()
    {
        transform.localPosition = new Vector3(transform.localPosition.x, _startLocalY, transform.localPosition.z);
    }

    private void OnDisable ()
    {
        _deathSequence?.Kill();
        _deathSequence = null;
    }

    public void Play (Enemy enemy, Action<Enemy> callback)
    {
        _startLocalRotation = transform.localRotation;
        _startLocalScale = transform.localScale;

        float randomSide = UnityEngine.Random.value > 0.5f ? 1f : -1f;
        float targetZRotation = _rotationAngle * randomSide;

        _deathSequence = DOTween.Sequence();
        _deathSequence.SetLink(gameObject, LinkBehaviour.KillOnDisable);

        _startLocalY = transform.localPosition.y;
        _deathSequence.Append(transform.DOLocalMoveY(_startLocalY + _jumpForce, _animationDuration / 2)
            .SetEase(Ease.OutQuad));

        _deathSequence.Join(transform.DOLocalRotate(new Vector3(0, 0, targetZRotation), _animationDuration / 2)
            .SetEase(Ease.OutQuad));

        _deathSequence.Append(transform.DOLocalMoveY(_startLocalY, _animationDuration / 2)
            .SetEase(Ease.InQuad));

        _deathSequence.Join(transform.DOScale(Vector3.zero, _animationDuration / 2)
            .SetEase(Ease.InBack));

        _deathSequence.AppendCallback(() =>
        {
            if (_deathParticle != null)
            {
                _particleFactory.Create(_deathParticle, transform.position);
            }
        });

        _deathSequence.OnComplete(() =>
        {
            RestoreVisuals();
            _soundSpawner.Spawn(enemy.Config.DieSound);
            callback?.Invoke(enemy);
            _deathSequence = null;
        });

        _deathSequence.OnKill(() =>
        {
            RestoreVisuals();
        });

        _deathSequence.Play();
    }

    private void RestoreVisuals ()
    {
        transform.localRotation = _startLocalRotation;
        transform.localScale = _startLocalScale;
    }
}