using System;
using System.Collections.Generic;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class BackgroundAudioPlayer : MonoBehaviour
{
    private readonly List<SoundStruct> _levelOrder = new();

    private List<SoundStruct> _menuPlaylist = new();
    private List<SoundStruct> _gamePlaylist = new();

    private SoundSpawner _soundSpawner;

    private SoundObject _current;
    private int _currentIndex;

    public event Action<int, SoundStruct> TrackChanged;

    [Inject]
    public void Construct (
        SoundSpawner soundSpawner,
        IResourceLoader resourceLoader)
    {
        _soundSpawner = soundSpawner;

        GameConfig config = resourceLoader.Load<GameConfig>();
        _menuPlaylist = config.MenuBackgroundSounds;
        _gamePlaylist = config.BackgroundSounds;
    }

    public void PlayMenu () => PlayPlaylist(_menuPlaylist);

    public void PlayGame () => PlayPlaylist(_gamePlaylist);

    private void PlayPlaylist (List<SoundStruct> playlist)
    {
        if (playlist == null || playlist.Count == 0)
            return;

        _levelOrder.Clear();
        _levelOrder.AddRange(playlist);
        Shuffle(_levelOrder);
        _currentIndex = 0;
        PlayCurrent();
    }

    private void PlayCurrent ()
    {
        if (_levelOrder.Count == 0)
            return;

        SoundStruct track = _levelOrder[_currentIndex % _levelOrder.Count];
        _current = _soundSpawner.Spawn(track, isBackgroundSound: true);

        if (_current == null)
            return;

        _current.Ended += OnTrackEnded;
        TrackChanged?.Invoke(_currentIndex, track);
    }

    private void OnTrackEnded (SoundObject soundObject)
    {
        soundObject.Ended -= OnTrackEnded;

        if (_current == soundObject)
            _current = null;

        if (_levelOrder.Count == 0)
            return;

        Advance();
        PlayCurrent();
    }

    public void StopSound ()
    {
        if (_current == null)
            return;

        SoundObject soundObject = _current;
        _current = null;
        soundObject.Ended -= OnTrackEnded;
        soundObject.RemoveSound();
    }

    private void Advance ()
    {
        _currentIndex++;

        if (_currentIndex >= _levelOrder.Count)
            _currentIndex = 0;
    }

    private static void Shuffle (List<SoundStruct> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}