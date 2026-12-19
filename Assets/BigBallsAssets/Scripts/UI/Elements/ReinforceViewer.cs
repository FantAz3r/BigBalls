using BigBalls.GameplayObjects;
using BigBalls.Services;
using DG.Tweening;
using TMPro;
using UnityEngine;
using VContainer;

public class ReinforceViewer : MonoBehaviour
{
    [Header("Hide")]
    [SerializeField] private Vector2 _hidePosition;
    [SerializeField] private float _hideDuration = 0.4f;
    [SerializeField] private Ease _hideEase = Ease.InBack;

    [Header("Timing")]
    [SerializeField] private float _showDelayBeforeHide = 2f;
    [SerializeField] private bool _hideOnStart = true;
    [SerializeField] private TMP_Text _rewardText;

    private EnemySpawner _enemySpawner;
    private RectTransform _rectTransform;
    private Sequence _sequence;
    private IWalletModel _walletModel;
    private GameConfig _gameConfig;

    [Inject]
    public void Construct (EnemySpawner enemySpawner, IResourceLoader resourceLoader, IWalletModel walletModel)
    {
        _rectTransform = GetComponent<RectTransform>();
        _enemySpawner = enemySpawner;
        _walletModel = walletModel;
        _gameConfig = resourceLoader.Load<GameConfig>();
        _enemySpawner.Reinforce += View;
    }

    private void Start ()
    {
        if (_hideOnStart)
        {
            _rectTransform.anchoredPosition = _hidePosition;
            gameObject.SetActive(false);
        }
    }

    private void OnDestroy ()
    {
        if (_enemySpawner != null)
            _enemySpawner.Reinforce -= View;

        _sequence?.Kill();
    }

    public void View ()
    {
        _sequence?.Kill();

        gameObject.SetActive(true);
        _rewardText.text = $"+{_gameConfig.ReinforceReward}$";
        _walletModel.AddCoins((int)_gameConfig.ReinforceReward);

        _sequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(gameObject)
            .AppendInterval(_showDelayBeforeHide)
            .Append(_rectTransform.DOAnchorPos(_hidePosition, _hideDuration).SetEase(_hideEase))
            .OnComplete(() => gameObject.SetActive(false));
    }
}