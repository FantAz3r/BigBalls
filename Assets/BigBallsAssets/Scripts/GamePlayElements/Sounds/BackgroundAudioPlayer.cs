using System;
using System.Collections;
using System.Collections.Generic;
using BigBalls.Services;
using UnityEngine;
using VContainer;

public class BackgroundAudioPlayer : MonoBehaviour
{
    private readonly List<SoundStruct> _levelOrder = new();

    private List<SoundStruct> _menuPlaylist = new();
    private List<SoundStruct> _gamePlaylist = new();

    private ISoundService _soundService;
    private ICoroutineRunner _coroutineRunner;
    private SoundSpawner _soundSpawner;

    private SoundObject _current;
    private Coroutine _playbackCoroutine;
    private int _currentIndex;
    private bool _isRunning;
    private bool _isPaused;
    private float _currentVolume = 1f;
    private float _currentPitch = 1f;
    private List<SoundStruct> _activePlaylist;

    public event Action<int, SoundStruct> TrackChanged;

    private bool IsPausedNow => _isPaused || (_soundService != null && _soundService.IsPaused);

    [Inject]
    public void Construct(
        ISoundService soundService,
        ICoroutineRunner coroutineRunner,
        SoundSpawner soundSpawner,
        IResourceLoader resourceLoader)
    {
        _soundService = soundService;
        _coroutineRunner = coroutineRunner;
        _soundSpawner = soundSpawner;

        GameConfig config = resourceLoader.Load<GameConfig>();
        _menuPlaylist = config.MenuBackgroundSounds;
        _gamePlaylist = config.BackgroundSounds;
    }

    public void PlayMenu() => PlayPlaylist(_menuPlaylist);

    public void PlayGame() => PlayPlaylist(_gamePlaylist);

    private void PlayPlaylist(List<SoundStruct> playlist)
    {
        if (playlist == null || playlist.Count == 0)
            return;

        StopLevel();

        _activePlaylist = playlist;

        _levelOrder.Clear();
        _levelOrder.AddRange(playlist);
        Shuffle(_levelOrder);

        _currentVolume = _levelOrder[0].Volume == 0 ? 1f : _levelOrder[0].Volume;
        _currentPitch = _levelOrder[0].Pitch == 0 ? 1f : _levelOrder[0].Pitch;
        _currentIndex = 0;
        _isRunning = true;
        _isPaused = false;

        _playbackCoroutine = _coroutineRunner.StartCoroutine(PlayLoop());
    }

    public void StopLevel()
    {
        _isRunning = false;
        _isPaused = false;

        if (_playbackCoroutine != null)
        {
            _coroutineRunner.StopCoroutine(_playbackCoroutine);
            _playbackCoroutine = null;
        }

        ReleaseCurrent();
    }

    private IEnumerator PlayLoop()
    {
        while (_isRunning)
        {
            while (_isRunning && IsPausedNow)
                yield return null;

            if (!_isRunning)
                break;

            if (_levelOrder.Count == 0)
            {
                _levelOrder.AddRange(_activePlaylist);
                Shuffle(_levelOrder);
                _currentIndex = 0;
            }

            SoundStruct track = _levelOrder[_currentIndex % _levelOrder.Count];
            _current = _soundSpawner.Spawn(track, isBackgroundSound: true);

            if (_current == null)
            {
                Advance();
                yield return null;
                continue;
            }

            _soundService.Add(_current);
            _current.AudioSource.volume = _currentVolume;
            _current.AudioSource.pitch = _currentPitch;
            TrackChanged?.Invoke(_currentIndex, track);

            if (IsPausedNow)
                _current.PauseSound();

            yield return WaitForEnd();

            ReleaseCurrent();

            if (!_isRunning)
                break;

            Advance();
        }
    }

    private IEnumerator WaitForEnd()
    {
        var audioSource = _current?.AudioSource;

        if (audioSource == null)
            yield break;

        while (_current != null && _isRunning)
        {
            if (IsPausedNow)
            {
                yield return null;
                continue;
            }

            if (!audioSource.isPlaying)
                yield break;

            yield return null;
        }
    }

    private void Advance()
    {
        _currentIndex++;

        if (_currentIndex >= _levelOrder.Count)
            _currentIndex = 0;
    }

    private void ReleaseCurrent()
    {
        if (_current == null)
            return;

        _soundService.Remove(_current);
        _current.RemoveSound();
        _current = null;
    }

    private static void Shuffle(List<SoundStruct> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}