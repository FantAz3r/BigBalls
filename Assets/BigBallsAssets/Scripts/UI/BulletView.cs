using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BulletView : MonoBehaviour
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private Image _background;

    [Header("Visuals")]
    [SerializeField] private Color _baseColor = Color.white;
    [SerializeField] private Color _noBallColor = Color.black;

    [Header("Sizes")]
    [SerializeField] private float _smallSize = 6f;
    [SerializeField] private float _normalSize = 14f;
    [SerializeField] private float _uniqueSize = 22f;

    [Header("Animation")]
    [SerializeField] private float _targetScale = 1f;
    [SerializeField] private float _animationDuration = 0.2f;

    private bool _wasInMagazineLastTime = false;

    public void Setup(BallModel ballModel, bool isInMagazine)
    {
        if (ballModel == null)
        {
            _rectTransform.sizeDelta = new Vector2(_smallSize, _smallSize);
            _background.color = _noBallColor;
            return;
        }

        bool isUnique = ballModel.BallConfig.IsUnique;
        Color targetColor = isUnique ? ballModel.BallConfig.DamageColor : _baseColor;
        float size = isInMagazine ? (isUnique ? _uniqueSize : _normalSize) : _smallSize;

        _rectTransform.sizeDelta = new Vector2(size, size);

        if (isInMagazine)
        {
            _background.color = targetColor;

            if (_wasInMagazineLastTime == false || gameObject.activeSelf == false)
            {
                _rectTransform.DOKill();
                _rectTransform.localScale = Vector3.zero;
                _rectTransform.DOScale(_targetScale, _animationDuration)
                    .SetEase(Ease.OutBack);
            }
            else
            {
                if (_rectTransform.localScale.x < 0.9f)
                {
                    _rectTransform.localScale = Vector3.one * _targetScale;
                }
            }
        }
        else
        {
            _background.color = _noBallColor;
            _rectTransform.DOKill();
            _rectTransform.localScale = Vector3.one * _targetScale;
        }

        _wasInMagazineLastTime = isInMagazine;
    }

    private void OnDisable()
    {
        _wasInMagazineLastTime = false;
        _rectTransform.DOKill();
    }
}