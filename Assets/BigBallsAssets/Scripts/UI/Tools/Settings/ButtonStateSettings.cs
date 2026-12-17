using System;
using UnityEngine;

[Serializable]
public class ButtonStateSettings
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private Color _color = Color.white;
    [SerializeField] private bool _overrideSprite;
    [SerializeField] private bool _overrideColor;
    [SerializeField] private DotweenAnimationSettings _animationSettings;

    public Sprite Sprite => _sprite;
    public Color Color => _color;
    public bool OverrideSprite => _overrideSprite;
    public bool OverrideColor => _overrideColor;
    public DotweenAnimationSettings AnimationSettings => _animationSettings;

    public Sprite ResolveSprite (Sprite fallback)
        => _overrideSprite && _sprite != null ? _sprite : fallback;

    public Color ResolveColor (Color fallback)
        => _overrideColor ? _color : fallback;
}