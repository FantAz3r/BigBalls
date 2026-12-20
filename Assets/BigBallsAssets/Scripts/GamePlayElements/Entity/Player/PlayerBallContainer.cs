using BigBalls.Factories;
using BigBalls.Services;
using BigBalls.StaticData;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;

namespace BigBalls.GameplayObjects
{
    public class PlayerBallContainer : IBallContainer, ISubscribable, IArtefactUser
    {
        private readonly List<BallModel> _balls = new();
        private readonly Dictionary<BallModel, Ball> _activeBalls = new();

        private readonly List<ArtefactModel> _artefacts = new();
        private readonly HashSet<BallModel> _pendingRemoval = new();

        private IBallFactory _ballFactory;
        private IIdentifierService _identifierService;
        private IPlayerProvider _playerProvider;
        private BallRepository _ballRepository;
        private SoundSpawner _soundSpawner;
        private int _currentBallCount = 0;
        private int _createdBallsCount = 0;

        public PlayerBallContainer(Stat ballCount)
        {
            BallCount = ballCount;
        }

        public event Action OnStateChanged;

        public IEnumerable<BallModel> ActiveBalls => _activeBalls.Keys;
        public int ActiveBallsCount => _activeBalls.Count;
        public IEnumerable<BallModel> Balls => _balls;

        public Stat BallCount { get; private set; }
        public int MagazineCapacity => Mathf.RoundToInt(BallCount.MaxValue);

        public IEnumerable<BallModel> MagazineBalls
        {
            get
            {
                foreach (var active in _activeBalls.Keys)
                    yield return active;

                for (int i = _balls.Count - 1; i >= 0; i--)
                    yield return _balls[i];
            }
        }

        [Inject]
        public void Construct(
            IBallFactory ballFactory,
            IIdentifierService identifierService,
            IPlayerProvider playerProvider,
            BallRepository ballRepository,
            SoundSpawner soundSpawner)
        {
            _ballRepository = ballRepository;
            _ballFactory = ballFactory;
            _identifierService = identifierService;
            _playerProvider = playerProvider;
            _soundSpawner = soundSpawner;
        }

        public void Subscribe() => _ballFactory.BallReturned += OnReturnBullet;

        public void Unsubscribe() => _ballFactory.BallReturned -= OnReturnBullet;

        public void AddEffects(ArtefactModel artefactModel) => _artefacts.Add(artefactModel);

        public void RemoveEffects(ArtefactModel artefactModel) => _artefacts.Remove(artefactModel);

        public void InitMagazine()
        {
            int target = Mathf.RoundToInt(BallCount.CurrentValue);

            while (_balls.Count + _activeBalls.Count < target)
            {
                BallModel template = _ballRepository.GetModel(BallType.Base);

                if (template == null)
                    break;

                BallModel slot = template.CloneBall(_identifierService.ID);
                _balls.Add(slot);
            }

            _currentBallCount = _balls.Count;
            _createdBallsCount = _balls.Count + _activeBalls.Count;
            OnStateChanged?.Invoke();
        }

        public bool TryGetNextBullet(out Ball ball)
        {
            ball = null;

            if (_playerProvider.Player == null)
                return false;

            if (_currentBallCount > 0 && _balls.Count > 0)
            {
                int last = _balls.Count - 1;
                BallModel source = _balls[last];
                _balls.RemoveAt(last);
                _currentBallCount--;

                BallModel projectile = source.CloneBall(_identifierService.ID);
                ball = CreateNewBall(projectile);
                OnStateChanged?.Invoke();
                return true;
            }

            if (_createdBallsCount < BallCount.CurrentValue)
            {
                BallModel template = _ballRepository.GetModel(BallType.Base);
                if (template == null)
                    return false;

                BallModel projectile = template.CloneBall(_identifierService.ID);
                ball = CreateNewBall(projectile);
                _createdBallsCount++;
                OnStateChanged?.Invoke();
                return true;
            }

            return false;
        }

        public bool AddUniqueBall(BallModel uniqueBall)
        {
            if (uniqueBall?.Config == null)
                return false;

            _balls.Add(uniqueBall);
            _currentBallCount++;
            OnStateChanged?.Invoke();

            return true;
        }

        public bool RemoveUniqueBall(BallModel ball)
        {
            if (ball == null) return false;

            if (_balls.Remove(ball))
            {
                _currentBallCount = Mathf.Max(0, _currentBallCount - 1);
                OnStateChanged?.Invoke();
                return true;
            }

            var activeClone = _activeBalls.Keys.FirstOrDefault(model =>
                ReferenceEquals(model, ball) || ReferenceEquals(model.SourceModel, ball));

            if (activeClone != null)
            {
                _activeBalls.Remove(activeClone);
                _pendingRemoval.Add(activeClone);
                _pendingRemoval.Add(ball);
                OnStateChanged?.Invoke();
                return true;
            }

            return false;
        }

        private void OnReturnBullet(BallModel projectile)
        {
            if (projectile == null)
                return;

            BallModel source = projectile.SourceModel as BallModel ?? projectile;

            if (_pendingRemoval.Remove(projectile) || _pendingRemoval.Remove(source))
                return;

            _activeBalls.Remove(projectile);
            _balls.Add(source);
            _currentBallCount++;
            OnStateChanged?.Invoke();
        }

        private Ball CreateNewBall(BallModel ballModel)
        {
            if (ballModel == null)
                throw new ArgumentNullException(nameof(ballModel));

            var ball = _ballFactory.Create(
                ballModel,
                EntityType.Player,
                _playerProvider.Player.transform,
                CreateCollisionStrategies());

            if (_artefacts.Count > 0)
                ball.AddEffects(_artefacts);

            ball.Subscribe();
            ball.EventHandler.Spawn(ball);

            _activeBalls[ballModel] = ball;
            return ball;
        }

        private List<ICollisionStrategy> CreateCollisionStrategies()
        {
            return new List<ICollisionStrategy>()
            {
                new BallCollisionStrategy(),
                new PlayerCollisionStrategy(),
                new BackWallCollisionStrategy(),
                new EnemyCollisionStrategy(),
                new ReflectCollisionStrategy()
            };
        }
    }
}