using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(ContentSizeFitter))]
public class MinSizeVerticalContent : MonoBehaviour
{
    public enum Orientation
    {
        Vertical,
        Horizontal
    }

    [SerializeField] private Orientation _orientation = Orientation.Vertical;
    [SerializeField] private float _minHeight = 500f;

    private RectTransform _rectTransform;
    private ContentSizeFitter _fitter;

    private void Awake ()
    {
        _rectTransform = GetComponent<RectTransform>();
        _fitter = GetComponent<ContentSizeFitter>();

        ApplyFitterMode();
    }

    private void OnEnable ()
    {
        Recalculate();
    }

    public void SetOrientation (Orientation orientation)
    {
        if (_orientation == orientation)
            return;

        _orientation = orientation;
        ApplyFitterMode();
        Recalculate();
    }

    private void ApplyFitterMode ()
    {
        if (_fitter == null)
            return;

        if (_orientation == Orientation.Vertical)
        {
            _fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            _fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
        else
        {
            _fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            _fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
        }
    }

    public void Recalculate ()
    {
        if (_rectTransform == null)
            return;

        LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);

        if (_orientation == Orientation.Vertical)
        {
            float preferredHeight = LayoutUtility.GetPreferredHeight(_rectTransform);

            if (preferredHeight < _minHeight)
            {
                if (!Mathf.Approximately(_rectTransform.sizeDelta.y, _minHeight))
                {
                    _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, _minHeight);
                }
            }
        }
        else
        {
            float preferredWidth = LayoutUtility.GetPreferredWidth(_rectTransform);

            if (preferredWidth < _minHeight)
            {
                if (!Mathf.Approximately(_rectTransform.sizeDelta.x, _minHeight))
                {
                    _rectTransform.sizeDelta = new Vector2(_minHeight, _rectTransform.sizeDelta.y);
                }
            }
        }
    }
}