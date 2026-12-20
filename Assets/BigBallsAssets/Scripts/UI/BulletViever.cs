using BigBalls.GameplayObjects;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BulletViever : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerBallContainer _container;
    [SerializeField] private BulletView _bulletViewPrefab;
    [SerializeField] private float _radius = 60f;
    [SerializeField] private Vector2 _offset = new Vector2(200, -200);

    private readonly List<BulletView> _views = new();

    private Stat _ballCount;

    private void OnEnable()
    {
        if (_container != null)
            _container.OnStateChanged += UpdateVisuals;
    }

    private void OnDisable()
    {
        if (_container != null)
            _container.OnStateChanged -= UpdateVisuals;
    }

    public void Init(PlayerBallContainer playerBallContainer, Stat ballCount)
    {
        _container = playerBallContainer;
        _ballCount = ballCount;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (_container == null)
            return;

        var occupied = _container.MagazineBalls.ToList();
        int capacity = _container.MagazineCapacity;
        int occupiedCount = occupied.Count;

        if (capacity <= 0)
        {
            ClearViews();
            return;
        }

        EnsureViews(capacity);

        float step = 360f / capacity;
        float startAngle = 90f;

        for (int i = 0; i < capacity; i++)
        {
            if (i < occupiedCount)
            {
                var model = occupied[i];
                bool inMagazine = _container.Balls.Contains(model);
                PlaceView(_views[i], model, inMagazine, startAngle + i * step);
            }
            else
            {
                PlaceView(_views[i], null, true, startAngle + i * step);
            }

            _views[i].SetActive(i < occupiedCount);
        }
    }

    private void PlaceView(BulletView view, BallModel model, bool inMagazine, float angleDeg)
    {
        RectTransform rectTransform = (RectTransform)view.transform;
        float rad = angleDeg * Mathf.Deg2Rad;
        rectTransform.anchoredPosition = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * _radius;
        rectTransform.anchoredPosition += _offset;
        view.Setup(model, inMagazine);
    }

    private void EnsureViews(int count)
    {
        while (_views.Count < count)
        {
            var view = Instantiate(_bulletViewPrefab, transform);
            _views.Add(view);
        }
    }

    private void ClearViews()
    {
        foreach (var view in _views)
            view.Disable();
    }
}