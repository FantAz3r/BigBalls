using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BigBalls.Configs
{
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "Configs/Item/WeaponConfigs")]
    public class WeaponConfig : ItemConfig, IWeapon
    {
        [SerializeField] private SerializedDictionary<int, List<BallConfig>> _ballsByLevel = new();

        [field: SerializeField] public Cannon Cannon { get; set; }
        [field: SerializeField] public ItemType ItemType { get; set; }

        public SerializedDictionary<int, List<BallConfig>> BallsByLevel => _ballsByLevel;

        public override List<BallConfig> GetBalls (int level)
        {
            if (_ballsByLevel == null) return new List<BallConfig>();

            int best = int.MinValue;
            List<BallConfig> fallback = new();

            foreach (var kv in _ballsByLevel)
            {
                if (kv.Key <= level && kv.Key > best && kv.Value != null)
                {
                    best = kv.Key;
                    fallback = kv.Value;
                }
            }

            return fallback;
        }

        public List<(int level, List<BallConfig> balls)> GetNextBallSets (int level)
        {
            var result = new List<(int, List<BallConfig>)>();
            if (_ballsByLevel == null) return result;

            foreach (var kv in _ballsByLevel.OrderBy(k => k.Key))
            {
                if (kv.Key > level && kv.Value != null)
                    result.Add((kv.Key, kv.Value));
            }

            return result;
        }
    }
}