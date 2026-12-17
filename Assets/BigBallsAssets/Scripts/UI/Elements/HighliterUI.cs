using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(GraphicRaycaster))]
public class HighliterUI : MonoBehaviour
{
    private RectTransform _selfRectTransform;
    private Canvas _highlightCanvas;
    private GraphicRaycaster _highlightRaycaster;

    private void Awake ()
    {
        _selfRectTransform = GetComponent<RectTransform>();
        _highlightCanvas = GetComponent<Canvas>();
        _highlightRaycaster = GetComponent<GraphicRaycaster>();
    }

    public void Show (int sortingIndex = 3)
    {
        if (_selfRectTransform == null)
            _selfRectTransform = GetComponent<RectTransform>();

        if (_highlightCanvas == null)
            _highlightCanvas = GetComponent<Canvas>();

        if (_highlightRaycaster == null)
            _highlightRaycaster = GetComponent<GraphicRaycaster>();

        _highlightCanvas.enabled = true;
        _highlightCanvas.overrideSorting = true;
        _highlightCanvas.sortingOrder = sortingIndex;
        _highlightCanvas.vertexColorAlwaysGammaSpace = true;
        _highlightRaycaster.enabled = true;
        RebuildTexts();
    }

    public void Hide ()
    {
        if (_highlightRaycaster)
            _highlightRaycaster.enabled = false;

        if (_highlightCanvas)
            _highlightCanvas.overrideSorting = false;
    }

    public void Destroy ()
    {
        if (_highlightRaycaster != null)
        {
            Destroy(_highlightRaycaster);
            _highlightRaycaster = null;
        }

        if (_highlightCanvas != null)
        {
            Destroy(_highlightCanvas);
            _highlightCanvas = null;
        }

        RebuildTexts();
    }

    public void EnableRaycast ()
    {
        if (_highlightRaycaster != null)
            _highlightRaycaster.enabled = true;
    }

    private void RebuildTexts ()
    {
        TMP_Text[] texts = _selfRectTransform.GetComponentsInChildren<TMP_Text>(true);

        foreach (TMP_Text text in texts)
        {
            text.ForceMeshUpdate();
        }
    }
}


