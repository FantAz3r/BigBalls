using System.Collections.Generic;
using System.Linq;

public class SoundService : ISoundService
{
    private readonly HashSet<SoundObject> _soundObjects = new();

    public bool IsPaused { get; private set; }

    public void Add(SoundObject soundObject) => _soundObjects.Add(soundObject);
    public void Remove(SoundObject soundObject) => _soundObjects.Remove(soundObject);

    public void PauseAll()
    {
        IsPaused = true;

        foreach (var item in _soundObjects.ToList())
            item?.PauseSound();
    }

    public void ContinueAll()
    {
        IsPaused = false;

        foreach (var item in _soundObjects.ToList())
            item?.ContinueSound();
    }

    public void StopAll()
    {
        foreach (var item in _soundObjects.ToList())
            item?.StopSound();
    }

    public void Mute()
    {
        foreach (var item in _soundObjects.ToList())
            item.AudioSource.mute = true;
    }

    public void Unmute()
    {
        foreach (var item in _soundObjects.ToList())
            item.AudioSource.mute = false;
    }
}