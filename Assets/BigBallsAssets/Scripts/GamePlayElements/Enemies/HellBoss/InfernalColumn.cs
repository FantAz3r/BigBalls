using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class InfernalColumn : MonoBehaviour, IEntity
{
    [SerializeField] private Transform _visual;
    [SerializeField] private Collider _damageCollider;
    [SerializeField] private AttackMark _attackMark;
    [SerializeField] private ParticleObject _healBeam;

    private InfernalBoss _boss;
    private IDamageService _damageService;
    private ICoroutineRunner _coroutineRunner;
    private LayerMask _damageMask;
    private float _fallDamage;
    private float _fallRadius;
    private float _healPerSec;
    private float _lifetime;

    private Coroutine _lifetimeRoutine;
    private bool _landed;

    public int Id { get; private set; }
    public Transform Transform => transform;
    public EntityEventHandler EventHandler { get; private set; }
    public HealthHandler<InfernalColumn> HealthHandler { get; private set; }
    public Collider TriggerCollider => _damageCollider;

    private void OnDisable ()
    {
        if (_coroutineRunner != null && _lifetimeRoutine != null)
        {
            _coroutineRunner.StopCoroutine(_lifetimeRoutine);
            _lifetimeRoutine = null;
        }

        StopHealBeam();

        _landed = false;
        _attackMark?.Hide();

        if (EventHandler != null)
            EventHandler.Died -= OnDiedInternal;
    }

    [Inject]
    public void Construct (IDamageService damageService, ICoroutineRunner coroutineRunner)
    {
        _damageService = damageService;
        _coroutineRunner = coroutineRunner;
    }

    public void Init (int id, InfernalBoss boss, StatHolder statHolder,
                      Vector3 landPoint, float startHeight,
                      float telegraphTime, float fallTime,
                      float fallDamage, float fallRadius, LayerMask damageMask,
                      float healPerSec, float lifetime,
                      HealthHandler<InfernalColumn> healthHandler)
    {
        Id = id;
        _boss = boss;
        _damageMask = damageMask;
        _fallDamage = fallDamage;
        _fallRadius = fallRadius;
        _healPerSec = healPerSec;
        _lifetime = lifetime;
        HealthHandler = healthHandler;
        EventHandler = new EntityEventHandler();
        EventHandler.Died += OnDiedInternal;

        transform.position = landPoint + Vector3.up * startHeight;
        if (_visual != null)
            _visual.gameObject.SetActive(true);
        if (_damageCollider != null)
            _damageCollider.enabled = false;

        ShowLandingMark(landPoint);
        _coroutineRunner.StartCoroutine(FallRoutine(landPoint, telegraphTime, fallTime));
    }

    private System.Collections.IEnumerator FallRoutine (Vector3 landPoint, float telegraphTime, float fallTime)
    {
        yield return new WaitForSeconds(telegraphTime);

        Vector3 start = transform.position;
        float t = 0f;

        while (t < fallTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / fallTime);
            transform.position = Vector3.Lerp(start, landPoint, k * k);
            yield return null;
        }

        transform.position = landPoint;
        Land();
    }

    private void Land ()
    {
        _landed = true;

        if (_damageCollider != null)
            _damageCollider.enabled = true;

        var hits = Physics.OverlapSphere(transform.position, _fallRadius, _damageMask);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent(out Player player))
                _damageService.ApplyDamage(player, _fallDamage);
        }

        _lifetimeRoutine = _coroutineRunner.StartCoroutine(LifetimeRoutine());
    }

    private System.Collections.IEnumerator LifetimeRoutine ()
    {
        float t = 0f;
        _attackMark?.Hide();

        if (!_landed)
            yield break;

        bool beamStarted = false;
        float healAccumulator = 0f;

        while (t < _lifetime && _landed)
        {
            t += Time.deltaTime;

            if (_boss != null && _healPerSec > 0f)
            {
                healAccumulator += _healPerSec * Time.deltaTime;

                if (!beamStarted)
                {
                    AimHealBeamAtBoss();
                    _healBeam?.Play();
                    beamStarted = true;
                }
                else
                {
                    AimHealBeamAtBoss();
                }
            }

            if (healAccumulator > 1f && _boss != null)
            {
                float healValue = healAccumulator;
                healAccumulator = 0f;
                _damageService.ApplyHeal(_boss, healValue, Color.green);
            }

            yield return null;
        }

        StopHealBeam();

        if (_landed)
            Kill();
    }

    private void StopHealBeam ()
    {
        if (_healBeam != null)
            _healBeam.Stop();
    }

    private void AimHealBeamAtBoss ()
    {
        if (_healBeam == null || _boss == null)
            return;

        Vector3 dir = _boss.transform.position - transform.position;

        if (dir.sqrMagnitude < 0.0001f)
            return;

        _healBeam.transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
    }

    private void ShowLandingMark(Vector3 landPoint)
    {
        if (_attackMark == null)
            return;

        float diameter = _fallRadius * 2f;
        _attackMark.transform.localScale = Vector3.one * diameter;
        _attackMark.Show(landPoint + Vector3.up * 0.01f);
    }

    private void Kill ()
    {
        HealthHandler.Kill();
    }

    private void OnDiedInternal (IEntity entity)
    {
        EventHandler.Died -= OnDiedInternal;

        if (_damageCollider != null)
            _damageCollider.enabled = false;

        if (_lifetimeRoutine != null)
        {
            _coroutineRunner.StopCoroutine(_lifetimeRoutine);
            _lifetimeRoutine = null;
        }

        StopHealBeam();

        _landed = false;
        _attackMark?.Hide();
    }
}