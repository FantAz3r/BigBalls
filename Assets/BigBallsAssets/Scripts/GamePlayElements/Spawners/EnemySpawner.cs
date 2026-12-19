using BigBalls.Configs;
using BigBalls.Factories;
using BigBalls.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Math = Utils.Math;
using Random = UnityEngine.Random;

namespace BigBalls.GameplayObjects
{
    public class EnemySpawner : IArtefactUser
    {
        private const int DefaultFieldWidth = 7;
        private const int DefaultRowWeight = 4;
        private const int BossCenterRow = 0;
        private const int ReinforcementRows = 4;
        private const int ReinforcementMaxAttempts = 10;

        private const float SpawnOffsetY = 0.5f;
        private const float SpawnOffsetZBase = 5f;

        private readonly IEnemyFactory _enemyFactory;
        private readonly IWinService _winService;
        private readonly HashSet<Vector2Int> _occupiedPositions = new();
        private List<EnemyConfig> _enemies = new();

        private int _fieldWidth = DefaultFieldWidth;
        private int _rowWeight = DefaultRowWeight;
        private int _rowIndex;

        public EnemySpawner(IEnemyFactory enemyFactory, IWinService winService)
        {
            _enemyFactory = enemyFactory;
            _winService = winService;
        }

        public event Action Reinforce;

        public int FieldWidth => _fieldWidth;
        public int RowIndex => _rowIndex;
        public IEnumerable<Vector2Int> OccupiedPositions => _occupiedPositions;

        public void SetEnemies(List<EnemyConfig> enemies)
        {
            var debugView = new GameObject("EnemySpawnerDebugView").AddComponent<EnemySpawnerDebugView>();
            debugView.Init(this);
            _enemies = enemies;
        }

        public void Reset()
        {
            _rowIndex = 0;
            _occupiedPositions.Clear();
        }

        public void ScaleField(int fieldWidth)
        {
            if (fieldWidth <= _fieldWidth)
                throw new InvalidOperationException();

            _fieldWidth = fieldWidth;
            _rowWeight = (_fieldWidth + 1) / 2;
        }

        public Boss SpawnBoss(EnemyConfig enemyConfig)
        {
            if (enemyConfig == null)
                return null;

            int centerX = (_fieldWidth - 1) / 2;
            var spawnPosition = new Vector2Int(centerX, BossCenterRow);
            MarkOccupied(spawnPosition, enemyConfig);

            _rowIndex++;
            return SpawnEnemyAt(enemyConfig, spawnPosition) as Boss;
        }

        public LevelBoss SpawnLevelBoss(EnemyConfig enemyConfig)
        {
            LevelBoss levelBoss = SpawnBoss(enemyConfig) as LevelBoss;
            _winService.SetWinReason(levelBoss);
            return levelBoss;
        }

        public void SpawnLine()
        {
            var chosenCombination = GenerateRandomValidCombination(_rowWeight, _occupiedPositions);

            if (chosenCombination == null)
                return;

            foreach (var spawn in chosenCombination)
                PlaceAndSpawn(spawn.enemy, spawn.position);

            _rowIndex++;
        }

        public void SpawnReinforcement(List<EnemyConfig> enemies, int count)
        {
            if (enemies == null || enemies.Count == 0 || count <= 0)
                return;

            _occupiedPositions.Clear();
            int minRow = _rowIndex;
            int maxRow = _rowIndex - ReinforcementRows;
            Reinforce?.Invoke();

            for (int i = 0; i < count; i++)
            {
                var config = enemies[Random.Range(0, enemies.Count)];

                if (!IsConfigValid(config))
                    continue;

                TryPlaceReinforcement(config, maxRow, minRow);
            }
        }

        private bool IsConfigValid(EnemyConfig config)
            => config != null && config.GetWidth() <= _fieldWidth;

        private void TryPlaceReinforcement(EnemyConfig config, int maxRow, int minRow)
        {
            for (int attempt = 0; attempt < ReinforcementMaxAttempts; attempt++)
            {
                int x = Random.Range(0, _fieldWidth - 1);
                int y = Random.Range(maxRow, minRow);
                var pos = new Vector2Int(x, y);

                if (!IsWithinField(config, pos))
                    continue;
                if (IsOccupied(config, pos))
                    continue;

                PlaceAndSpawn(config, pos);
                return;
            }
        }

        private void PlaceAndSpawn(EnemyConfig config, Vector2Int pos)
        {
            MarkOccupied(pos, config);
            SpawnEnemyAt(config, pos);
        }

        private void MarkOccupied(Vector2Int position, EnemyConfig config)
        {
            foreach (var blockPosition in config.BlocksPositions)
                _occupiedPositions.Add(position + blockPosition);
        }

        private bool IsWithinField(EnemyConfig config, Vector2Int pos)
            => config.BlocksPositions
                .Select(b => b + pos)
                .All(cell => cell.x >= 0 && cell.x < _fieldWidth);

        private bool IsOccupied(EnemyConfig config, Vector2Int pos)
            => config.BlocksPositions
                .Select(b => b + pos)
                .Any(cell => _occupiedPositions.Contains(cell));

