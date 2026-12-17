using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(AudioSource))]
public class SoundTester : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;

    private void Reset ()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnValidate ()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();
    }

    /// <summary>Проиграть клип с текущими настройками AudioSource.</summary>
    [ContextMenu("Play")]
    public void Play ()
    {
        if (!TryGetSource(out AudioSource source))
            return;

        if (source.clip == null)
        {
            Debug.LogWarning($"[SoundTester] На {name} не задан AudioClip.", this);
            return;
        }

        source.Stop();
        source.Play();
    }

    /// <summary>Проиграть клип с рандомным питчем в диапазоне ±10%.</summary>
    [ContextMenu("Play Random Pitch")]
    public void PlayRandomPitch ()
    {
        if (!TryGetSource(out AudioSource source))
            return;

        if (source.clip == null)
        {
            Debug.LogWarning($"[SoundTester] На {name} не задан AudioClip.", this);
            return;
        }

        float basePitch = source.pitch;
        source.Stop();
        source.pitch = Random.Range(basePitch * 0.9f, basePitch * 1.1f);
        source.Play();
        source.pitch = basePitch; // возвращаем, чтобы не портить инспектор
    }

    /// <summary>Остановить воспроизведение.</summary>
    [ContextMenu("Stop")]
    public void Stop ()
    {
        if (!TryGetSource(out AudioSource source))
            return;

        source.Stop();
    }

    private bool TryGetSource (out AudioSource source)
    {
        source = _audioSource != null ? _audioSource : GetComponent<AudioSource>();
        if (source == null)
        {
            Debug.LogWarning($"[SoundTester] Не найден AudioSource на {name}.", this);
            return false;
        }

        return true;
    }
}