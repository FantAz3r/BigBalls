using BigBalls.Factories;
using BigBalls.Services;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class InfernalFloorCollapseState : BossStateBase
{
    private readonly InfernalBoss _boss;
    private IDamageService _damageService;
    private InputServiceAdapter _inputService;
    private TileFactory _tileFactory;

    private readonly List<GameObject> _holes = new();
    private readonly List<Transform> _collapsingTiles = new();

    public InfernalFloorCollapseState(InfernalBoss boss, EnemyStateMachine sm, float duration)
        : base(sm, boss, duration) { _boss = boss; }

    [Inject]
    public void Construct(
        IDamageService damageService,
        TileFactory tileFactory,
        InputServiceAdapter inputService)
    {
        _inputService = inputService;
        _damageService = damageService;
        _tileFactory = tileFactory;
    }

    protected override void OnEnter()
    {
        _boss.EnemyAnimator.Spell(StartCollapse);
    }

    private void StartCollapse()
    {
        var cfg = _boss.BossConfig;
        var tile = _tileFactory.CurrentTile;

        if (tile == null)
            return;

        var boxes = tile.GetRandomBoxes(cfg.FloorTilesCount);

        foreach (var box in boxes)
        {
            if (box == null)
                continue;

            _collapsingTiles.Add(box.transform);
            box.Shake(cfg.FloorShakeTime, onComplete: () => FallTile(box, tile));
        }
    }

    private void FallTile(FloorBox floorBox, Tile tile)
    {
        var cfg = _boss.BossConfig;
        var tileTransform = tile.transform;

        GameObject hole = new GameObject("InfernalHole");

        hole.transform.SetParent(floorBox.transform, worldPositionStays: true);
        hole.transform.localPosition = new Vector3(0, 1, 0);
        hole.transform.SetParent(tileTransform, worldPositionStays: true);

        var box = hole.AddComponent<BoxCollider>();
        box.size = new Vector3(0.05f, 1f, 0.05f);
        box.isTrigger = true;

        var trigger = hole.AddComponent<FloorHoleTrigger>();
        trigger.Init(_damageService, cfg.FloorPlayerMask, _boss, _inputService);
        _holes.Add(hole);

        floorBox.Fall(cfg.FloorFallDepth, cfg.FloorFallTime);
    }

    protected override void OnTick(float dt) { }

    protected override void OnComplete()
    {
        StateMachine.ChangeState<InfernalIdleState>();
    }

    protected override void OnExit()
    {
        // Коллайдеры-дыры оставляем до конца боя (или чистим здесь — по вкусу)
        // Здесь просто отвязываем ссылки, чтобы не утекло
        //_holes.Clear();
        //_collapsingTiles.Clear();
    }
}