        private List<(EnemyConfig enemy, Vector2Int position)> GenerateRandomValidCombination(
            int targetWeight, HashSet<Vector2Int> occupiedCellsInPreviousRows)
        {
            var enemyCombinations = new List<List<EnemyConfig>>();
            GenerateEnemyCombinations(targetWeight, null, new List<EnemyConfig>(), enemyCombinations);

            if (enemyCombinations.Count == 0)
                return null;

            var uncheckedIndices = new List<int>(Enumerable.Range(0, enemyCombinations.Count));

            while (uncheckedIndices.Count > 0)
            {
                int randomIndexPos = Random.Range(0, uncheckedIndices.Count);
                var enemyCombo = enemyCombinations[uncheckedIndices[randomIndexPos]];

                var enemyGroups = enemyCombo
                    .GroupBy(enemy => enemy)
                    .ToDictionary(group => group.Key, group => group.Count());

                var validPlacements = new List<List<(EnemyConfig enemy, Vector2Int position)>>();

                GenerateGroupPlacements(
                    0,
                    enemyGroups.ToList(),
                    new List<(EnemyConfig enemy, Vector2Int position)>(),
                    new HashSet<Vector2Int>(occupiedCellsInPreviousRows),
                    _fieldWidth,
                    _rowIndex,
                    validPlacements);

                if (validPlacements.Count > 0)
                    return validPlacements[Random.Range(0, validPlacements.Count)];

                uncheckedIndices.RemoveAt(randomIndexPos);
            }

            return null;
        }

        private void GenerateGroupPlacements(
            int groupIndex,
            List<KeyValuePair<EnemyConfig, int>> groups,
            List<(EnemyConfig enemy, Vector2Int position)> currentPlacement,
            HashSet<Vector2Int> occupiedCells,
            int fieldWidth,
            int rowIndex,
            List<List<(EnemyConfig enemy, Vector2Int position)>> results)
        {
            if (groupIndex >= groups.Count)
            {
                results.Add(new List<(EnemyConfig enemy, Vector2Int position)>(currentPlacement));
                return;
            }

            var currentGroup = groups[groupIndex];
            EnemyConfig config = currentGroup.Key;
            int countToPlace = currentGroup.Value;

            var availableX = new List<int>();
            for (int x = 0; x <= fieldWidth - 1; x++)
            {
                var pos = new Vector2Int(x, rowIndex);
                if (!IsWithinField(config, pos))
                    continue;
                if (!IsOccupied(config, pos))
                    availableX.Add(x);
            }

            if (availableX.Count < countToPlace)
                return;

            foreach (var xCombo in Math.GetCombinations(availableX, countToPlace))
            {
                if (TryBuildPlacement(config, xCombo, rowIndex, occupiedCells, currentPlacement,
                                      out var newOccupied, out var newPlacement))
                {
                    GenerateGroupPlacements(groupIndex + 1, groups, newPlacement, newOccupied,
                                            fieldWidth, rowIndex, results);
                }
            }
        }

        private static bool TryBuildPlacement(
            EnemyConfig config,
            IEnumerable<int> xCombo,
            int rowIndex,
            HashSet<Vector2Int> occupiedCells,
            List<(EnemyConfig enemy, Vector2Int position)> currentPlacement,
            out HashSet<Vector2Int> newOccupied,
            out List<(EnemyConfig enemy, Vector2Int position)> newPlacement)
        {
            newOccupied = new HashSet<Vector2Int>(occupiedCells);
            newPlacement = new List<(EnemyConfig enemy, Vector2Int position)>(currentPlacement);

            foreach (int x in xCombo)
            {
                var pos = new Vector2Int(x, rowIndex);
                foreach (var blockPosition in config.BlocksPositions)
                {
                    var cell = pos + blockPosition;
                    if (!newOccupied.Add(cell))
                        return false;
                }

                newPlacement.Add((config, pos));
            }

            return true;
        }

        private void GenerateEnemyCombinations(
            int targetWeight,
            EnemyConfig lastEnemy,
            List<EnemyConfig> currentCombo,
            List<List<EnemyConfig>> combinations)
        {
            if (targetWeight == 0)
            {
                combinations.Add(new List<EnemyConfig>(currentCombo));
                return;
            }

            foreach (var enemy in _enemies)
            {
                if (enemy.Weight > targetWeight)
                    continue;
                if (lastEnemy != null && enemy.Weight > lastEnemy.Weight)
                    continue;

                currentCombo.Add(enemy);
                GenerateEnemyCombinations(targetWeight - enemy.Weight, enemy, currentCombo, combinations);
                currentCombo.RemoveAt(currentCombo.Count - 1);
            }
        }

        private Enemy SpawnEnemyAt(EnemyConfig prefab, Vector2Int position)
        {
            float spawnOffsetX = Mathf.CeilToInt((_fieldWidth - 1) / 2);
            float spawnOffsetZ = SpawnOffsetZBase + position.y - _rowIndex;

            var spawnPosition = new Vector3(position.x - spawnOffsetX, SpawnOffsetY, spawnOffsetZ);
            Enemy enemy = _enemyFactory.Create(prefab, spawnPosition);
            enemy.EnemySpawnAnimation.Value?.PlaySpawn(spawnPosition);
            return enemy;
        }

        public void AddEffects(ArtefactModel artefactModel)
            => throw new NotImplementedException();

        public void RemoveEffects(ArtefactModel artefactModel)
            => throw new NotImplementedException();
    }
}