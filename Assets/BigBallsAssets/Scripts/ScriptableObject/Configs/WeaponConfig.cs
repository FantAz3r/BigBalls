using System.Collections.Generic;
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
            if (_ballsByLevel != null && _ballsByLevel.TryGetValue(level, out var balls) && balls != null)
                return balls;

            if (_ballsByLevel != null)
            {
                int best = int.MinValue;
                List<BallConfig> fallback = null;

                foreach (var kv in _ballsByLevel)
                {
                    if (kv.Key <= level && kv.Key > best && kv.Value != null)
                    {
                        best = kv.Key;
                        fallback = kv.Value;
                    }
                }
                if (fallback != null) return fallback;
            }

            return new List<BallConfig>();
        }
    }
}