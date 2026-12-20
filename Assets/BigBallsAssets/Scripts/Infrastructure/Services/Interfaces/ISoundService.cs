public interface ISoundService
{
    bool IsPaused { get; }
    void Add(SoundObject soundObject);
    void Remove(SoundObject soundObject);
    void PauseAll();
    void ContinueAll();
    void StopAll();
    void Mute();
    void Unmute();
}
