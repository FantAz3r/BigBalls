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
    [field: SerializeField] public AudioSource AudioSource { get; private set; }

    private AudioClip _audioClip;
    private Coroutine _coroutine;
    private ICoroutineRunner _coroutineRunner;
    private bool _isPaused;

    public event Action<SoundObject> Ended;

    [Inject]
    public void Construct (ICoroutineRunner coroutineRunner)
    {
        _coroutineRunner = coroutineRunner;
    }

    public void PlayAndDisable (AudioClip clip, float volume, float pitch, bool isNeedRandomPitch = false)
    {
        _audioClip = clip;
        AudioSource.mute = false;
        AudioSource.clip = _audioClip;
        AudioSource.volume = volume;
        float randomPitch = UnityEngine.Random.Range(pitch * MinDeviation, pitch * MaxDeviation);
        AudioSource.pitch = isNeedRandomPitch ? randomPitch : pitch;
        _isPaused = false;
        AudioSource.Play();
        _coroutine = _coroutineRunner.StartCoroutine(DisableOnEnd());
    }

    private void OnDestroy ()
    {
        RemoveSound();
    }

    private IEnumerator DisableOnEnd ()
    {
        while (AudioSource.isPlaying || _isPaused || AudioSource.time > 0.001f)
        {
            yield return null;
        }

        RemoveSound();
    }

    public void PauseSound ()
    {
        _isPaused = true;
        AudioSource.Pause();
    }

    public void ContinueSound ()
    {
        _isPaused = false;
        AudioSource.UnPause();
    }

    public void StopSound()
    {
        if (_coroutine != null)
        {
            _coroutineRunner.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        _isPaused = false;
        AudioSource?.Stop();
    }

    public void RemoveSound()
    {
        _coroutine = null;
        Ended?.Invoke(this);
    }
}
