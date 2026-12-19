using BigBalls.Configs;
using BigBalls.Services;
using DG.Tweening;
using System.Collections;
using UnityEngine;
using VContainer;

namespace BigBalls.GameplayObjects
{
    public class EnemyAttacker : ISubscribable
    {
        private const float PushForce = 7f;
        private const float PushStunDuration = 0.5f;
        private const float JumpForce = 3f;
        private const float JumpTime = 0.4f;
        private const int JumpCount = 1;

        private readonly EnemyConfig _config;
        private readonly Stat _damage;
        private readonly Enemy _owner;
        private readonly EntityTrigger _entityTrigger;
        private readonly EntityCollision _entityCollision;

        private SoundSpawner _soundSpawner;
        private DebuffService _debuffService;
        private IEntityRepository _entityRepository;
        private IPlayerProvider _playerProvider;
        private IDamageService _damageService;
        private ICoroutineRunner _coroutineRunner;
        private Coroutine _jumpRoutine;
        private Sequence _attackSequence;
        private bool _canAttack;

        public EnemyAttacker(Stat damage, Enemy owner, EnemyConfig config)
        {
            _damage = damage;
            _owner = owner;
            _entityTrigger = owner.EntityTrigger;
            _entityCollision = owner.EntityCollision;
            _config = config;
        }

        [Inject]
        public void Construst(
            IPlayerProvider playerProvider,
            IDamageService damageService,
            ICoroutineRunner coroutineRunner,
            IEntityRepository entityRepository,
            SoundSpawner soundSpawner,
            DebuffService debuffService)
        {
            _coroutineRunner = coroutineRunner;
            _playerProvider = playerProvider;
            _damageService = damageService;
            _entityRepository = entityRepository;
            _soundSpawner = soundSpawner;
            _debuffService = debuffService;
        }

        public void Subscribe()
        {
            if (_entityTrigger != null)
            {
                _canAttack = true;
                _entityTrigger.WallDetected += JumpAttack;
                _entityTrigger.PlayerStayedLongEnough += JumpAttack;
            }

            if (_entityCollision != null)
                _entityCollision.PlayerCollision += CollisionAttack;
        }

        public void Unsubscribe()
        {
            if (_entityTrigger != null)
            {
                _entityTrigger.WallDetected -= JumpAttack;
                _entityTrigger.PlayerStayedLongEnough -= JumpAttack;
            }

            if (_jumpRoutine != null && _coroutineRunner is Object obj && obj != null)
            {
                try { _coroutineRunner.StopCoroutine(_jumpRoutine); }
                catch (MissingReferenceException) { }
            }

            _jumpRoutine = null;

            if (_entityCollision != null)
                _entityCollision.PlayerCollision -= CollisionAttack;
        }

        private void CollisionAttack()
        {
            _damageService.ApplyDamage(_owner, _playerProvider.Player, _damage.CurrentValue);
            _soundSpawner.Spawn(SoundType.PlayerTouchEnemy);
            PlayerKnockBack();
        }

        private void JumpAttack()
        {
            if(_canAttack)
                _jumpRoutine = _coroutineRunner.StartCoroutine(JumpAttackRoutine(_config.CanSuiside));
        }

        private IEnumerator JumpAttackRoutine(bool needSuiside)
        {
            if (_owner == null)
                yield break;

            _owner.EntityCollision?.Disable();
            _canAttack = false;

            Vector3 startPosition = _owner.transform.position;
            Vector3 playerPosition = _playerProvider.Player.transform.position;

            _attackSequence = DOTween.Sequence()
                .SetLink(_owner.gameObject, LinkBehaviour.KillOnDisable);

            _attackSequence.Append(_owner.transform.DOJump(playerPosition, JumpForce, JumpCount, JumpTime));
            _attackSequence.AppendCallback(() => ApplyMeeleDamage(needSuiside));

            if(needSuiside == false)
                _attackSequence.Append(_owner.transform.DOMove(startPosition, 0.2f).SetEase(Ease.InOutQuad));

            yield return _attackSequence.WaitForCompletion();

            if (_owner == null)
                yield break;

            _owner.EntityCollision?.Enable();
            _canAttack = true;
            _attackSequence = null;
        }

        private void ApplyMeeleDamage(bool needSuiside)
        {
            var player = _playerProvider.Player;
            _damageService.ApplyDamage(_owner, player, _damage.CurrentValue);

            if (_config.AttackSound.Clip != null)
                _soundSpawner.Spawn(_config.AttackSound);

            if (needSuiside)
                _owner.EventHandler.Suiside(_owner);
        }

        private void PlayerKnockBack()
        {
            Player player = _playerProvider.Player;

            if (player == null)
                return;

            MoverPhythics mover = _entityRepository.GetContainer(player).Get<MoverPhythics>();

            Vector3 rawDir = (_playerProvider.Player.transform.position - _owner.transform.position).normalized;
            Vector3 pushDirection = Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.z)
                ? new Vector3(Mathf.Sign(rawDir.x), 0, 0)
                : new Vector3(0, 0, Mathf.Sign(rawDir.z));

            mover.AddPush(pushDirection, PushForce);

            Debug.Log("stan");
            _debuffService.Apply(
                EffectType.Stun,
                player,
                PushStunDuration);
        }
    }
}