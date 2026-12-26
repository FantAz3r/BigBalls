using System.Collections.Generic;
using BigBalls.Factories;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using BigBalls.Services;
using DG.Tweening;
using UnityEngine;
using VContainer;

public class Scarabey : Enemy
{
    [SerializeField] private int _maxHitCount;
    [SerializeField] private float _ballStateSpeed;
    [SerializeField] private float _ballStateDamage;
    [SerializeField] private Ball _ball;
    [SerializeField] private float _rollSpeed;
    [SerializeField] private List<float> _healthThresholds;
    [SerializeField] private Collider _collider;
    [SerializeField] private Collider _ballCollider;
    [SerializeField] private Transform _sphereModel;
    [SerializeField] private Transform _defaultModel;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _model;
    [SerializeField] private float _turnDuration = 0.3f;

    private int _currentHitCount;
    private Tween _rotationTween;
    private Stat _health;
    private int _tresholdIndex = 0;
    private IPlayerProvider _playerProvider;
    private IIdentifierService _identifierService;
    private IEntityRepository _entityRepository;
    private IObjectResolver _objectResolver;
    private Vector2 _enemyDirection;
    private Vector3 _modelPosition;
    private Quaternion _initialBallRotation;
    private bool _isRolling;

    private void OnDestroy ()
    {
        if (_health != null)
            _health.ValueChanged -= OnHealthChange;
    }

    [Inject]
    public void Construct (
        IPlayerProvider playerProvider,
        IIdentifierService identifierService,
        IUpdateService updateService,
        IEntityRepository entityRepository,
        IObjectResolverProvider objectResolverProvider)
    {
        _identifierService = identifierService;
        _playerProvider = playerProvider;
        _entityRepository = entityRepository;
        _objectResolver = objectResolverProvider.CurrentResolver;
    }

    protected override void ChildInit ()
    {
        _initialBallRotation = _ball.transform.rotation;
        _ball.transform.localPosition = Vector3.zero;
        _modelPosition = _model.transform.localPosition;
        InitBall(_ball);
        _ball.Subscribe();
        _ball.LockPosition();
        _ball.Mover.SetMovableObject(transform);
        _health = StatHolder[StatType.Health];
        _health.ValueChanged += OnHealthChange;
        EnterDefaultState();
    }

    private Ball InitBall (Ball ball)
    {
        BallModel ballModel = new BallModel(_identifierService.ID, _ball.Config);
        StatHolder statHolder = new StatHolder(ball, _ball.Config.EntityType, _ball.Config);
        statHolder.InitStats();
        Mover mover = new Mover(statHolder[StatType.MoveSpeed], transform);
        _objectResolver.Inject(mover);

        List<ISubscribable> subscribables = new List<ISubscribable>() { mover };

        HealthHandler<Ball> ballDeathHandler = new HealthHandler<Ball>(statHolder[StatType.Health], subscribables, ball);
        ballDeathHandler.Subscribe();

        var collisions = new List<ICollisionStrategy>()
        {
            new HitPlayerStrategy(),
            new ScarabCollisionStrategy()
        };

        foreach (ICollisionStrategy strategy in collisions)
            _objectResolver.Inject(strategy);

        ball.Init(ballModel.ID, ballModel, mover, collisions, ballDeathHandler);
        _entityRepository.Add(ball, statHolder, null);
        return ball;
    }

    private void OnHealthChange (IReadonlyStat stat)
    {
        if (_tresholdIndex >= _healthThresholds.Count)
            return;

        if (stat.CurrentValue <= stat.MaxValue * _healthThresholds[_tresholdIndex])
        {
            _health.ValueChanged -= OnHealthChange;
            _tresholdIndex++;
            EnterBallState();
        }
    }

    // ───────────── Состояния ─────────────

    private void EnterBallState ()
    {
        _model.SetParent(_ball.transform);
        _model.localPosition = _modelPosition;

        _ball.Enable();
        _animator.SetBool("IsBall", true);
        _enemyDirection = Mover.Direction;
        Mover.SetDirection(Vector2.zero);

        _ballCollider.enabled = true;
        _collider.enabled = false;
        _health.SetImmune(true);
        _currentHitCount = 0;
        _ball.EventHandler.Reflected += OnBallReflected;
        _ball.enabled = true;
        _defaultModel.Disable();

        // Первый "отскок" — сразу поворачиваемся к игроку и катимся
        BeginTurnToPlayer();
    }

    private void EnterDefaultState ()
    {
        _rotationTween?.Kill();
        _isRolling = false;

        _defaultModel.Enable();
        _model.SetParent(_defaultModel);
        _model.localPosition = _modelPosition;

        if (_enemyDirection != Vector2.zero)
            Mover.SetDirection(_enemyDirection);

        _animator.SetBool("IsBall", false);

        _ball.Disable();
        _ball.Mover.SetDirection(Vector2.zero);
        _ballCollider.enabled = false;
        _collider.enabled = true;
        _health.SetImmune(false);
        _health.ValueChanged += OnHealthChange;
    }

    // ───────────── Отскок от стены ─────────────

    private void OnBallReflected (IEntity useless)
    {
        if (!_isRolling && _currentHitCount == 0)
        {
            // Защита от повторного вызова до начала первого качения
        }

        // Останавливаем качение и сбрасываем кувырок по X
        _rotationTween?.Kill();
        _ball.Mover.SetDirection(Vector2.zero);
        _ball.transform.rotation = _initialBallRotation;

        if (_currentHitCount >= _maxHitCount)
        {
            _ball.EventHandler.Reflected -= OnBallReflected;
            _ball.enabled = false;
            EnterDefaultState();
            return;
        }

        _currentHitCount++;

        // Поворачиваемся к игроку и снова катимся
        BeginTurnToPlayer();
    }

    // ───────────── Поворот + качение ─────────────

    private void BeginTurnToPlayer ()
    {
        _isRolling = false;

        Vector3 playerPos = _playerProvider.Player.transform.position;
        Vector3 directionToPlayer = playerPos - transform.position;
        directionToPlayer.y = 0f;
        directionToPlayer.Normalize();

        Vector2 playerDirection2D = new Vector2(directionToPlayer.x, directionToPlayer.z);
        Quaternion targetRotation = Quaternion.LookRotation(-directionToPlayer, Vector3.up);

        _rotationTween = _ball.transform.DOLocalRotateQuaternion(targetRotation, _turnDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => StartRolling(playerDirection2D));
    }

    private void StartRolling (Vector2 playerDirection2D)
    {
        _isRolling = true;
        _ball.Mover.SetDirection(playerDirection2D);

        Vector3 currentLocalEuler = _ball.transform.localEulerAngles;

        _rotationTween = _ball.transform
            .DOLocalRotate(
                new Vector3(currentLocalEuler.x - 360f, currentLocalEuler.y, currentLocalEuler.z),
                1f,
                RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);
    }
}