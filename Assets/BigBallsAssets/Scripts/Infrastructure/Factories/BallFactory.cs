using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure.DI;
using BigBalls.Services;
using UnityEngine;
using VContainer;

namespace BigBalls.Factories
{
    public class BallFactory : IBallFactory
    {
        private readonly IObjectResolver _objectResolver;
        private readonly IEntityRepository _entityRepository;
        private readonly IPoolService _poolService;
        private readonly IIdentifierService _identifierService;
        private readonly BallRepository _ballRepository;

        public BallFactory (
            IObjectResolverProvider objectResolverProvider,
            IEntityRepository entityRepository,
            IPoolService poolService,
            IIdentifierService identifierService,
            BallRepository ballRepository)
        {
            _objectResolver = objectResolverProvider.CurrentResolver;
            _entityRepository = entityRepository;
            _poolService = poolService;
            _ballRepository = ballRepository;
            _identifierService = identifierService;
        }

        public event Action<BallModel> BallReturned;

        public Ball Create (BallConfig ballConfig, EntityType type, Transform shooter, List<ICollisionStrategy> strategies, Quaternion rotation)
        {
            BallModel model = new BallModel(_identifierService.ID, ballConfig);
            return Create(model, type, shooter, strategies, rotation);
        }

        public Ball Create (BallModel ballModel, EntityType type, Transform shooter, List<ICollisionStrategy> strategies, Quaternion rotation)
        {
            Ball ball = _poolService.Get(ballModel.BallConfig.Prefab, shooter.position + new Vector3(0, 0.5f, 0), rotation);
            Rigidbody rigidbody = ball.GetComponent<Rigidbody>();

            StatHolder statHolder = new StatHolder(ball, ballModel.BallConfig.EntityType, ballModel.BallConfig);
            statHolder.InitStats();
            MoverPhythics mover = new MoverPhythics(statHolder[StatType.MoveSpeed], ball.transform, rigidbody);
            _objectResolver.Inject(mover);

            List<ISubscribable> subscribables = new List<ISubscribable>()
            {
                mover
            };

            HealthHandler<Ball> ballDeathHandler = new HealthHandler<Ball>(statHolder[StatType.Health], subscribables, ball);
            ballDeathHandler.Subscribe();

            var collisions = new List<ICollisionStrategy>(strategies);

            foreach (var collision in collisions)
            {
                _objectResolver.Inject(collision);
            }


            if (type == EntityType.Player)
            {
                ball.EventHandler.Died += OnReturnToPlayer;
                ball.EventHandler.Returned += OnReturnToPlayer;
            }
            else
            {
                ball.EventHandler.Died += OnReturn;
                ball.EventHandler.Returned += OnReturn;
            }

            ball.Init(ballModel.ID, ballModel, mover, collisions, ballDeathHandler);
            _entityRepository.Add(ball, statHolder, null);
            return ball;
        }

        private void OnReturnToPlayer(IEntity entity)
        {
            if (entity is not Ball ball)
                return;

            OnReturn(ball);

            ball.EventHandler.Died -= OnReturnToPlayer;
            ball.EventHandler.Returned -= OnReturnToPlayer;

            BallModel projectile = ball.Model;
            BallModel ballModel = _ballRepository.AllModels[ball.Config.BallType];

            ballModel.AddItemEXP(ball.AppliedDamage);
            ball.ResetApplyedDamage();
            BallReturned?.Invoke(projectile);
        }

        private void OnReturn (IEntity entity)
        {
            if (entity is not Ball ball)
                return;

            _entityRepository.Remove(ball);
            ball.ClearCollisionStrategies();
            ball.UnsubscribeEffects();
            ball.DeathHandler.Unsubscribe();
            ball.EventHandler.Died -= OnReturn;
            ball.EventHandler.Returned -= OnReturn;
            _poolService.Release(ball);

            ball.transform.position = new Vector3(1000, 1000, 1000);
        }
    }
}