using System;
using System.Collections;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class ParticleObject : MonoBehaviour
{
    private ICoroutineRunner _coroutineRunner;
    private Coroutine _watcherCoroutine;
    private bool _stopped;
    [field: SerializeField] public ParticleSystem ParticleSystem { get; private set; }

    public event Action<ParticleObject> Returned;
    private void OnDisable () => Stop();

    [Inject]
    public void Construct (ICoroutineRunner coroutineRunner)
    {
        _coroutineRunner = coroutineRunner;
    }

    public void Play(float duration = 0)
    {
        if (ParticleSystem == null)
            return;

        if (_watcherCoroutine != null && _coroutineRunner != null)
        {
            _coroutineRunner.StopCoroutine(_watcherCoroutine);
            _watcherCoroutine = null;
        }

        _stopped = false;
        this.Enable();
        ParticleSystem.Clear(true);
        ParticleSystem.Play();
        _watcherCoroutine = _coroutineRunner.StartCoroutine(WatchForEnd(duration));
    }

    public void Stop ()
    {
        if (_stopped)
            return;

        _stopped = true;

        if (_watcherCoroutine != null && _coroutineRunner != null)
        {
            _coroutineRunner.StopCoroutine(_watcherCoroutine);
            _watcherCoroutine = null;
        }

        if (ParticleSystem != null)
            ParticleSystem.Stop();

        if (gameObject.activeSelf)
            gameObject.SetActive(false);

        Returned?.Invoke(this);
    }

    private IEnumerator WatchForEnd (float duration = 0)
    {

        if (duration == 0)
        {
            while (ParticleSystem != null && ParticleSystem.IsAlive(true))
                yield return null;
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }

        _watcherCoroutine = null;
        Stop();
    }

}