using UnityEngine;
using VContainer;

public class CursorFollower : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private RectTransform _cursorImage;
    [SerializeField] private bool _hideSystemCursor = true;

    private RectTransform _rect;
    private Camera _uiCamera;
    private IDeviceService _deviceService;
    private bool _isActive = true;

    [Inject]
    public void Construct (IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    private void OnEnable ()
    {
        if (_deviceService != null && _deviceService.IsDecktop == false)
        {
            _cursorImage.Disable();
            _isActive = false;
            return;
        }

        _rect = GetComponent<RectTransform>();
        if (_canvas == null)
            _canvas = GetComponentInParent<Canvas>();

        _uiCamera = (_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? null
            : _canvas.worldCamera;

        if (_hideSystemCursor)
            Cursor.visible = false;
    }

    private void OnDisable ()
    {
        Cursor.visible = true;
    }

    private void LateUpdate ()
    {
        if (_isActive == false)
            return;

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvas.GetComponent<RectTransform>(),
            Input.mousePosition,
            _uiCamera,
            out localPoint);

        _rect.anchoredPosition = localPoint;
    }
}