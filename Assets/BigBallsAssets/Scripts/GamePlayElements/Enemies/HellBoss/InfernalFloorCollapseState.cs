using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.Infrastructure;
using BigBalls.Providers;
using BigBalls.Services;
using DG.Tweening;
using VContainer;

public class InfernalFloorCollapseState : BossStateBase
{
    private readonly InfernalBoss _boss;
    private ISceneContainerProvider _sceneContainerProvider;
    private IDamageService _damageService;
    private ICoroutineRunner _coroutineRunner;

    private readonly List<GameObject> _holes = new();
    private readonly List<Transform> _collapsingTiles = new();

    public InfernalFloorCollapseState (InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    [Inject]
    public void Construct (ISceneContainerProvider sceneContainerProvider,
                           IDamageService damageService, ICoroutineRunner coroutineRunner)
    {
        _sceneContainerProvider = sceneContainerProvider;
        _damageService = damageService;
        _coroutineRunner = coroutineRunner;
    }

    protected override void OnEnter ()
    {
        _boss.EnemyAnimator.Spell(StartCollapse);
    }

    private void StartCollapse ()
    {
        var cfg = _boss.BossConfig;
        var tile = _sceneContainerProvider.BattleField?.Tile; // ASSUMPTION: есть Tile
        if (tile == null) return;

        var boxes = tile.GetRandomBoxes(cfg.FloorTilesCount);
        foreach (var box in boxes)
        {
            if (box == null) continue;
            _collapsingTiles.Add(box.transform);

            // тряска
            box.transform.DOShakePosition(cfg.FloorShakeTime, strength: 0.15f, vibrato: 20)
               .OnComplete(() => FallTile(box.transform));
        }
    }

    private void FallTile (Transform tileTransform)
    {
        var cfg = _boss.BossConfig;

        // создаём временный kill-collider в точке плитки
        GameObject hole = new GameObject("InfernalHole");
        hole.transform.position = tileTransform.position;
        hole.transform.SetParent(tileTransform, worldPositionStays: true);
        var box = hole.AddComponent<BoxCollider>();
        box.size = new Vector3(cfg.FloorKillRadius * 2f, 1f, cfg.FloorKillRadius * 2f);
        box.isTrigger = true;
        var trigger = hole.AddComponent<FloorHoleTrigger>();
        trigger.Init(_damageService, cfg.FloorPlayerMask, _boss);
        _holes.Add(hole);

        // визуальное падение плитки
        tileTransform.DOMoveY(tileTransform.position.y - cfg.FloorFallDepth, cfg.FloorFallTime)
                     .SetEase(Ease.InQuad)
                     .OnComplete(() => tileTransform.gameObject.SetActive(false));
    }

    protected override void OnTick (float dt) { }

    protected override void OnComplete ()
    {
        StateMachine.ChangeState<InfernalIdleState>();
    }

    protected override void OnExit ()
    {
        // Коллайдеры-дыры оставляем до конца боя (или чистим здесь — по вкусу)
        // Здесь просто отвязываем ссылки, чтобы не утекло
        _holes.Clear();
        _collapsingTiles.Clear();
    }
}