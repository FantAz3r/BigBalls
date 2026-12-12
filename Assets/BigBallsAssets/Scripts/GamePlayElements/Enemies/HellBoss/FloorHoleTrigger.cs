using BigBalls.GameplayObjects;
using BigBalls.Services;
using UnityEngine;

public class FloorHoleTrigger : MonoBehaviour
{
    private IDamageService _damageService;
    private LayerMask _playerMask;
    private InfernalBoss _boss;
    private bool _triggered;

    public void Init (IDamageService damageService, LayerMask playerMask, InfernalBoss boss)
    {
        _damageService = damageService;
        _playerMask = playerMask;
        _boss = boss;
    }

    private void OnTriggerEnter (Collider other)
    {
        if (_triggered) return;

        if (((1 << other.gameObject.layer) & _playerMask) == 0) return;

        if (other.TryGetComponent(out Player player))
        {
            _triggered = true;
            _damageService.ApplyDamage(player, 9999f);
        }
    }
}