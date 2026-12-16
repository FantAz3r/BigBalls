using System;
using System.Collections;
using BigBalls.Services;
using UnityEngine;
using VContainer;

[RequireComponent(typeof(AudioSource))]
public class SoundObject : MonoBehaviour
{
    private const float MinDeviation = 0.9f;
    private const float MaxDeviation = 1.1f;

    private AudioClip _audioClip;
    private Coroutine _coroutine;
    private ISoundService _soundService;
    private ICoroutineRunner _coroutineRunner;

    public event Action<SoundObject> Ended;
    [field: SerializeField] public AudioSource AudioSource { get; private set; }


    [Inject]
    public void Construct (ISoundService soundService, ICoroutineRunner coroutineRunner)
    {
        _soundService = soundService;
        _coroutineRunner = coroutineRunner;
    }

    public void PlayAndDisable (AudioClip clip, float volume, float pitch, bool isNeedRandomPitch = false)
    {
        _audioClip = clip;
        AudioSource.clip = _audioClip;
        AudioSource.Play();
        AudioSource.volume = volume;
        float randomPitch = UnityEngine.Random.Range(pitch * MinDeviation, pitch * MaxDeviation);
        AudioSource.pitch = isNeedRandomPitch ? randomPitch : pitch;
        _coroutine = _coroutineRunner.StartCoroutine(DisableOnEnd());
    }

    private void OnDestroy ()
    {
        _soundService.Remove(this);
    }

    private IEnumerator DisableOnEnd ()
    {
        while (AudioSource.isPlaying)
        {
            yield return null;
        }

        RemoveSound();
    }

    public void PauseSound ()
    {
        if (_coroutine != null)
        {
            _coroutineRunner.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        AudioSource.Pause();
    }

    public void StopSound()
    {
        if (_coroutine != null)
        {
            _coroutineRunner.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        AudioSource.Stop();
    }

    public void ContinueSound ()
    {
        AudioSource.UnPause();
        _coroutine = _coroutineRunner.StartCoroutine(DisableOnEnd());
    }

    public void RemoveSound()
    {
        AudioSource.Stop();
        _soundService.Remove(this);
        Ended?.Invoke(this);
    }
}
