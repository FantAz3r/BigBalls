using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ClickHand : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleObject _particle;
    [SerializeField] private Image _hand;

    [Header("Rotation Settings")]
    [SerializeField] private float _rotateAmount = -40f;
    [SerializeField] private float _rotateForwardTime = 0.2f;
    [SerializeField] private Ease _easeForward;
    [SerializeField] private Ease _easeBackward;
    [SerializeField] private float _rotateBackTime = 0.4f;
    [SerializeField] private float _rotateLoopDelay = 0.3f;
    [SerializeField] private float _moveDuration = 1f;

    [Header("Move Settings")]
    [SerializeField] private float _moveLoopDelay = 0.3f;

    [Header("Anchor Settings")]
    [SerializeField] private Vector2 _handOffset = Vector2.zero;

    private Sequence _currentSequence;
    private RectTransform _self;

    private void Awake()
    {
        _self = (RectTransform)transform;
        _hand.transform.rotation = Quaternion.Euler(0, 0, _rotateAmount);
        _self.localScale = Vector3.one;
    }

    private void OnDisable () => KillAndReset();

    public void PlayClick(RectTransform target, Transform parent = null)
    {
        _self = (RectTransform) transform;

        if (target == null)
            return;

        _particle.Stop();
        KillAndReset();
        _hand.transform.rotation = Quaternion.Euler(0, 0, _rotateAmount);

        Vector2 worldBefore = _self.position;

        _self.SetParent(target, worldPositionStays: false);
        _self.anchorMin = new Vector2(0.5f, 0.5f);
        _self.anchorMax = new Vector2(0.5f, 0.5f);
        _self.pivot = new Vector2(0.5f, 0.5f);

        Vector2 startLocal = WorldToLocal(target, worldBefore);
        _self.anchoredPosition = startLocal;

        _currentSequence = DOTween.Sequence();
        _currentSequence.Append(_self.DOAnchorPos(_handOffset, _moveDuration).SetEase(Ease.InOutSine));
        _currentSequence.AppendInterval(_moveLoopDelay);

        _currentSequence.OnComplete(() =>
        {
            Sequence clickSeq = CreateChainNoReset();
            AppendDelay(clickSeq, _rotateLoopDelay);
            AppendForward(clickSeq);
            AppendBackward(clickSeq);
            clickSeq.SetLoops(-1, LoopType.Restart);
            clickSeq.Play();
        });

        _currentSequence.Play();
    }

    public void PlayDragItem (UIItem iItem, RectTransform point, Slot target)
    {
        if (iItem == null || point == null || target == null)
            return;

        _particle.Stop();
        KillAndReset();

        RectTransform originParent = _self.parent as RectTransform;
        Vector3 originWorld = _self.position;

        UIItem clone = null;
        Sequence rootSeq = DOTween.Sequence();
        Sequence loopSeq = DOTween.Sequence();

        AppendForward(rootSeq);
        AppendMoveToTarget(rootSeq, point, onAttach: null);

        loopSeq.AppendCallback(() =>
        {
            if (clone != null)
            {
                Destroy(clone.gameObject);
                clone = null;
            }

            clone = Instantiate(iItem, _hand.transform);
            var rect = clone.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(-50, 50);
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one * 0.75f;
                rect.sizeDelta = new Vector2(130f, 160f);
            }
            clone.CanvasGroup.alpha = 0.85f;
            clone.HighliterUI.Hide();
        });

        AppendMoveToTarget(loopSeq, (RectTransform) target.transform, onAttach: null);

        loopSeq.AppendCallback(() =>
        {
            if (clone != null)
            {
                clone.transform.SetParent(target.transform, false);
                clone.transform.localPosition = Vector3.zero;
                clone.transform.rotation = Quaternion.identity;
                clone.transform.localScale = Vector3.one * 0.75f;
                Destroy(clone.gameObject, 1f);
                clone = null;
            }
        });

        AppendMoveToTarget(loopSeq, point, onAttach: null);

        loopSeq.SetLoops(-1, LoopType.Restart);
        rootSeq.Append(loopSeq);
        rootSeq.Play();
        _currentSequence = rootSeq;

        rootSeq.OnKill(() =>
        {
            if (clone != null)
            {
                Destroy(clone.gameObject);
                clone = null;
            }

            if (originParent != null)
            {
                Vector3 worldBefore = _self.position;
                _self.SetParent(originParent, false);
                _self.anchorMin = new Vector2(0.5f, 0.5f);
                _self.anchorMax = new Vector2(0.5f, 0.5f);
                _self.pivot = new Vector2(0.5f, 0.5f);
                _self.anchoredPosition = WorldToLocal(originParent, worldBefore);
            }

            _hand.transform.localRotation = Quaternion.Euler(0, 0, _rotateAmount);
        });
    }

    private Sequence AppendMoveToTarget(Sequence seq, RectTransform target, Action onAttach)
    {
        seq.AppendCallback(() =>
        {
            Vector3 worldBefore = _self.position;

            _self.SetParent(target, worldPositionStays: false);
            _self.anchorMin = new Vector2(0.5f, 0.5f);
            _self.anchorMax = new Vector2(0.5f, 0.5f);
            _self.pivot = new Vector2(0.5f, 0.5f);
            _self.anchoredPosition = WorldToLocal(target, worldBefore);

            onAttach?.Invoke();
        });

        seq.Append(_self.DOAnchorPos(_handOffset, _moveDuration).SetEase(Ease.InOutSine));

        return seq;
    }

    private static Vector2 WorldToLocal(RectTransform parentRect, Vector3 worldPos)
    {
        Canvas canvas = parentRect.GetComponentInParent<Canvas>();
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? canvas.worldCamera
            : null;

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPos);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, screenPoint, cam, out Vector2 localPoint);

        return localPoint;
    }

    public Sequence AppendBackward(Sequence seq)
    {
        seq.Append(_hand.transform
            .DORotate(new Vector3(0, 0, _rotateAmount), _rotateBackTime)
            .SetEase(_easeBackward));
        return seq;
    }

    public Sequence AppendForward(Sequence seq)
    {
        seq.Append(_hand.transform
            .DORotate(Vector3.zero, _rotateForwardTime)
            .SetEase(_easeForward)
            .OnComplete(() => _particle.Play(1)));
        return seq;
    }

    public Sequence AppendDelay(Sequence seq, float seconds)
    {
        seq.AppendInterval(seconds);
        return seq;
    }

    private void KillAndReset()
    {
        _currentSequence?.Kill();
        _currentSequence = null;
    }

    public Sequence CreateChainNoReset(bool autoPlay = false)
    {
        _particle.Stop();
        _currentSequence?.Kill();
        _currentSequence = DOTween.Sequence();

        if (autoPlay)
            _currentSequence.Play();

        return _currentSequence;
    }
}