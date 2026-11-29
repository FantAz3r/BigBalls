using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.Services;
using UnityEngine;
using VContainer;

namespace BigBalls.GameplayObjects
{
    public class Mover : IUpdateble, ISubscribable, IMover
    {
        private IUpdateService _updateService;
        private IRaycastService _raycastService;

        private readonly LayerMask _obstacleLayerMask;
        private readonly Stat _moveSpeed;

        private Transform _target;
        private Vector3[] _raycastDirections;
        private Vector3[] _raycastPoints;
        private bool _needRaycast;
        private bool _canMove = true;

        public Transform MovableObject { get; private set; }
        public Vector2 Direction { get; private set; }

        public Mover(Stat moveSpeed, Transform movableObject, bool needRaycast = false, IEntityConfig playerConfig = null)
        {
            MovableObject = movableObject;
            _needRaycast = needRaycast;
            _moveSpeed = moveSpeed;
            _obstacleLayerMask = playerConfig?.ObstacleLayers ?? 0;
        }

        [Inject]
        public void Construct (IUpdateService updateService, IRaycastService raycastService)
        {
            _updateService = updateService;
            _raycastService = raycastService;
        }

        public void Subscribe() => _updateService.Register(this);
        public void Unsubscribe() => _updateService.Unregister(this);
        public void SetDirection(Vector2 direction)
        {
            _target = null;
            Direction = direction;
        }

        public void SetDirection(Vector3 direction)
        {
            SetDirection(new Vector2(direction.x, direction.z));
        }

        public void SetTarget(Transform target) => _target = target;

        public void SetReycastInfo(Vector3[] directions, Vector3[] points)
        {
            _raycastDirections = directions;
            _raycastPoints = points;
        }

        public void Tick()
        {
            if (_canMove)
            {
                if (_target != null)
                {
                    Vector3 dirToTarget = (_target.position - MovableObject.position);
                    dirToTarget.y = 0;

                    if (dirToTarget.sqrMagnitude > 0.001f)
                    {
                        Move(new Vector2(dirToTarget.x, dirToTarget.z).normalized);
                    }
                }
                else
                {
                    Move(Direction);
                }
            }
        }

        public Vector3 GetCurrentVelocity() => _moveSpeed.CurrentValue * Direction;

        public void AddConstantForce(Vector3 force, float duration)
        {
            throw new System.NotImplementedException();
        }

        public void AddInstantPush (Vector3 pushDirection, float force)
        {
            throw new System.NotImplementedException();
        }

        public void AddPush (Vector3 pushDirection, float force, float duration = 0.5F)
        {
            throw new System.NotImplementedException();
        }

        public void SetMovableObject (Transform transform) => MovableObject = transform;

        public void Stop () => _canMove = false;

        private void Move (Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.001f) return;

            bool hasCollision = false;
            List<Vector3> hitNormals = new();
            Vector3 moveDirection = new Vector3(direction.x, 0f, direction.y).normalized;
            float moveStep = _moveSpeed.CurrentValue * Time.deltaTime;

            if (_needRaycast)
            {
                hasCollision = _raycastService.CheckCollisions(MovableObject, _raycastDirections, _raycastPoints, 0.5f, _obstacleLayerMask, out List<Vector3> hitNormalsResult);
                hitNormals = hitNormalsResult;
            }

            if (hasCollision)
            {
                Vector3 adjustedDirection = moveDirection;

                foreach (var normal in hitNormals)
                {
                    adjustedDirection = Vector3.ProjectOnPlane(adjustedDirection, normal);
                }

                adjustedDirection = adjustedDirection.normalized;

                if (adjustedDirection.sqrMagnitude > 0.001f)
                {
                    MovableObject?.Translate(adjustedDirection * moveStep, Space.World);
                }
            }
            else
            {
                MovableObject?.Translate(moveDirection * moveStep, Space.World);
            }
        }

        public void AddModifier(MovementModifier modifier)
        {
            throw new System.NotImplementedException();
        }

        public void RemoveModifier(MovementModifier modifier)
        {
            throw new System.NotImplementedException();
        }
    }
}