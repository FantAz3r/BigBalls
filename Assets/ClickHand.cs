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
    [Tooltip("Смещение указателя относительно центра цели (в локальных координатах цели).")]
    [SerializeField] private Vector2 _handOffset = Vector2.zero;

    private Sequence _currentSequence;
    private RectTransform _self;
    private RectTransform _defaultParent;
    private Vector2 _defaultAnchoredPos;

    private void Awake()
    {
        _self = (RectTransform)transform;
        _defaultParent = _self.parent as RectTransform;
        _defaultAnchoredPos = _self.anchoredPosition;

        _hand.transform.rotation = Quaternion.Euler(0, 0, _rotateAmount);
        _self.localScale = Vector3.one;
    }

    // ---------------------------------------------------------------
    // CLICK
    // ---------------------------------------------------------------

    /// <summary>
    /// Перелёт к цели. После завершения указатель дочерний к target
    /// и стоит в его центре (+_handOffset). parent игнорируется — оставлен
    /// для обратной совместимости с существующими вызовами.
    /// </summary>
    public void PlayClick(RectTransform target, Transform parent = null)
    {
        if (target == null) return;

        KillAndReset();
        _hand.transform.rotation = Quaternion.Euler(0, 0, _rotateAmount);

        // 1. Сохраняем текущую МИРОВУЮ позицию — чтобы после SetParent не было скачка
        Vector3 worldBefore = _self.position;

        // 2. Переприкрепляем к цели
        _self.SetParent(target, worldPositionStays: false);

        // 3. Выставляем якоря/pivot в центр
        _self.anchorMin = new Vector2(0.5f, 0.5f);
        _self.anchorMax = new Vector2(0.5f, 0.5f);
        _self.pivot = new Vector2(0.5f, 0.5f);

        // 4. Пересчитываем сохранённую мировую позицию в локаль target
        Vector2 startLocal = WorldToLocal(target, worldBefore);

        // 5. Ставим указатель в startLocal, чтобы визуально не дёрнулся
        _self.anchoredPosition = startLocal;

        // 6. Анимируем переезд к _handOffset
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
        if (iItem == null || point == null || target == null) return;

        KillAndReset();

        // Запоминаем исходное состояние указателя (куда вернёмся, если цикл остановят)
        RectTransform originParent = _self.parent as RectTransform;
        Vector3 originWorld = _self.position;

        UIItem clone = null;

        Sequence rootSeq = DOTween.Sequence();

        // --- 1. Поворот (нажатие) ---
        AppendForward(rootSeq);

        // --- 2. Приезжаем к предмету (один раз) ---
        AppendMoveToTarget(rootSeq, point, onAttach: null);

        // --- 3. Бесконечный цикл: клон → слот → возврат к предмету ---
        // Для этого создаём отдельную Sequence и зацикливаем её
        Sequence loopSeq = DOTween.Sequence();

        // 3.1 Создаём клон внутри руки
        loopSeq.AppendCallback(() =>
        {
            // Уничтожаем предыдущий клон, если ещё жив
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

        // 3.2 Летим к слоту
        AppendMoveToTarget(loopSeq, (RectTransform) target.transform, onAttach: null);

        // 3.3 «Отпускаем» клон в слот (визуально оставляем копию)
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

        // 3.4 Возвращаемся к предмету (в point)
        AppendMoveToTarget(loopSeq, point, onAttach: null);

        // Зацикливаем весь блок 3.1–3.4
        loopSeq.SetLoops(-1, LoopType.Restart);

        // Вставляем loopSeq в rootSeq
        rootSeq.Append(loopSeq);

        // --- 4. Запуск ---
        rootSeq.Play();
        _currentSequence = rootSeq;

        // --- 5. Очистка при прерывании ---
        rootSeq.OnKill(() =>
        {
            if (clone != null)
            {
                Destroy(clone.gameObject);
                clone = null;
            }

            // Возвращаем палец на исходную позицию и поворот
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

    // ---------------------------------------------------------------
    // HELPERS
    // ---------------------------------------------------------------

    /// <summary>
    /// Перелёт к target: сначала SetParent, потом анимация anchoredPosition
    /// от текущей локальной позиции внутри target к _handOffset.
    /// </summary>
    private Sequence AppendMoveToTarget(Sequence seq, RectTransform target, Action onAttach)
    {
        seq.AppendCallback(() =>
        {
            // Сохраняем мировую позицию до переприкрепления
            Vector3 worldBefore = _self.position;

            // Переприкрепляемся
            _self.SetParent(target, worldPositionStays: false);
            _self.anchorMin = new Vector2(0.5f, 0.5f);
            _self.anchorMax = new Vector2(0.5f, 0.5f);
            _self.pivot = new Vector2(0.5f, 0.5f);

            // Ставим в сохранённую мировую позицию, чтобы не дёрнулся
            _self.anchoredPosition = WorldToLocal(target, worldBefore);

            onAttach?.Invoke();
        });

        seq.Append(_self.DOAnchorPos(_handOffset, _moveDuration).SetEase(Ease.InOutSine));

        return seq;
    }

    /// <summary>
    /// Возврат к исходному родителю и исходной мировой позиции.
    /// </summary>
    private Sequence AppendReturnToOrigin(Sequence seq, RectTransform originParent, Vector3 originWorld)
    {
        seq.AppendCallback(() =>
        {
            if (originParent == null) return;

            // Сохраняем мировую позицию до переприкрепления (текущую)
            Vector3 worldBefore = _self.position;

            _self.SetParent(originParent, worldPositionStays: false);
            _self.anchorMin = new Vector2(0.5f, 0.5f);
            _self.anchorMax = new Vector2(0.5f, 0.5f);
            _self.pivot = new Vector2(0.5f, 0.5f);

            _self.anchoredPosition = WorldToLocal(originParent, worldBefore);
        });

        // Анимируем к исходной позиции
        seq.Append(_self.DOAnchorPos(_defaultAnchoredPos, _moveDuration).SetEase(Ease.InOutSine));

        return seq;
    }

    /// <summary>
    /// Мировая позиция → локальная anchoredPosition в parentRect
    /// с якорями/pivot (0.5, 0.5).
    /// </summary>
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

    // ---------------------------------------------------------------
    // EXISTING API (не трогаем — используется в туториалах)
    // ---------------------------------------------------------------

    private void OnDisable() => KillAndReset();

    public Sequence CreateChain(bool autoPlay = true)
    {
        _currentSequence = DOTween.Sequence();
        if (autoPlay) _currentSequence.Play();
        return _currentSequence;
    }

    public void PlayChain(Sequence sequence)
    {
        KillAndReset();
        _currentSequence = sequence;
        _currentSequence.Play();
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

    public Sequence AppendMoveTo(Sequence seq, Vector3 targetPosition, bool isLocal = true)
    {
        seq.Append(isLocal
            ? _self.DOLocalMove(targetPosition, _moveDuration).SetEase(Ease.InOutSine)
            : _self.DOMove(targetPosition, _moveDuration).SetEase(Ease.InOutSine));
        return seq;
    }

    public Sequence AppendMoveTo(Sequence seq, RectTransform target, bool isLocal = true)
    {
        seq.AppendCallback(() =>
        {
            Vector3 worldBefore = _self.position;
            _self.SetParent(target, false);
            _self.anchorMin = new Vector2(0.5f, 0.5f);
            _self.anchorMax = new Vector2(0.5f, 0.5f);
            _self.pivot = new Vector2(0.5f, 0.5f);
            _self.anchoredPosition = WorldToLocal(target, worldBefore);
        });
        seq.Append(_self.DOAnchorPos(_handOffset, _moveDuration).SetEase(Ease.InOutSine));
        return seq;
    }

    public Sequence AppendDelay(Sequence seq, float seconds)
    {
        seq.AppendInterval(seconds);
        return seq;
    }

    public Sequence AppendAction(Sequence seq, Action action)
    {
        seq.AppendCallback(() => action());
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
        if (autoPlay) _currentSequence.Play();
        return _currentSequence;
    }

    public void StopAllAnimations() => KillAndReset();
}