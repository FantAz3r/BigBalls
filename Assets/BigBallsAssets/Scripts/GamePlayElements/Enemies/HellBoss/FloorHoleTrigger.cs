using BigBalls.GameplayObjects;
using BigBalls.Services;
using DG.Tweening;
using UnityEngine;

public class FloorHoleTrigger : MonoBehaviour
{
    private const float FallDepth = 3f;
    private const float FallDuration = 0.6f;

    private IInputService _inputService;
    private IDamageService _damageService;
    private LayerMask _playerMask;
    private bool _triggered;

    public void Init(IDamageService damageService, LayerMask playerMask, InfernalBoss boss, InputServiceAdapter inputAdapter)
    {
        _damageService = damageService;
        _playerMask = playerMask;
        _inputService = inputAdapter.Get();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered)
            return;

        if (((1 << other.gameObject.layer) & _playerMask) == 0)
            return;

        if (other.TryGetComponent(out Player player))
        {
            _triggered = true;
            SimulateFall(player);
        }
    }

    private void SimulateFall(Player player)
    {
        var playerTransform = player.transform;

        _inputService.DisablePlayer();

        playerTransform
            .DOMoveY(playerTransform.position.y - FallDepth, FallDuration)
            .SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                _damageService.ApplyDamage(player, 9999f);
            });
    }
}