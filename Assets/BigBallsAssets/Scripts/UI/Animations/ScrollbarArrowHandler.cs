using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Scrollbar))]
public class ScrollbarArrowHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Scrollbar _scrollbar;
    [SerializeField] private RectTransform _leftArrow;
    [SerializeField] private RectTransform _rightArrow;

    [SerializeField] private float _edgeThreshold = 0.02f;
    [SerializeField] private bool _respectDirection = true;

    private void Awake ()
    {
        if (_scrollbar == null)
            _scrollbar = GetComponent<Scrollbar>();
    }

    private void OnEnable ()
    {
        if (_scrollbar != null)
            _scrollbar.onValueChanged.AddListener(OnScrollValueChanged);

        UpdateArrows();
    }

    private void OnDisable ()
    {
        if (_scrollbar != null)
            _scrollbar.onValueChanged.RemoveListener(OnScrollValueChanged);
    }

    private void OnScrollValueChanged (float value)
    {
        UpdateArrows();
    }

    public void UpdateArrows ()
    {
        if (_scrollbar == null)
            return;

        if (_scrollbar.size >= 1f)
        {
            SetArrowActive(_leftArrow, false);
            SetArrowActive(_rightArrow, false);
            return;
        }

        float value = _scrollbar.value;

        if (_respectDirection && _scrollbar.direction == Scrollbar.Direction.RightToLeft)
            value = 1f - value;

        bool atLeft = value <= _edgeThreshold;
        bool atRight = value >= 1f - _edgeThreshold;

        SetArrowActive(_leftArrow, !atLeft);
        SetArrowActive(_rightArrow, !atRight);
    }

    private void SetArrowActive (RectTransform arrow, bool isActive)
    {
        if (arrow == null)
            return;

        if (arrow.gameObject.activeSelf != isActive)
            arrow.gameObject.SetActive(isActive);
    }
}