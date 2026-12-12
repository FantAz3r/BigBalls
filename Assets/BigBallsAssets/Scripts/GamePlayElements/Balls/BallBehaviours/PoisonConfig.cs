using System;
using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;
using Math = Utils.Math;

namespace BigBalls.Configs
{
    [CreateAssetMenu(fileName = "PoisonConfig", menuName = "Configs/BahaviourConfig/PoisonConfig")]
    [Serializable]

    public class PoisonConfig : EffectConfig
    {
        public Color Color;

        public float PoisonDuration = 3f;
        public float PoisonDPS = 0.05f;

        public float PoisonDurationPerLevel = 0.5f;
        public float PoisonDPSPerLevel = 10f;

        public override BehaviourType Type => BehaviourType.Poison;

        public float GetPoisonDuration (int level)
            => Math.Additive(PoisonDuration, PoisonDurationPerLevel, level);

        public float GetPoisonDPS (int level)
            => Math.Additive(PoisonDPS, PoisonDPSPerLevel, level);

        public override List<ItemStat> GetStats (int level)
        {
            int nextLevel = level + 1;
            return new List<ItemStat>()
        {
            new ItemStat(
                TextLocalizator.PoisonDuration,
                GetPoisonDuration(level),
                GetPoisonDuration(nextLevel)
            ),
            new ItemStat(
                TextLocalizator.PoisonDPS,
                GetPoisonDPS(level),
                GetPoisonDPS(nextLevel)
            )};
        }
    }
}
