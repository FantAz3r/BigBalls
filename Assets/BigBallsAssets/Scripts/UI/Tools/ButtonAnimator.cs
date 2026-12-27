using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

[RequireComponent(typeof(Image), typeof(CanvasGroup), typeof(Button))]
public class ButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private bool _useSound = true;
    [SerializeField] private ButtonStateSettings _normal;
    [SerializeField] private ButtonStateSettings _highlighted;
    [SerializeField] private ButtonStateSettings _pressed;
    [SerializeField] private ButtonStateSettings _disabled;

    private Button _button;
    private Image _targetImage;
    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;
    private RectTransformSnapshot _originRect;
    private CanvasGroupSnapshot _originCanvasGroup;
    private SoundSpawner _soundSpawner;

    private Sprite _originSprite;
    private Color _originColor;

    private ButtonState _currentState;
    private Dictionary<ButtonState, Tween> _stateToNormal;
    private Dictionary<ButtonState, Tween> _stateToHighlighted;
    private Dictionary<ButtonState, Tween> _stateToPressed;
    private Dictionary<ButtonState, Tween> _stateToDisabled;

    private CachedSettings _cachedNormal;
    private CachedSettings _cachedHighlighted;
    private CachedSettings _cachedPressed;
    private CachedSettings _cachedDisabled;

    private bool _isInitialized;
    private bool _isPointerOver;
    private bool _dirty;

    private struct CachedSettings
    {
        public Sprite Sprite;
        public Color Color;
        public bool OverrideSprite;
        public bool OverrideColor;
        public float Duration;
        public Ease Ease;
        public float Delay;
        public bool EnabledPositionChange;
        public bool EnabledCanvasGroupChange;
        public bool InteractableWhenPlay;
        public bool BlockRaycastWhenPlay;
        public bool IgnoreParentGroupWhenPlay;
        public bool UseScale;
        public Vector3 TargetScale;
        public bool UsePosition;
        public Vector2 AnchoredOffset;
        public bool UseRotation;
        public Vector3 TargetRotation;
        public bool UseFade;
        public float TargetAlpha;

        public CachedSettings(ButtonStateSettings settings)
        {
            Sprite = settings.Sprite;
            Color = settings.Color;
            OverrideSprite = settings.OverrideSprite;
            OverrideColor = settings.OverrideColor;

            DotweenAnimationSettings anim = settings.AnimationSettings;
            Duration = anim.Duration;
            Ease = anim.Ease;
            Delay = anim.Delay;
            EnabledPositionChange = anim.EnabledPositionChange;
            EnabledCanvasGroupChange = anim.EnabledCanvasGroupChange;
            InteractableWhenPlay = anim.InteractableWhenPlay;
            BlockRaycastWhenPlay = anim.BlockRaycastWhenPlay;
            IgnoreParentGroupWhenPlay = anim.IgnoreParentGroupWhenPlay;

            UseScale = anim.TryGetTargetScale(out Vector3 scale);
            TargetScale = scale;

            UsePosition = anim.TryGetAnchoredOffset(out Vector2 offset);
            AnchoredOffset = offset;

            UseRotation = anim.TryGetTargetRotation(out Vector3 rotation);
            TargetRotation = rotation;

            UseFade = anim.TryGetTargetAlpha(out float alpha);
            TargetAlpha = alpha;
        }

        public bool IsEqual(ButtonStateSettings settings)
        {
            if (settings == null)
                return false;
            if (settings.Sprite != Sprite)
                return false;
            if (settings.Color != Color)
                return false;
            if (settings.OverrideSprite != OverrideSprite)
                return false;
            if (settings.OverrideColor != OverrideColor)
                return false;

            DotweenAnimationSettings anim = settings.AnimationSettings;
            if (anim.Duration != Duration)
                return false;
            if (anim.Ease != Ease)
                return false;
            if (anim.Delay != Delay)
                return false;
            if (anim.EnabledPositionChange != EnabledPositionChange)
                return false;
            if (anim.EnabledCanvasGroupChange != EnabledCanvasGroupChange)
                return false;
            if (anim.InteractableWhenPlay != InteractableWhenPlay)
                return false;
            if (anim.BlockRaycastWhenPlay != BlockRaycastWhenPlay)
                return false;
            if (anim.IgnoreParentGroupWhenPlay != IgnoreParentGroupWhenPlay)
                return false;

            if (anim.TryGetTargetScale(out Vector3 scale) != UseScale)
                return false;
            if (UseScale && scale != TargetScale)
                return false;

            if (anim.TryGetAnchoredOffset(out Vector2 offset) != UsePosition)
                return false;
            if (UsePosition && offset != AnchoredOffset)
                return false;

            if (anim.TryGetTargetRotation(out Vector3 rotation) != UseRotation)
                return false;
            if (UseRotation && rotation != TargetRotation)
                return false;

            if (anim.TryGetTargetAlpha(out float alpha) != UseFade)
                return false;
            if (UseFade && !Mathf.Approximately(alpha, TargetAlpha))
                return false;

            return true;
        }

        public void Update(ButtonStateSettings settings)
        {
            Sprite = settings.Sprite;
            Color = settings.Color;
            OverrideSprite = settings.OverrideSprite;
            OverrideColor = settings.OverrideColor;

            DotweenAnimationSettings anim = settings.AnimationSettings;
            Duration = anim.Duration;
            Ease = anim.Ease;
            Delay = anim.Delay;
            EnabledPositionChange = anim.EnabledPositionChange;
            EnabledCanvasGroupChange = anim.EnabledCanvasGroupChange;
            InteractableWhenPlay = anim.InteractableWhenPlay;
            BlockRaycastWhenPlay = anim.BlockRaycastWhenPlay;
            IgnoreParentGroupWhenPlay = anim.IgnoreParentGroupWhenPlay;

            UseScale = anim.TryGetTargetScale(out Vector3 scale);
            TargetScale = scale;

            UsePosition = anim.TryGetAnchoredOffset(out Vector2 offset);
            AnchoredOffset = offset;

            UseRotation = anim.TryGetTargetRotation(out Vector3 rotation);
            TargetRotation = rotation;

            UseFade = anim.TryGetTargetAlpha(out float alpha);
            TargetAlpha = alpha;
        }
    }

    [Inject]
    public void Construct(SoundSpawner soundSpawner)
    {
        _soundSpawner = soundSpawner;
        _button = GetComponent<Button>();
        _targetImage = GetComponent<Image>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
        _originRect = new RectTransformSnapshot(_rectTransform);
        _originCanvasGroup = new CanvasGroupSnapshot(_canvasGroup);
        _originSprite = _targetImage.sprite;
        _originColor = _targetImage.color;
    }

    private void Start()
    {
        InitializeAnimations();
        _isInitialized = true;
    }

    private void OnValidate()
    {
        _dirty = true;
    }

    private void Update()
    {
        if (!Application.isPlaying || !_isInitialized)
            return;

        if (_dirty)
        {
            _dirty = false;
            CheckAndUpdateAnimations();
            return;
        }

        if (!HasAnyChanged())
            return;

        CheckAndUpdateAnimations();
    }

    private bool HasAnyChanged()
    {
        return !_cachedNormal.IsEqual(_normal)
            || !_cachedHighlighted.IsEqual(_highlighted)
            || !_cachedPressed.IsEqual(_pressed)
            || !_cachedDisabled.IsEqual(_disabled);
    }

    private void OnEnable()
    {
        _isPointerOver = false;

        if (_button.interactable == false)
        {
            TrySetState(ButtonState.Disabled, instant: true);
        }
        else
        {
            TrySetState(ResolveBaseState(), instant: true);
        }
    }

    private void OnDisable()
    {
        _isPointerOver = false;
        TrySetState(ButtonState.Normal, instant: true);
    }

    private void OnDestroy()
    {
        KillTwinsMap(_stateToNormal);
        KillTwinsMap(_stateToHighlighted);
        KillTwinsMap(_stateToPressed);
        KillTwinsMap(_stateToDisabled);

        _stateToNormal?.Clear();
        _stateToHighlighted?.Clear();
        _stateToPressed?.Clear();
        _stateToDisabled?.Clear();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isPointerOver = true;

        if (!IsInteractable())
        {
            TrySetState(ButtonState.Disabled);
            return;
        }

        TrySetState(ButtonState.Highlighted);

        if (_useSound)
            _soundSpawner.Spawn(SoundType.ButtonSelected);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isPointerOver = false;

        if (!IsInteractable())
        {
            TrySetState(ButtonState.Disabled);
            return;
        }
        TrySetState(ButtonState.Normal);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!IsInteractable())
        {
            TrySetState(ButtonState.Disabled);
            return;
        }

        SetState(ButtonState.Pressed);

        if (_useSound)
            _soundSpawner.Spawn(SoundType.ButtonClick);
    }

    private void InitializeAnimations()
    {
        _stateToNormal = ConstructTweenMap(ButtonState.Normal);
        _stateToHighlighted = ConstructTweenMap(ButtonState.Highlighted);
        _stateToPressed = ConstructTweenMap(ButtonState.Pressed, OnPressedComplete);
        _stateToDisabled = ConstructTweenMap(ButtonState.Disabled);

        SetState(ResolveBaseState(), instant: true);

        _cachedNormal = new CachedSettings(_normal);
        _cachedHighlighted = new CachedSettings(_highlighted);
        _cachedPressed = new CachedSettings(_pressed);
        _cachedDisabled = new CachedSettings(_disabled);
    }

    private void CheckAndUpdateAnimations()
    {
        bool needUpdate = false;
        ButtonState changedState = ButtonState.None;

        if (UpdateCachedSettings(ButtonState.Normal))
        {
            needUpdate = true;
            changedState = ButtonState.Normal;
        }

        if (UpdateCachedSettings(ButtonState.Highlighted))
        {
            needUpdate = true;
            changedState = ButtonState.Highlighted;
        }

        if (UpdateCachedSettings(ButtonState.Pressed))
        {
            needUpdate = true;
            changedState = ButtonState.Pressed;
        }

        if (UpdateCachedSettings(ButtonState.Disabled))
        {
            needUpdate = true;
            changedState = ButtonState.Disabled;
        }

        if (!needUpdate)
            return;

        if (_currentState != ButtonState.None && _currentState == changedState)
        {
            Tween current = GetStateAnimation(_currentState);
            if (current != null)
            {
                current.Rewind();
                current.Restart();
            }
        }
        else if (_currentState != ButtonState.None)
        {
        }
    }

    private bool UpdateCachedSettings(ButtonState state)
    {
        ButtonStateSettings to = GetSettingsFor(state);
        CachedSettings cachedSettings = GetCachedSettingsFor(state);

        if (cachedSettings.IsEqual(to))
        {
            return false;
        }

        cachedSettings.Update(to);

        RebuildAnimation(ButtonState.Normal, state);
        RebuildAnimation(ButtonState.Highlighted, state);
        RebuildAnimation(ButtonState.Pressed, state);
        RebuildAnimation(ButtonState.Disabled, state);

        return true;
    }

    private void RebuildAnimation(ButtonState from, ButtonState to)
    {
        Dictionary<ButtonState, Tween> map = to switch
        {
            ButtonState.Normal => _stateToNormal,
            ButtonState.Highlighted => _stateToHighlighted,
            ButtonState.Pressed => _stateToPressed,
            ButtonState.Disabled => _stateToDisabled,
            _ => _stateToNormal,
        };

        Tween tween = map[from];
        ButtonStateSettings fromSettings = GetSettingsFor(from);
        ButtonStateSettings toSettings = GetSettingsFor(to);

        tween?.Kill();

        if (from == ButtonState.Pressed)
            tween = ConstructTween(fromSettings, toSettings, OnPressedComplete);
        else
            tween = ConstructTween(fromSettings, toSettings);

        map[from] = tween;
    }

    private void TrySetState(ButtonState newState, bool instant = false)
    {
        if (newState == _currentState)
            return;

        Tween currentAnimation = GetStateAnimation(_currentState);

        if (currentAnimation != null && currentAnimation.IsComplete() == false && _currentState == ButtonState.Pressed)
        {
            return;
        }

        SetState(newState, instant);
    }

    private void SetState(ButtonState newState, bool instant = false)
    {
        Tween currentAnimation = GetStateAnimation(_currentState);

        if (currentAnimation != null && !currentAnimation.IsComplete())
        {
            if (_currentState == ButtonState.Pressed || instant)
                currentAnimation.Complete();
            else
                currentAnimation.Pause();
        }

        _currentState = newState;
        currentAnimation = GetStateAnimation(_currentState);
        currentAnimation?.Restart();

        if (instant && currentAnimation != null)
            currentAnimation.Complete(withCallbacks: true);
    }

    private Dictionary<ButtonState, Tween> ConstructTweenMap(ButtonState state, Action onComplete = null)
    {
        Dictionary<ButtonState, Tween> map = new(8);
        ButtonStateSettings targetSettings = GetSettingsFor(state);

        map[ButtonState.Normal] = ConstructTween(GetSettingsFor(ButtonState.Normal), targetSettings, onComplete);
        map[ButtonState.None] = map[ButtonState.Normal];
        map[ButtonState.Highlighted] = ConstructTween(GetSettingsFor(ButtonState.Highlighted), targetSettings, onComplete);
        map[ButtonState.Pressed] = ConstructTween(GetSettingsFor(ButtonState.Pressed), targetSettings, onComplete);
        map[ButtonState.Disabled] = ConstructTween(GetSettingsFor(ButtonState.Disabled), targetSettings, onComplete);

        return map;
    }

    private Tween ConstructTween(ButtonStateSettings from, ButtonStateSettings to, Action onComplete = null)
    {
        Sequence sequence = DOTween.Sequence();

        Vector3 fromScale = from.AnimationSettings.TryGetTargetScale(out Vector3 scale) ? scale : _originRect.Scale;
        Vector2 fromAnchoredOffset = from.AnimationSettings.TryGetAnchoredOffset(out Vector2 offset) ? offset : Vector2.zero;
        Vector3 fromRotation = from.AnimationSettings.TryGetTargetRotation(out Vector3 rotation) ? rotation : _originRect.Rotation;
        float fromAlpha = from.AnimationSettings.TryGetTargetAlpha(out float alpha) ? alpha : _originCanvasGroup.Alpha;

        Vector3 targetScale = to.AnimationSettings.TryGetTargetScale(out scale) ? scale : _originRect.Scale;
        Vector2 anchoredOffset = to.AnimationSettings.TryGetAnchoredOffset(out offset) ? offset : Vector2.zero;
        Vector3 targetRotation = to.AnimationSettings.TryGetTargetRotation(out rotation) ? rotation : _originRect.Rotation;
        float targetAlpha = to.AnimationSettings.TryGetTargetAlpha(out alpha) ? alpha : _originCanvasGroup.Alpha;

        Sprite targetSprite = to.ResolveSprite(_originSprite);
        Color fromColor = from.ResolveColor(_originColor);
        Color targetColor = to.ResolveColor(_originColor);

        float duration = to.AnimationSettings.Duration;
        Ease ease = to.AnimationSettings.Ease;
        float delay = to.AnimationSettings.Delay;

        sequence.Append(_rectTransform.DOScale(targetScale, duration).From(fromScale).SetEase(ease));

        if (to.AnimationSettings.EnabledPositionChange)
            sequence.Join(_rectTransform.DOAnchorPos(_originRect.AnchoredPosition + anchoredOffset, duration).From(_originRect.AnchoredPosition + fromAnchoredOffset).SetEase(ease));

        sequence.Join(_rectTransform.DORotate(targetRotation, duration).From(fromRotation).SetEase(ease));

        if (to.AnimationSettings.EnabledCanvasGroupChange)
            sequence.Join(_canvasGroup.DOFade(targetAlpha, duration).From(fromAlpha).SetEase(ease));

        if (_targetImage != null)
            sequence.Join(_targetImage.DOColor(targetColor, duration).From(fromColor).SetEase(ease));

        sequence.SetDelay(delay)
            .SetAutoKill(false)
            .SetUpdate(true)
            .OnPlay(() =>
            {
                if (to.AnimationSettings.EnabledCanvasGroupChange)
                {
                    _canvasGroup.interactable = to.AnimationSettings.InteractableWhenPlay;
                    _canvasGroup.blocksRaycasts = to.AnimationSettings.BlockRaycastWhenPlay;
                    _canvasGroup.ignoreParentGroups = to.AnimationSettings.IgnoreParentGroupWhenPlay;
                }
            })
            .OnComplete(() =>
            {
                if (_targetImage != null)
                {
                    _targetImage.sprite = targetSprite;
                }

                if (to.AnimationSettings.EnabledCanvasGroupChange)
                {
                    _canvasGroup.interactable = _originCanvasGroup.Interactable;
                    _canvasGroup.blocksRaycasts = _originCanvasGroup.BlocksRaycasts;
                    _canvasGroup.ignoreParentGroups = _originCanvasGroup.IgnoreParentGroups;
                }

                onComplete?.Invoke();
            });

        sequence.Rewind();

        return sequence;
    }

    private void KillTwinsMap(Dictionary<ButtonState, Tween> map)
    {
        if (map == null)
        {
            return;
        }

        foreach (Tween tween in map.Values)
        {
            tween?.Kill();
        }
    }

    private void OnPressedComplete()
    {
        TrySetState(ResolveBaseState());
    }

    private ButtonState ResolveBaseState()
    {
        if (!IsInteractable())
            return ButtonState.Disabled;

        return _isPointerOver ? ButtonState.Highlighted : ButtonState.Normal;
    }

    private bool IsInteractable()
    {
        Selectable selectable = GetComponent<Selectable>();
        if (selectable != null && !selectable.interactable)
            return false;

        if (_canvasGroup != null && !_canvasGroup.interactable)
            return false;

        return true;
    }

    private Tween GetStateAnimation(ButtonState state)
    {
        return state switch
        {
            ButtonState.Normal => _stateToNormal?[_currentState],
            ButtonState.Highlighted => _stateToHighlighted?[_currentState],
            ButtonState.Pressed => _stateToPressed?[_currentState],
            ButtonState.Disabled => _stateToDisabled?[_currentState],
            _ => _stateToNormal?[_currentState],
        };
    }

    private ButtonStateSettings GetSettingsFor(ButtonState state)
    {
        return state switch
        {
            ButtonState.Normal => _normal,
            ButtonState.Highlighted => _highlighted,
            ButtonState.Pressed => _pressed,
            ButtonState.Disabled => _disabled,
            _ => _normal,
        };
    }

    private CachedSettings GetCachedSettingsFor(ButtonState state)
    {
        return state switch
        {
            ButtonState.Normal => _cachedNormal,
            ButtonState.Highlighted => _cachedHighlighted,
            ButtonState.Pressed => _cachedPressed,
            ButtonState.Disabled => _cachedDisabled,
            _ => _cachedNormal,
        };
    }

    public void RefreshAnimations()
    {
        if (!_isInitialized)
            return;

        CheckAndUpdateAnimations();
    }

    public void RefreshState()
    {
        if (!_isInitialized)
            return;

        TrySetState(ResolveBaseState());
    }

    public enum ButtonState
    {
        None = 0,
        Normal = 1,
        Highlighted = 2,
        Pressed = 3,
        Disabled = 4,
    }
}